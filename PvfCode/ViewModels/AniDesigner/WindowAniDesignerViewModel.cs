using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;

using Nito.AsyncEx;
using PvfCode.ViewModels.DocumentFolder.PreviewControls.Ani;
using PvfCode.Views.AniDesigner;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;

namespace PvfCode.ViewModels.AniDesigner
{
    /// <summary>
    /// ani 设计器 View Model
    /// </summary>
    public class WindowAniDesignerViewModel : ViewModelBase
    {
        public bool IsLoading
        {
            get { return GetProperty(() => IsLoading); }
            set { SetProperty(() => IsLoading, value); }
        }

        public string Title
        {
            get
            {
                if (this.IsOpen)
                {
                    return $"ani设计器  {this.AniFileGroup.FilePath}";
                }
                return "ani设计器";
            }
        }

        /// <summary>
        /// 是否打开了ANI
        /// </summary>
        public bool IsOpen
        {
            get { return GetProperty(() => IsOpen); }
            set { SetProperty(() => IsOpen, value); }
        }

        public AniFileGroup AniFileGroup
        {
            get
            {
                return GetProperty(() => AniFileGroup);
            }
            set
            {
                SetProperty(() => AniFileGroup, value);
                IsOpen = value != null;
            }
        }

        public FRAMEModel SelectedFrame
        {
            get
            {
                return GetProperty(() => SelectedFrame);
            }
            set
            {
                SetProperty(() => SelectedFrame, value);

                //value.Image.Img
                FrameProper = new MetadataExtendedSource(value, MetadataLocator.Create().AddMetadata(typeof(FRAMEModel), typeof(FrameProperData)));
            }
        }

        public MetadataExtendedSource FrameProper
        {
            get { return GetProperty(() => FrameProper); }
            set { SetProperty(() => FrameProper, value); }
        }

        /// <summary>
        /// 真实坐标
        /// </summary>
        public bool RealLocation
        {
            get { return GetProperty(() => RealLocation); }
            set { SetProperty(() => RealLocation, value); }
        }

        public WindowAniDesignerViewModel()
        {
        }

        public void LoadAniFileGroup(AniFileGroup aniFileGroup)
        {
            AniFileGroup = aniFileGroup;
        }

        #region Command

        [Command]
        public async void OnOpen(Window win)
        {
            WinOpenAniFileDialog dialog = new WinOpenAniFileDialog()
            {
                Owner = win,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };
            if (dialog.ShowDialog().Value)
            {
                var aniGroup = new AniFileGroup();
                var vm = (dialog.DataContext as WinOpenAniFileDialogViewModel);
                IsLoading = true;
                var loading = AppCore.CreateLoading("载入中...", win);
                loading.Show();
                if (!await Task.Run(() => aniGroup.LoadData(AppCore.ViewModelBase.PVF.GetFile(vm.FilePath), true)))
                {
                    IsLoading = false;
                    loading.Close();

                    return;
                }

                loading.Close();

                this.AniFileGroup = aniGroup;
                IsLoading = false;
            }
        }

        [Command]
        public void OnSave()
        {
        }

        [Command]
        public void OnClose()
        {
            CloseAni();
            this.AniFileGroup = null;
        }

        /// <summary>
        /// 播放动画
        /// </summary>
        [Command]
        public void OnPlay(bool isStop)
        {
            PlayStart(isStop);
        }

        //染色
        [Command]
        public void ImageDyeingChanged()
        {
            //if (SelectedFrame?.RGBA!= null)
            //{
            //this.SelectedFrame?.Image?.ImgFile?.AniImageDye(SelectedFrame.RGBA.ToColor());
            //}
        }

        #endregion Command

        #region 播放动画

        /// <summary>
        /// 是否正在播放动画
        /// </summary>
        public bool IsPlay
        {
            get { return GetProperty(() => IsPlay); }
            set { SetProperty(() => IsPlay, value); }
        }

        private CancellationTokenSource TokenSource { get; set; }
        private readonly AsyncLock _mutex = new AsyncLock();

