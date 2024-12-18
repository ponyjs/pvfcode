using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using Nito.AsyncEx;
using PvfCode.Services.PvfParsingNew.EditorPrivew;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace PvfCode.ViewModels.DocumentFolder.AniNpkLineElement
{
    public class WindowPreviewAniViewModel : ViewModelBase, System.IDisposable
    {
        /// <summary>
        /// 真实坐标
        /// </summary>
        public bool RealLocation
        {
            get { return GetProperty(() => RealLocation); }
            set { SetProperty(() => RealLocation, value); }
        }

        public List<PrivewAniData> Items { get; set; }

        private CancellationTokenSource TokenSource { get; set; }

        public bool IsStart
        { get { return GetProperty(() => IsStart); } set { SetProperty(() => IsStart, value); } }

        public PrivewAniData Item
        { get { return GetProperty(() => Item); } set { SetProperty(() => Item, value); } }

        public WindowPreviewAniViewModel(IList<PrivewAniData> items)
        {
            this.Items = new List<PrivewAniData>(items);
            RealLocation = true;
        }

        [Command]
        public void OnLoaded()
        {
            OnPlay(false);
        }

        private readonly AsyncLock _mutex = new AsyncLock();

        [Command]
        public async void OnPlay(bool isStop)
        {
            if (isStop)
            {
                TokenSource.Cancel();
            }
            else
            {
                if (this.Items != null && this.Items.Count > 0)
                {
                    using (await _mutex.LockAsync())
                    {
                        while (this.IsStart)
                        {
                            if (!this.TokenSource.IsCancellationRequested)
                            {
                                TokenSource?.Cancel();
                            }
                            await Task.Delay(10);
                        }

                        //TokenSource.Dispose();
                        TokenSource = new CancellationTokenSource();

                        await Task.Run(PlayTask);
                    }
                }
            }
        }

        private async void PlayTask()
        {
            IsStart = true;
            try
            {
                while (TokenSource != null && !TokenSource.IsCancellationRequested)
                {
                    if (Items == null)
                    {
                        TokenSource.Cancel();
                    }
                    else
                    {
                        if (Items != null)
                        {
                            foreach (var item in Items)
                            {
                                this.Item = item;

                                if (item.Delay < 10)
                                {
                                    //避免卡死
                                    await Task.Delay(20);
                                }
                                else
                                {
                                    await Task.Delay(item.Delay);
                                }
                            }
                        }
                    }
                }
                //AppCore.Logger.Error("结束");
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "TextEditorPreviewViewModelAni.XL");
            }
            IsStart = false;
        }

        public void Dispose()
        {
        }
    }
}