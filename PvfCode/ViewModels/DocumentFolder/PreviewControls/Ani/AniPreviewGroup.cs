using DevExpress.Mvvm;
using PvfCode.NPK.Utils.Models;
using PvfCode.Services.PvfParsingNew;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Threading;
using System.Text.RegularExpressions;
using System.Text;

namespace PvfCode.ViewModels.DocumentFolder.PreviewControls.Ani
{
    /// <summary>
    /// ANI预览数据容器
    /// </summary>
    public class AniFileGroup : ViewModelBase, System.IDisposable
    {
        private static readonly Regex CFormatIntPlaceholderRegex = new Regex("%(?:(0?)(\\d+))?d", RegexOptions.Compiled | RegexOptions.IgnoreCase);
        private const int MaxPreviewFrameCount = 2000;
        private const int MaxMissFramesBeforeAbort = 1024;
        private IReadOnlyList<int> _imgPathFormatArgs;
        public bool PreviewBlocked { get; private set; }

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
            TrimFramesForPreviewIfNeeded(isDesigner);
            LoadImagePack(isDesigner);
            return Task.FromResult(true);
        }

        /// <summary>
        /// 加载Ani模型数据
        /// </summary>
        /// <param name="file"></param>
        /// <returns></returns>
        public Task<bool> LoadData(PvfFile file, bool isDesigner = false, IReadOnlyList<int> imgPathFormatArgs = null)
        {
            if (file == null)
            {
                AppCore.Logger.Error("加载ani数据 文件不能为空！");
                return Task.FromResult(false);
            }

            this.FilePath = file?.FileName ?? string.Empty;
            _imgPathFormatArgs = imgPathFormatArgs;

            bool preferScriptParser = ShouldPreferScriptParser(file);

            if (preferScriptParser)
            {
                if (TryLoadAniFromScript(file, out var scriptAni))
                {
                    this.AniFileData = scriptAni;
                    TrimFramesForPreviewIfNeeded(isDesigner);
                    LoadImagePack(isDesigner);
                    return Task.FromResult(true);
                }

                if (TryLoadAniFromBinary(file, out var binaryAni) && !LooksLikeInvalidAni(binaryAni))
                {
                    this.AniFileData = binaryAni;
                    TrimFramesForPreviewIfNeeded(isDesigner);
                    LoadImagePack(isDesigner);
                    return Task.FromResult(true);
                }
            }
            else
            {
                if (TryLoadAniFromBinary(file, out var binaryAni) && !LooksLikeInvalidAni(binaryAni))
                {
                    this.AniFileData = binaryAni;
                    TrimFramesForPreviewIfNeeded(isDesigner);
                    LoadImagePack(isDesigner);
                    return Task.FromResult(true);
                }

                // 主解析失败时，再尝试脚本回退解析
                if (TryLoadAniFromScript(file, out var scriptAni, logAsFallback: true))
                {
                    this.AniFileData = scriptAni;
                    TrimFramesForPreviewIfNeeded(isDesigner);
                    LoadImagePack(isDesigner);
                    return Task.FromResult(true);
                }
            }

            // 最后再保留一次二进制结果（用于兼容边界情况）
            if (!Services.BinaryAniCompiler.DecompileAniToModel(file, out var finalBinaryAni))
            {
                AppCore.Logger.Error("ani模型数据加载失败 详情查看错误窗口");

                return Task.FromResult(false);
            }
            this.AniFileData = finalBinaryAni;
            TrimFramesForPreviewIfNeeded(isDesigner);
            LoadImagePack(isDesigner);

            return Task.FromResult(true);
        }

        private void TrimFramesForPreviewIfNeeded(bool isDesigner)
        {
            if (isDesigner || AniFileData?.Items == null)
            {
                return;
            }

            if (AniFileData.Items.Count <= MaxPreviewFrameCount)
            {
                return;
            }

            int originalCount = AniFileData.Items.Count;
            PreviewBlocked = true;
            AniFileData.Items.Clear();
            AppCore.Logger.Warning($"ANI预览帧数过大，已禁用预览。file={FilePath} originalFrames={originalCount} maxAllowedFrames={MaxPreviewFrameCount}");
        }

