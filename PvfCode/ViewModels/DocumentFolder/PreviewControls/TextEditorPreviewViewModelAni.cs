using PvfCode.Controls.TextEditorFolder;
using System;
using System.Threading.Tasks;
using System.Threading;
using Nito.AsyncEx;
using DevExpress.Mvvm.DataAnnotations;
using PvfCode.ViewModels.DocumentFolder.PreviewControls.Ani;
using System.Windows;
using System.IO;
using Microsoft.Win32;

namespace PvfCode.ViewModels.DocumentFolder.PreviewControls
{
    /// <summary>
    /// Ani预览 ViewModel
    /// </summary>
    public class TextEditorPreviewViewModelAni : TextEditorPreviewViewModelBase
    {
        public FRAMEModel Item
        {
            get { return GetProperty(() => Item); }
            set { SetProperty(() => Item, value); }
        }

        private AniFileGroup AniData { get; set; }

        private CancellationTokenSource TokenSource { get; set; }

        /// <summary>
        /// 真实坐标
        /// </summary>
        public bool RealLocation
        {
            get { return GetProperty(() => RealLocation); }
            set { SetProperty(() => RealLocation, value); }
        }

        public TextEditorPreviewViewModelAni(TextEditorBase textEditorBase, PvfFile file) : base(textEditorBase, file)
        {
            TokenSource = new CancellationTokenSource();
        }

        public override void LoadData(string fileText)
        {
            try
            {
                if (AppSetting.Instance.EditConfig.ShowAniPreviewPanel)
                    ReadNpk(fileText);
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "TextEditorPreviewViewModelAni.LoadData");
            }
        }

        private async void ReadNpk(string fileText)
        {
            this.IsLoading = true;

            this.AniData = new AniFileGroup();
            if (ImagePack2Service.Instance.Count == 0)
            {
                AppCore.Logger.Warning("要预览ani请载入ImagePack2模型补丁 关闭ani预览就不会再看到此提示");
                IsLoading = false;
                return;
            }

            if (!await Task.Run(() => AniData.LoadData(this.File, fileText)))
            {
                IsLoading = false;
                return;
            }

            if (AniData?.PreviewBlocked == true)
            {
                AppCore.Logger.Warning($"ANI预览已禁用：帧数过大。文件：{this.File?.FileName}");
                IsLoading = false;
                return;
            }

            if (AniData?.ImgLoadSuccess != true)
            {
                AppCore.Logger.Warning($"ANI预览未加载到有效图片，已跳过播放。文件：{this.File?.FileName}");
                IsLoading = false;
                return;
            }
            LoadToken();
            IsLoading = false;
        }

        private readonly AsyncLock _mutex = new AsyncLock();

        private async void LoadToken()
        {
            try
            {
                using (await _mutex.LockAsync())
                {
                    while (!this.Over)
                    {
                        if (!this.TokenSource.IsCancellationRequested)
                        {
                            TokenSource?.Cancel();
                        }
                        await Task.Delay(10);
                    }

                    TokenSource = new CancellationTokenSource();
                    await Task.Run(() => XL(), TokenSource.Token);
                }
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "TextEditorPreviewViewModelAni.LoadToken");
            }
        }

        private bool Over = true;

        private async Task XL()
        {
            Over = false;
            try
            {
                while (TokenSource != null && !TokenSource.IsCancellationRequested)
                {
                    if (this.AniData == null)
                    {
                        TokenSource?.Cancel();
                    }
                    else
                    {
                        if (AniData != null && AniData.AniFileData != null)
                        {
                            foreach (var item in AniData.AniFileData.Items.ToArray())
                            {
                                if (TokenSource == null || TokenSource.IsCancellationRequested)
                                {
                                    break;
                                }
                                this.Item = item;
                                if (item.DELAY < 20)
                                {
                                    await Task.Delay(20);
                                }
                                else if (item.DELAY > 5000)
                                {
                                    await Task.Delay(5000);
                                }
                                else
                                {
                                    await Task.Delay(item.DELAY);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "TextEditorPreviewViewModelAni.XL");
            }
            Over = true;
        }

        /// <summary>
        /// 显示贴图路径
        /// </summary>
        [Command]
        public void OnShowImagePath()
        {
            if (Item == null || Item.Image == null || string.IsNullOrEmpty(Item.Image.Img))
            {
                AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_NoImageData") ?? "没有贴图数据");
                return;
            }

            string path = Item.Image.ImgFullPath;
            Clipboard.SetText(path);
            AppCore.Logger.Success(string.Format(
                AppSetting.Instance.GetIlogger()?.GetStr("mess_ImagePathCopied") ?? "贴图路径已复制：{0}",
                path));
        }

        /// <summary>
        /// 提取贴图
        /// </summary>
        [Command]
        public void OnExtractImage()
        {
            if (Item == null || Item.Image == null || Item.Image.ImgFile == null)
            {
                AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_NoImageData") ?? "没有贴图数据");
                return;
            }

            var imgFile = Item.Image.ImgFile;
            var saveDialog = new SaveFileDialog
            {
                Filter = "PNG Image|*.png",
                FileName = $"{Path.GetFileNameWithoutExtension(Item.Image.Img)}_{Item.Image.Index}.png"
            };

            if (saveDialog.ShowDialog() == true)
            {
                try
                {
                    var encoder = new System.Windows.Media.Imaging.PngBitmapEncoder();
                    encoder.Frames.Add(System.Windows.Media.Imaging.BitmapFrame.Create(
                        imgFile.GetImageSouce() as System.Windows.Media.Imaging.BitmapSource));

                    using (var stream = System.IO.File.Create(saveDialog.FileName))
                    {
                        encoder.Save(stream);
                    }

                    AppCore.Logger.Success(string.Format(
                        AppSetting.Instance.GetIlogger()?.GetStr("mess_ImageExtractSuccess") ?? "贴图已保存：{0}",
                        saveDialog.FileName));
                }
                catch (Exception ex)
                {
                    AppCore.Logger.Error(string.Format(
                        AppSetting.Instance.GetIlogger()?.GetStr("mess_ImageExtractFailed") ?? "贴图保存失败：{0}",
                        ex.Message));
                }
            }
        }

        public override void Dispose()
        {
            Item = null;
            AniData?.Dispose();
            AniData = null;
            TokenSource?.Cancel();
            Editor = null;
            TokenSource = null;
            this.File = null;
        }

        public override void Refresh(string fileText)
        {
            this.IsLoaded = false;
            LoadData(fileText);
        }

        public override void Uninstall()
        {
            TokenSource?.Cancel();
        }
    }
}