        /// <summary>
        /// 播放开始
        /// </summary>
        public async void PlayStart(bool isStop)
        {
            if (isStop)
            {
                TokenSource.Cancel();
            }
            else
            {
                if (this.AniFileGroup != null && AniFileGroup.AniFileData.Items.Count > 0)
                {
                    using (await _mutex.LockAsync())
                    {
                        while (this.IsPlay)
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

        /// <summary>
        /// 播放任务
        /// </summary>
        public async void PlayTask()
        {
            IsPlay = true;

            try
            {
                while (TokenSource != null && !TokenSource.IsCancellationRequested)
                {
                    var items = this.AniFileGroup?.AniFileData?.Items;
                    if (items == null)
                    {
                        TokenSource?.Cancel();
                    }
                    else
                    {
                        foreach (var item in items.ToArray())
                        {
                            if (TokenSource.IsCancellationRequested)
                            {
                                break;
                            }
                            this.SelectedFrame = item;

                            if (item.DELAY < 10)
                            {
                                //避免卡死
                                await Task.Delay(20);
                            }
                            else
                            {
                                if (item.DELAY > 10000)
                                {
                                    //为避免一直等待 大于10秒的延迟修改为5秒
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
                //AppCore.Logger.Error("结束");
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "TextEditorPreviewViewModelAni.XL");
            }
            IsPlay = false;
        }

        #endregion 播放动画

        #region 帧属性

        public class FrameProperData : IMetadataProvider<FRAMEModel>
        {
            public void BuildMetadata(MetadataBuilder<FRAMEModel> builder)
            {
                builder.Property(it => it.Name).DisplayName("帧").Description("帧编号 禁止编辑").EndProperty()
                    .Property(it => it.Index).Hidden().EndProperty()
                    .Property(it => it.Image).DisplayName("贴图设定").EndProperty()
                    .Property(it => it.SHADOW).DisplayName("开启阴影").EndProperty()
                    .Property(it => it.COORD).DisplayName("单色效果").EndProperty()
                    .Property(it => it.PRELOAD).DisplayName("预加载").EndProperty()
                    .Property(it => it.IMAGE_RATE).DisplayName("缩放效果").Description("这个词条不仅仅可以用来改变 贴图显示的大小还可以进行翻转等操作\r\n[IMAGE RATE]//缩放\r\n0.5 0.5//这样写就是 缩小一倍的意思放大也是类似写法\r\n -1 1.0 前面这个-1的话就是翻转的意思，比如想要一个人物贴图\r\n转向右边就可以使用这个词条！但是NPC的话一般可以在地图调用里用Left词条来控制左右朝向，这里只是举个栗子！ \r\n摘录自台吧 By:@gs13678").EndProperty()

                    .Property(it => it.IMAGE_ROTATE).DisplayName("旋转图像").Description("").EndProperty()

                    .Property(it => it.RGBA).DisplayName("染色").Description("染色效果 RGBA").EndProperty()
                    .Property(it => it.GRAPHIC_EFFECT).DisplayName("特效").Description("特效").EndProperty()
                    .Property(it => it.DELAY).DisplayName("延迟").Description("毫秒 1000=1/S").EndProperty()
                    .Property(it => it.DAMAGE_TYPE).DisplayName("DAMAGE_TYPE").Description("").EndProperty()
                    .Property(it => it.PLAY_SOUND).DisplayName("播放声音").Description("播放声音").EndProperty()
                    .Property(it => it.SET_FLAG).DisplayName("SET_FLAG").Description("SET_FLAG").EndProperty()
                  .Property(it => it.FLIP_TYPE).DisplayName("翻转").Description("图像翻转\r\nHORIZON=平行\r\nVERTICAL=垂直\r\nALL=全部？").EndProperty()
                    .Property(it => it.LOOP_START).DisplayName("循环开始").Description("").EndProperty()
                    .Property(it => it.LOOP_END).DisplayName("循环结束").Description("").EndProperty()
                    .Property(it => it.CLIP).DisplayName("CLIP").Description("裁剪？").EndProperty()

                    ;

                //    ;
            }
        }

        #endregion 帧属性

        private void CloseAni()
        {
            TokenSource?.Cancel();
        }
    }
}