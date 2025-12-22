using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using Nito.AsyncEx;
using PvfCode.Services.PreviewPvfFileFolder;
using PvfCode.ViewModels.DocumentFolder.PreviewControls.Ani;
using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;

namespace PvfCode.ViewModels.Preview
{
    /// <summary>
    /// ANI文件预览数据
    /// </summary>
    public class FilePreviewData_Ani : FilePreviewDataBase, IDisposable
    {
        private AniFileGroup _aniData;
        private CancellationTokenSource _tokenSource;
        private readonly AsyncLock _mutex = new AsyncLock();
        private bool _isDisposed = false;

        /// <summary>
        /// 当前帧
        /// </summary>
        public FRAMEModel CurrentFrame
        {
            get { return GetProperty(() => CurrentFrame); }
            set { SetProperty(() => CurrentFrame, value); }
        }

        /// <summary>
        /// 是否正在播放
        /// </summary>
        public bool IsPlaying
        {
            get { return GetProperty(() => IsPlaying); }
            set { SetProperty(() => IsPlaying, value); }
        }

        /// <summary>
        /// 是否已加载
        /// </summary>
        public bool IsLoaded
        {
            get { return GetProperty(() => IsLoaded); }
            set { SetProperty(() => IsLoaded, value); }
        }

        /// <summary>
        /// 是否正在加载
        /// </summary>
        public bool IsLoading
        {
            get { return GetProperty(() => IsLoading); }
            set { SetProperty(() => IsLoading, value); }
        }

        /// <summary>
        /// 提示信息（当无法预览时显示）
        /// </summary>
        public string Message
        {
            get { return GetProperty(() => Message); }
            set { SetProperty(() => Message, value); }
        }

        /// <summary>
        /// 帧总数
        /// </summary>
        public int FrameCount
        {
            get { return GetProperty(() => FrameCount); }
            set { SetProperty(() => FrameCount, value); }
        }

        /// <summary>
        /// 当前帧索引
        /// </summary>
        public int CurrentFrameIndex
        {
            get { return GetProperty(() => CurrentFrameIndex); }
            set { SetProperty(() => CurrentFrameIndex, value); }
        }

        public FilePreviewData_Ani(PvfGroup pvf, PvfFile file, ImageSource imageSource = null)
            : base(pvf, file, imageSource)
        {
            _tokenSource = new CancellationTokenSource();
            Message = "";
        }

        /// <summary>
        /// 加载数据命令
        /// </summary>
        [Command]
        public async void LoadData()
        {
            // 如果已经加载过数据，直接开始播放
            if (IsLoaded && !IsPlaying && !_isDisposed)
            {
                await StartPlayAsync();
                return;
            }
            await LoadDataAsync();
        }

        /// <summary>
        /// 加载ANI数据
        /// </summary>
        public async Task LoadDataAsync()
        {
            if (IsLoaded || IsLoading || _isDisposed)
                return;

            IsLoading = true;

            try
            {
                // 检查ImagePack2是否已加载
                if (ImagePack2Service.Instance.Count == 0)
                {
                    Message = "请先加载ImagePack2";
                    IsLoading = false;
                    return;
                }

                _aniData = new AniFileGroup();

                bool success = await Task.Run(() => _aniData.LoadData(this.File));

                if (!success || _aniData.AniFileData == null || _aniData.AniFileData.Items == null || _aniData.AniFileData.Items.Count == 0)
                {
                    Message = "ANI数据加载失败";
                    IsLoading = false;
                    return;
                }

                FrameCount = _aniData.AniFileData.Items.Count;
                IsLoaded = true;
                IsLoading = false;

                // 加载完成后自动开始播放
                await StartPlayAsync();
            }
            catch (Exception ex)
            {
                Message = $"加载错误: {ex.Message}";
                IsLoading = false;
            }
        }

        /// <summary>
        /// 开始播放动画
        /// </summary>
        public async Task StartPlayAsync()
        {
            if (!IsLoaded || _isDisposed)
                return;

            if (_aniData?.AniFileData?.Items == null || _aniData.AniFileData.Items.Count == 0)
                return;

            using (await _mutex.LockAsync())
            {
                // 如果正在播放，不重复启动
                if (IsPlaying)
                    return;

                // 取消之前的播放
                if (_tokenSource != null)
                {
                    _tokenSource.Cancel();
                    _tokenSource.Dispose();
                    _tokenSource = null;
                }

                _tokenSource = new CancellationTokenSource();
                var token = _tokenSource.Token;
                _ = Task.Run(() => PlayLoopAsync(token));
            }
        }

        /// <summary>
        /// 播放循环
        /// </summary>
        private async Task PlayLoopAsync(CancellationToken token)
        {
            IsPlaying = true;

            try
            {
                var items = _aniData?.AniFileData?.Items;
                if (items == null || items.Count == 0)
                    return;

                int frameCount = items.Count;

                while (!token.IsCancellationRequested && !_isDisposed)
                {
                    for (int i = 0; i < frameCount; i++)
                    {
                        if (token.IsCancellationRequested || _isDisposed)
                            break;

                        var frame = items[i];

                        // 在UI线程上更新
                        Application.Current?.Dispatcher?.Invoke(() =>
                        {
                            if (!token.IsCancellationRequested && !_isDisposed)
                            {
                                CurrentFrame = frame;
                                CurrentFrameIndex = i + 1;
                            }
                        });

                        if (token.IsCancellationRequested || _isDisposed)
                            break;

                        // 控制帧延迟
                        int delay = frame.DELAY;
                        if (delay < 50)
                            delay = 50;  // 最小50ms防止卡顿
                        else if (delay > 5000)
                            delay = 5000;  // 最大5秒

                        await Task.Delay(delay, token);
                    }
                }
            }
            catch (OperationCanceledException)
            {
                // 正常取消
            }
            catch (Exception)
            {
                // 忽略播放错误
            }
            finally
            {
                IsPlaying = false;
            }
        }

        /// <summary>
        /// 停止播放命令
        /// </summary>
        [Command]
        public void StopPlay()
        {
            try
            {
                _tokenSource?.Cancel();
            }
            catch
            {
                // 忽略取消错误
            }
        }

        /// <summary>
        /// 释放资源
        /// </summary>
        public void Dispose()
        {
            if (_isDisposed)
                return;

            _isDisposed = true;
            StopPlay();

            _aniData?.Dispose();
            _aniData = null;

            _tokenSource?.Dispose();
            _tokenSource = null;

            CurrentFrame = null;
        }
    }
}
