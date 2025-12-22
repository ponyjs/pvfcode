using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using Nito.AsyncEx;
using PvfCode.Services.PreviewPvfFileFolder;
using PvfCode.ViewModels.DocumentFolder.PreviewControls.Ani;
using System;
using System.Linq;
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

        /// <summary>
        /// 预览框宽度
        /// </summary>
        public double PreviewWidth
        {
            get { return GetProperty(() => PreviewWidth); }
            set { SetProperty(() => PreviewWidth, value); }
        }

        /// <summary>
        /// 预览框高度
        /// </summary>
        public double PreviewHeight
        {
            get { return GetProperty(() => PreviewHeight); }
            set { SetProperty(() => PreviewHeight, value); }
        }

        /// <summary>
        /// Canvas X偏移量（用于居中显示）
        /// </summary>
        public double CanvasOffsetX
        {
            get { return GetProperty(() => CanvasOffsetX); }
            set { SetProperty(() => CanvasOffsetX, value); }
        }

        /// <summary>
        /// Canvas Y偏移量（用于居中显示）
        /// </summary>
        public double CanvasOffsetY
        {
            get { return GetProperty(() => CanvasOffsetY); }
            set { SetProperty(() => CanvasOffsetY, value); }
        }

        /// <summary>
        /// 帧信息显示文本
        /// </summary>
        public string FrameInfo
        {
            get { return GetProperty(() => FrameInfo); }
            set { SetProperty(() => FrameInfo, value); }
        }

        public FilePreviewData_Ani(PvfGroup pvf, PvfFile file, ImageSource imageSource = null)
            : base(pvf, file, imageSource)
        {
            _tokenSource = new CancellationTokenSource();
            Message = "";
            PreviewWidth = 200;  // 默认值
            PreviewHeight = 200;
            CanvasOffsetX = 0;
            CanvasOffsetY = 0;
            FrameInfo = "";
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

                // 计算所有帧的最大宽高，如果没有有效图片则不显示预览
                if (!CalculatePreviewSize())
                {
                    Message = "无图片数据";
                    IsLoading = false;
                    return;
                }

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
        /// 计算预览框大小和Canvas偏移量
        /// </summary>
        /// <returns>如果找到有效图片数据返回true，否则返回false</returns>
        private bool CalculatePreviewSize()
        {
            if (_aniData?.AniFileData?.Items == null || _aniData.AniFileData.Items.Count == 0)
                return false;

            // 计算所有帧的边界框
            double minX = double.MaxValue;
            double minY = double.MaxValue;
            double maxX = double.MinValue;
            double maxY = double.MinValue;

            foreach (var frame in _aniData.AniFileData.Items)
            {
                if (frame.Image?.ImgFile != null)
                {
                    // 帧的左上角坐标
                    double left = frame.ActualX;
                    double top = frame.ActualY;
                    // 帧的右下角坐标
                    double right = left + frame.Image.ImgFile.Size.Width;
                    double bottom = top + frame.Image.ImgFile.Size.Height;

                    if (left < minX) minX = left;
                    if (top < minY) minY = top;
                    if (right > maxX) maxX = right;
                    if (bottom > maxY) maxY = bottom;
                }
            }

            // 没有找到有效的图片数据
            if (minX == double.MaxValue)
                return false;

            // 计算内容的总宽高
            double contentWidth = maxX - minX;
            double contentHeight = maxY - minY;

            // 设置最小和最大尺寸限制
            const double minSize = 100;
            const double maxSize = 500;
            const double padding = 20;  // 边距

            // 设置预览框尺寸
            PreviewWidth = Math.Max(minSize, Math.Min(maxSize, contentWidth + padding));
            PreviewHeight = Math.Max(minSize, Math.Min(maxSize, contentHeight + padding));

            // 计算Canvas偏移量，使内容居中
            CanvasOffsetX = (PreviewWidth / 2) - (minX + contentWidth / 2);
            CanvasOffsetY = (PreviewHeight / 2) - (minY + contentHeight / 2);

            return true;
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
                                FrameInfo = $"{i + 1}/{frameCount}";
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