        private static bool ShouldPreferScriptParser(PvfFile file)
        {
            if (file == null || string.IsNullOrWhiteSpace(file.FileName))
            {
                return false;
            }

            if (!file.FileName.EndsWith(".ani", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            return !file.IsBinaryAniFile;
        }

        private static bool TryLoadAniFromBinary(PvfFile file, out AniFile aniFile)
        {
            aniFile = null;
            if (file == null)
            {
                return false;
            }
            if (!Services.BinaryAniCompiler.DecompileAniToModel(file, out var val))
            {
                return false;
            }
            aniFile = val;
            return true;
        }

        private static bool TryLoadAniFromScript(PvfFile file, out AniFile aniFile, bool logAsFallback = false)
        {
            aniFile = null;
            if (file == null)
            {
                return false;
            }
            try
            {
                var pvf = AppCore.ViewModelBase?.PVF;
                if (pvf == null)
                {
                    return false;
                }

                var parser = new ScriptFileParserNew(file, pvf);
                string scriptText = parser.PraseText();
                if (string.IsNullOrWhiteSpace(scriptText) ||
                    scriptText.IndexOf("[FRAME", StringComparison.OrdinalIgnoreCase) < 0)
                {
                    return false;
                }

                if (!Services.BinaryAniCompiler.FileTextConvertAniFile(scriptText, file.FileName, out var val))
                {
                    return false;
                }

                aniFile = val;
                if (logAsFallback)
                {
                    AppCore.Logger.Debug($"[ANI预览诊断] 使用脚本回退解析成功 file={file.FileName} frames={aniFile?.Items?.Count ?? 0}");
                }
                return true;
            }
            catch (Exception ex)
            {
                if (logAsFallback)
                {
                    AppCore.Logger.Debug($"[ANI预览诊断] 脚本回退解析失败 file={file.FileName} err={ex.Message}");
                }
                return false;
            }
        }

        private static bool LooksLikeInvalidAni(AniFile aniFile)
        {
            if (aniFile == null || aniFile.Items == null || aniFile.Items.Count == 0)
            {
                return true;
            }

            int frameCount = aniFile.Items.Count;
            int emptyImageCount = 0;
            for (int i = 0; i < frameCount; i++)
            {
                var img = aniFile.Items[i]?.Image;
                if (img == null || string.IsNullOrWhiteSpace(img.Img))
                {
                    emptyImageCount++;
                }
            }

            // 大量空图帧通常表示按错误格式解析（例如把脚本ANI按二进制读取）
            return frameCount >= 100 && emptyImageCount == frameCount;
        }

        //加载AniFileData 对应的NPK
        public Task LoadImagePack(bool isDesigner)
        {
            if (AniFileData == null)
            {
                return Task.CompletedTask;
            }
            if (PreviewBlocked)
            {
                return Task.CompletedTask;
            }
            if (ImagePack2Service.Instance.Count == 0) return Task.CompletedTask;
            if (ImagePack2Service.Instance.NpkImgDIC == null || ImagePack2Service.Instance.NpkImgDIC.Count == 0)
            {
                AppCore.Logger.Warning($"[ANI预览诊断] NpkImgDIC 为空，无法预览。文件：{FilePath}");
                return Task.CompletedTask;
            }
            Dictionary<string, List<ImagePack>> npkFileDic = new();
            // 统一做路径归一化，兼容不同版本中的大小写和斜杠差异
            Dictionary<string, UtImgFile> imgPathMap = new Dictionary<string, UtImgFile>(StringComparer.OrdinalIgnoreCase);
            foreach (var item in ImagePack2Service.Instance.NpkImgDIC)
            {
                string normalizedKey = NormalizeImgPath(item.Key);
                if (string.IsNullOrEmpty(normalizedKey) || imgPathMap.ContainsKey(normalizedKey))
                {
                    continue;
                }
                imgPathMap.Add(normalizedKey, item.Value);
            }

            int totalFrameCount = 0;
            int imageFrameCount = 0;
            int loadedImageCount = 0;
            int dicPathMissCount = 0;
            int dicIndexOutOfRangeCount = 0;
            int npkFileMissingCount = 0;
            int npkPathMissCount = 0;
            int npkIndexOutOfRangeCount = 0;
            bool abortedByProtection = false;
            int detailCount = 0;
            const int maxDetailCount = 15;
            StringBuilder detailBuilder = new StringBuilder();
            void AddDetail(string msg)
            {
                if (detailCount >= maxDetailCount)
                {
                    return;
                }
                detailBuilder.AppendLine(msg);
                detailCount++;
            }

            foreach (var frame in AniFileData.Items)
            {
                totalFrameCount++;
                if (frame.Image != null)
                {
                    imageFrameCount++;
                    //sprite/map/gent/pinetree.img
                    //ImagePack2Service.Instance.NpkImgDIC.TryGetValue(frame.Image.ImgFullPath, out UtImgFile val2);
                    string imgFullPath = NormalizeImgPath(ApplyImgPathFormatArgs(frame.Image.ImgFullPath));
                    if (!imgPathMap.TryGetValue(imgFullPath, out UtImgFile val))
                    {
                        dicPathMissCount++;
                        AddDetail($"[DIC未命中] frame={frame.Index} path={imgFullPath} raw={frame.Image.Img} index={frame.Image.Index}");
                        continue;
                    }
                    if (frame.Image.Index >= val.Count)
                    {
                        dicIndexOutOfRangeCount++;
                        AddDetail($"[DIC索引越界] frame={frame.Index} path={imgFullPath} index={frame.Image.Index} dicCount={val.Count}");
                        continue;
                    }

                    string npkFilePath = ImagePack2Service.Instance.GetNpkFilePath(val);
                    if (string.IsNullOrWhiteSpace(npkFilePath) || !System.IO.File.Exists(npkFilePath))
                    {
                        npkFileMissingCount++;
                        AddDetail($"[NPK不存在] frame={frame.Index} path={imgFullPath} npk={npkFilePath}");
                        continue;
                    }

                    if (!npkFileDic.TryGetValue(npkFilePath, out var imagePackList))
                    {
                        //读取时可能有错误 写完记得处理
                        imagePackList = NPK.Utils.NpkCoder.ReadNpk(npkFilePath);
                        npkFileDic.Add(npkFilePath, imagePackList ?? new List<ImagePack>());
                    }

                    var imagePack = imagePackList
                        ?.FirstOrDefault(it => string.Equals(NormalizeImgPath(it.Path), imgFullPath, StringComparison.OrdinalIgnoreCase));
                    if (imagePack == null)
                    {
                        npkPathMissCount++;
                        AddDetail($"[NPK路径未命中] frame={frame.Index} path={imgFullPath} npk={npkFilePath}");
                        continue;
                    }

                    var imgList = imagePack.ImgList;
                    if (imgList == null || frame.Image.Index >= imgList.Count)
                    {
                        npkIndexOutOfRangeCount++;
                        AddDetail($"[NPK图片索引越界] frame={frame.Index} path={imgFullPath} index={frame.Image.Index} imgListCount={(imgList == null ? -1 : imgList.Count)} npk={npkFilePath}");
                        continue;
                    }

                    if (!ImgLoadSuccess)
                    {
                        ImgLoadSuccess = true;
                    }
                    frame.Image.ImgFile = imgList[frame.Image.Index];
                    loadedImageCount++;
                }

                int failedImageCount = dicPathMissCount + dicIndexOutOfRangeCount + npkFileMissingCount + npkPathMissCount + npkIndexOutOfRangeCount;
                if (!isDesigner &&
                    loadedImageCount == 0 &&
                    imageFrameCount >= MaxMissFramesBeforeAbort &&
                    failedImageCount >= imageFrameCount)
                {
                    abortedByProtection = true;
                    AddDetail($"[保护中止] 连续{imageFrameCount}帧未加载到图片，已停止继续扫描。");
                    break;
                }
            }

            bool hasAbnormalIssue =
                dicIndexOutOfRangeCount > 0 ||
                npkFileMissingCount > 0 ||
                npkPathMissCount > 0 ||
                npkIndexOutOfRangeCount > 0 ||
                abortedByProtection;
            bool shouldPrintDetailLog = loadedImageCount == 0 || hasAbnormalIssue;
            if (shouldPrintDetailLog)
            {
                AppCore.Logger.Debug($"[ANI预览诊断] file={FilePath} totalFrames={totalFrameCount} imageFrames={imageFrameCount} loaded={loadedImageCount} dicPathMiss={dicPathMissCount} dicIndexOOR={dicIndexOutOfRangeCount} npkMissing={npkFileMissingCount} npkPathMiss={npkPathMissCount} npkIndexOOR={npkIndexOutOfRangeCount}");
                if (detailBuilder.Length > 0)
                {
                    AppCore.Logger.Debug("[ANI预览诊断详情]\r\n" + detailBuilder.ToString());
                }
            }
            if (imageFrameCount > 0 && loadedImageCount == 0)
            {
                AppCore.Logger.Warning($"ANI预览未加载到任何图片，请检查上方[ANI预览诊断]日志。文件：{FilePath}");
                return Task.CompletedTask;
            }

            //初始化图像效果
            foreach (var item in this.AniFileData.Items.Where(it => it?.Image?.ImgFile != null))
            {
                App.Current.Dispatcher.Invoke(() =>
                {
                    item.SetImageSourceEffect();
                });
            }

            return Task.CompletedTask;
        }

        private static string NormalizeImgPath(string imgPath)
        {
            if (string.IsNullOrWhiteSpace(imgPath))
            {
                return string.Empty;
            }
            return imgPath.Trim().Replace('\\', '/').ToLowerInvariant();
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
