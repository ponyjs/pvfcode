using DevExpress.Mvvm;
using PvfCode.NPK.Utils.Models;
using PvfCode.Services.PvfParsingNew;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Threading;
using System.Text.RegularExpressions;

namespace PvfCode.ViewModels.DocumentFolder.PreviewControls.Ani
{
    /// <summary>
    /// ANI预览数据容器
    /// </summary>
    public class AniFileGroup : ViewModelBase, System.IDisposable
    {
        private static readonly Regex CFormatIntPlaceholderRegex = new Regex("%(?:(0?)(\\d+))?d", RegexOptions.Compiled | RegexOptions.IgnoreCase);
        private IReadOnlyList<int> _imgPathFormatArgs;

        public string FilePath
        {
            get { return GetProperty(() => FilePath); }
            set { SetProperty(() => FilePath, value); }
        }

        public AniFile AniFileData { get; set; }
        public bool ImgLoadSuccess { get; set; }

        /// <summary>
        /// 加载ANI模型数据
        /// </summary>
        /// <param name="file"></param>
        /// <param name="fileText"></param>
        /// <returns></returns>
        public Task<bool> LoadData(PvfFile file, string fileText, bool isDesigner = false, IReadOnlyList<int> imgPathFormatArgs = null)
        {
            if (file == null)
            {
                AppCore.Logger.Error("加载ani数据 文件不能为空！");
                return Task.FromResult(false);
            }

            this.FilePath = file.FileName;
            if (!Services.BinaryAniCompiler.FileTextConvertAniFile(fileText, file.FileName, out var val))
            {
                AppCore.Logger.Error("ani模型数据加载失败 详情查看错误窗口");
                return Task.FromResult(false);
            }
            this.AniFileData = val;
            _imgPathFormatArgs = imgPathFormatArgs;
            LoadImagePack(isDesigner);
            return Task.FromResult(true);
        }

        public Task<bool> LoadData(PvfGroup pvf, PvfFile file, bool isDesigner = false, IReadOnlyList<int> imgPathFormatArgs = null)
        {
            if (file?.IsScriptFile == true)
            {
                var fileText = new ScriptFileParserNew(file, pvf).PraseText();
                return LoadData(file, fileText, isDesigner, imgPathFormatArgs);
            }

            return LoadData(file, isDesigner, imgPathFormatArgs);
        }

        /// <summary>
        /// 加载Ani模型数据
        /// </summary>
        /// <param name="file"></param>
        /// <returns></returns>
        public Task<bool> LoadData(PvfFile file, bool isDesigner = false, IReadOnlyList<int> imgPathFormatArgs = null)
        {
            if (!Services.BinaryAniCompiler.DecompileAniToModel(file, out var val))
            {
                AppCore.Logger.Error("ani模型数据加载失败 详情查看错误窗口");

                return Task.FromResult(false);
            }
            this.AniFileData = val;
            _imgPathFormatArgs = imgPathFormatArgs;
            LoadImagePack(isDesigner);

            return Task.FromResult(true);
        }

        //加载AniFileData 对应的NPK
        public Task LoadImagePack(bool isDesigner)
        {
            if (AniFileData == null)
            {
                return Task.CompletedTask;
            }
            if (ImagePack2Service.Instance.Count == 0) return Task.CompletedTask;
            Dictionary<string, List<ImagePack>> npkFileDic = new();
            Dictionary<string, ImgFile> imgFileDic = new Dictionary<string, ImgFile>();
            foreach (var frame in AniFileData.Items)
            {
                if (frame.Image != null)
                {
                    //sprite/map/gent/pinetree.img
                    //ImagePack2Service.Instance.NpkImgDIC.TryGetValue(frame.Image.ImgFullPath, out UtImgFile val2);
                    string imgFullPath = ApplyImgPathFormatArgs(frame.Image.ImgFullPath)?.ToLowerInvariant();
                    if (ImagePack2Service.Instance.NpkImgDIC.TryGetValue(imgFullPath, out UtImgFile val) && frame.Image.Index < val.Count)
                    {
                        string npkFilePath = ImagePack2Service.Instance.GetNpkFilePath(val);
                        if (!npkFileDic.TryGetValue(npkFilePath, out var imagePackList))
                        {
                            if (System.IO.File.Exists(npkFilePath))
                            {
                                //读取时可能有错误 写完记得处理
                                imagePackList = NPK.Utils.NpkCoder.ReadNpk(npkFilePath);
                                npkFileDic.Add(npkFilePath, imagePackList);
                            }
                            else
                            {
                                imagePackList = new List<ImagePack>();
                                npkFileDic.Add(npkFilePath, imagePackList);
                            }
                        }
                        var imgList = imagePackList.FirstOrDefault(it => string.Equals(it.Path, imgFullPath, StringComparison.OrdinalIgnoreCase))?.ImgList;
                        if (imgList != null && frame.Image.Index < imgList.Count)
                        {
                            if (!ImgLoadSuccess)
                            {
                                ImgLoadSuccess = true;
                            }
                            frame.Image.ImgFile = imgList[frame.Image.Index];
                        }
                    }
                }
            }

            //初始化图像效果
            foreach (var item in this.AniFileData.Items)
            {
                App.Current.Dispatcher.Invoke(() =>
                {
                    item.SetImageSourceEffect();
                });
            }

            return Task.CompletedTask;
        }

        private string ApplyImgPathFormatArgs(string imgFullPath)
        {
            if (string.IsNullOrWhiteSpace(imgFullPath))
                return imgFullPath;

            // 没有占位符或没有参数，直接返回
            if (_imgPathFormatArgs == null || _imgPathFormatArgs.Count == 0)
                return imgFullPath;
            if (imgFullPath.IndexOf("%", StringComparison.Ordinal) < 0)
                return imgFullPath;

            int argIndex = 0;
            return CFormatIntPlaceholderRegex.Replace(imgFullPath, m =>
            {
                if (argIndex >= _imgPathFormatArgs.Count)
                    return m.Value;

                int v = _imgPathFormatArgs[argIndex++];
                if (m.Groups[2].Success && int.TryParse(m.Groups[2].Value, out var width) && width > 0)
                {
                    return v.ToString("D" + width);
                }
                return v.ToString();
            });
        }

        public void Dispose()
        {
            this.AniFileData = null;
        }
    }
}
