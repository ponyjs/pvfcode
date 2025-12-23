using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using Nito.AsyncEx;
using PvfCode.Services.PreviewPvfFileFolder;
using PvfCode.Services.PvfParsingNew;
using PvfCode.ViewModels.DocumentFolder.PreviewControls.Ani;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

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
        /// 是否为ALS文件（动画层脚本）
        /// </summary>
        private readonly bool _isAlsFile;

        /// <summary>
        /// ALS脚本解析器
        /// </summary>
        private AlsScriptParser _alsParser;

        /// <summary>
        /// 引用的动画数据缓存 (唯一名称 -> AniFileGroup)
        /// </summary>
        private Dictionary<string, AniFileGroup> _layerAnimations;

        /// <summary>
        /// 合成帧列表（用于ALS预览）
        /// </summary>
        private List<AlsCompositeFrame> _compositeFrames;

        /// <summary>
        /// 当前帧
        /// </summary>
        public FRAMEModel CurrentFrame
        {
            get { return GetProperty(() => CurrentFrame); }
            set { SetProperty(() => CurrentFrame, value); }
        }

        /// <summary>
        /// 当前帧的图层列表（用于ALS合成显示）
        /// </summary>
        public List<FRAMEModel> CurrentLayerFrames
        {
            get { return GetProperty(() => CurrentLayerFrames); }
            set { SetProperty(() => CurrentLayerFrames, value); }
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

        public FilePreviewData_Ani(PvfGroup pvf, PvfFile file, ImageSource imageSource = null, bool isAlsFile = false)
            : base(pvf, file, imageSource)
        {
            _isAlsFile = isAlsFile;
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

                if (_isAlsFile)
                {
                    // ALS文件处理
                    await LoadAlsDataAsync();
                }
                else
                {
                    // 普通ANI文件处理
                    await LoadAniDataAsync();
                }
            }
            catch (Exception ex)
            {
                Message = $"加载错误: {ex.Message}";
                IsLoading = false;
            }
        }

        /// <summary>
        /// 加载普通ANI文件数据
        /// </summary>
        private async Task LoadAniDataAsync()
        {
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

        /// <summary>
        /// 加载ALS文件数据（动画层脚本）
        /// </summary>
        private async Task LoadAlsDataAsync()
        {
            // 1. 读取ALS脚本内容（使用ScriptFileParserNew解析二进制格式）
            if (this.File.Data == null || this.File.DataLen <= 0)
            {
                Message = "ALS文件为空";
                IsLoading = false;
                return;
            }

            string alsContent;
            try
            {
                var parser = new ScriptFileParserNew(this.File, this.Pvf);
                alsContent = parser.PraseText();
            }
            catch (Exception ex)
            {
                Message = $"ALS文件解析错误: {ex.Message}";
                IsLoading = false;
                return;
            }

            if (string.IsNullOrWhiteSpace(alsContent))
            {
                Message = "ALS文件内容为空";
                IsLoading = false;
                return;
            }

            // 2. 解析ALS脚本
            _alsParser = new AlsScriptParser();
            if (!_alsParser.Parse(alsContent))
            {
                Message = "ALS脚本解析失败";
                IsLoading = false;
                return;
            }

            // 3. 获取父动画文件路径（去掉.als后缀）
            string alsFileName = this.File.FileName;
            string parentAniPath = alsFileName.Substring(0, alsFileName.Length - 4); // 去掉 ".als"

            // 获取父动画所在目录
            string parentDir = Path.GetDirectoryName(parentAniPath)?.Replace('\\', '/') ?? "";
            if (!string.IsNullOrEmpty(parentDir) && !parentDir.EndsWith("/"))
                parentDir += "/";

            // 4. 加载父动画
            if (!Pvf.FileList.TryGetValue(parentAniPath.ToLower(), out var parentAniFile) || parentAniFile == null)
            {
                Message = $"找不到父动画: {parentAniPath}";
                IsLoading = false;
                return;
            }

            _aniData = new AniFileGroup();
            bool success = await Task.Run(() => _aniData.LoadData(parentAniFile));
            if (!success || _aniData.AniFileData == null || _aniData.AniFileData.Items == null)
            {
                Message = "父动画加载失败";
                IsLoading = false;
                return;
            }

            // 5. 加载引用的动画层
            _layerAnimations = new Dictionary<string, AniFileGroup>();
            foreach (var kvp in _alsParser.UseAnimations)
            {
                string uniqueName = kvp.Key;
                string aniPath = kvp.Value;

                // 构建完整路径（相对于ALS文件所在目录，支持../相对路径）
                string fullAniPath = ResolveRelativePath(parentDir, aniPath);

                if (Pvf.FileList.TryGetValue(fullAniPath, out var layerAniFile) && layerAniFile != null)
                {
                    var layerAniGroup = new AniFileGroup();
                    if (await Task.Run(() => layerAniGroup.LoadData(layerAniFile)))
                    {
                        _layerAnimations[uniqueName] = layerAniGroup;
                    }
                }
            }

            // 6. 生成合成帧列表
            await Task.Run(() => BuildCompositeFrames());

            if (_compositeFrames == null || _compositeFrames.Count == 0)
            {
                Message = "无有效动画帧";
                IsLoading = false;
                return;
            }

            FrameCount = _compositeFrames.Count;

            // 7. 计算预览尺寸
            if (!CalculateAlsPreviewSize())
            {
                Message = "无图片数据";
                IsLoading = false;
                return;
            }

            IsLoaded = true;
            IsLoading = false;

            // 开始播放
            await StartPlayAsync();
        }

        /// <summary>
        /// 构建ALS合成帧列表
        /// </summary>
        private void BuildCompositeFrames()
        {
            _compositeFrames = new List<AlsCompositeFrame>();

            if (_aniData?.AniFileData?.Items == null)
                return;

            int parentFrameCount = _aniData.AniFileData.Items.Count;

            // 跟踪每个动画层的当前帧索引
            var layerFrameIndices = new Dictionary<string, int>();

            for (int i = 0; i < parentFrameCount; i++)
            {
                var parentFrame = _aniData.AniFileData.Items[i];
                var compositeFrame = new AlsCompositeFrame
                {
                    ParentFrame = parentFrame,
                    Delay = parentFrame.DELAY > 0 ? parentFrame.DELAY : 100,
                    LayerFrames = new List<AlsLayerFrameInfo>()
                };

                // 获取当前帧活跃的动画层
                var activeLayers = _alsParser.GetActiveLayersAtFrame(i);

                foreach (var layer in activeLayers)
                {
                    if (_layerAnimations.TryGetValue(layer.UniqueName, out var layerAni) &&
                        layerAni.AniFileData?.Items != null &&
                        layerAni.AniFileData.Items.Count > 0)
                    {
                        // 初始化或获取当前帧索引
                        if (!layerFrameIndices.ContainsKey(layer.UniqueName))
                        {
                            layerFrameIndices[layer.UniqueName] = 0;
                        }

                        int layerFrameIndex = layerFrameIndices[layer.UniqueName];
                        var layerFrame = layerAni.AniFileData.Items[layerFrameIndex % layerAni.AniFileData.Items.Count];

                        compositeFrame.LayerFrames.Add(new AlsLayerFrameInfo
                        {
                            UniqueName = layer.UniqueName,
                            LayerIndex = layer.LayerIndex,
                            Frame = layerFrame
                        });

                        // 递增帧索引
                        layerFrameIndices[layer.UniqueName] = (layerFrameIndex + 1) % layerAni.AniFileData.Items.Count;
                    }
                }

                // 按层号排序
                compositeFrame.LayerFrames.Sort((a, b) => a.LayerIndex.CompareTo(b.LayerIndex));

                _compositeFrames.Add(compositeFrame);
            }
        }

        /// <summary>
        /// 计算ALS预览尺寸
        /// </summary>
        private bool CalculateAlsPreviewSize()
        {
            if (_compositeFrames == null || _compositeFrames.Count == 0)
                return false;

            double minX = double.MaxValue;
            double minY = double.MaxValue;
            double maxX = double.MinValue;
            double maxY = double.MinValue;

            foreach (var compositeFrame in _compositeFrames)
            {
                // 处理父动画帧
                if (compositeFrame.ParentFrame?.Image?.ImgFile != null)
                {
                    var frame = compositeFrame.ParentFrame;
                    double left = frame.ActualX;
                    double top = frame.ActualY;
                    // 使用CompositeWidth/Height以支持FLIP_TYPE
                    double right = left + frame.CompositeWidth;
                    double bottom = top + frame.CompositeHeight;

                    if (left < minX) minX = left;
                    if (top < minY) minY = top;
                    if (right > maxX) maxX = right;
                    if (bottom > maxY) maxY = bottom;
                }

                // 处理动画层帧
                foreach (var layerInfo in compositeFrame.LayerFrames)
                {
                    if (layerInfo.Frame?.Image?.ImgFile != null)
                    {
                        var frame = layerInfo.Frame;
                        double left = frame.ActualX;
                        double top = frame.ActualY;
                        // 使用CompositeWidth/Height以支持FLIP_TYPE
                        double right = left + frame.CompositeWidth;
                        double bottom = top + frame.CompositeHeight;

                        if (left < minX) minX = left;
                        if (top < minY) minY = top;
                        if (right > maxX) maxX = right;
                        if (bottom > maxY) maxY = bottom;
                    }
                }
            }

            if (minX == double.MaxValue)
                return false;

            double contentWidth = maxX - minX;
            double contentHeight = maxY - minY;

            const double minSize = 100;
            const double maxSize = 500;
            const double padding = 20;

            PreviewWidth = Math.Max(minSize, Math.Min(maxSize, contentWidth + padding));
            PreviewHeight = Math.Max(minSize, Math.Min(maxSize, contentHeight + padding));

            CanvasOffsetX = (PreviewWidth / 2) - (minX + contentWidth / 2);
            CanvasOffsetY = (PreviewHeight / 2) - (minY + contentHeight / 2);

            return true;
        }

        /// <summary>
        /// 解析相对路径，支持 ../ 格式
        /// </summary>
        /// <param name="basePath">基础目录路径</param>
        /// <param name="relativePath">相对路径</param>
        /// <returns>解析后的完整路径（小写）</returns>
        private string ResolveRelativePath(string basePath, string relativePath)
        {
            // 规范化路径分隔符
            basePath = basePath.Replace('\\', '/').TrimEnd('/');
            relativePath = relativePath.Replace('\\', '/');

            // 如果是绝对路径（以/开头），直接返回
            if (relativePath.StartsWith("/"))
            {
                return relativePath.Substring(1).ToLower();
            }

            // 分割基础路径为目录列表
            var baseParts = new List<string>(basePath.Split(new[] { '/' }, StringSplitOptions.RemoveEmptyEntries));

            // 处理相对路径中的 ../
            while (relativePath.StartsWith("../"))
            {
                if (baseParts.Count > 0)
                {
                    baseParts.RemoveAt(baseParts.Count - 1);
                }
                relativePath = relativePath.Substring(3);
            }

            // 移除开头的 ./
            if (relativePath.StartsWith("./"))
            {
                relativePath = relativePath.Substring(2);
            }

            // 组合路径
            string result;
            if (baseParts.Count > 0)
            {
                result = string.Join("/", baseParts) + "/" + relativePath;
            }
            else
            {
                result = relativePath;
            }

            return result.ToLower();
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
                    // 帧的右下角坐标 - 使用CompositeWidth/Height以支持FLIP_TYPE
                    double right = left + frame.CompositeWidth;
                    double bottom = top + frame.CompositeHeight;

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

            // ALS模式检查合成帧，普通模式检查ANI数据
            if (_isAlsFile)
            {
                if (_compositeFrames == null || _compositeFrames.Count == 0)
                    return;
            }
            else
            {
                if (_aniData?.AniFileData?.Items == null || _aniData.AniFileData.Items.Count == 0)
                    return;
            }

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

                if (_isAlsFile)
                {
                    _ = Task.Run(() => PlayAlsLoopAsync(token));
                }
                else
                {
                    _ = Task.Run(() => PlayLoopAsync(token));
                }
            }
        }

        /// <summary>
        /// 播放循环（普通ANI）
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
        /// 播放循环（ALS合成动画）
        /// </summary>
        private async Task PlayAlsLoopAsync(CancellationToken token)
        {
            IsPlaying = true;

            try
            {
                if (_compositeFrames == null || _compositeFrames.Count == 0)
                    return;

                int frameCount = _compositeFrames.Count;

                while (!token.IsCancellationRequested && !_isDisposed)
                {
                    for (int i = 0; i < frameCount; i++)
                    {
                        if (token.IsCancellationRequested || _isDisposed)
                            break;

                        var compositeFrame = _compositeFrames[i];

                        // 在UI线程上更新 - 合成图像
                        Application.Current?.Dispatcher?.Invoke(() =>
                        {
                            if (!token.IsCancellationRequested && !_isDisposed)
                            {
                                // 设置当前帧为父动画帧（用于显示基础图像）
                                CurrentFrame = compositeFrame.ParentFrame;
                                CurrentFrameIndex = i + 1;

                                // 设置图层帧列表
                                if (compositeFrame.LayerFrames != null && compositeFrame.LayerFrames.Count > 0)
                                {
                                    CurrentLayerFrames = compositeFrame.LayerFrames.Select(lf => lf.Frame).ToList();
                                }
                                else
                                {
                                    CurrentLayerFrames = null;
                                }

                                // 更新帧信息，显示层数
                                int layerCount = compositeFrame.LayerFrames?.Count ?? 0;
                                FrameInfo = layerCount > 0
                                    ? $"{i + 1}/{frameCount} (+{layerCount}层)"
                                    : $"{i + 1}/{frameCount}";
                            }
                        });

                        if (token.IsCancellationRequested || _isDisposed)
                            break;

                        // 控制帧延迟
                        int delay = compositeFrame.Delay;
                        if (delay < 50)
                            delay = 50;
                        else if (delay > 5000)
                            delay = 5000;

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

            // 释放动画层资源
            if (_layerAnimations != null)
            {
                foreach (var ani in _layerAnimations.Values)
                {
                    ani?.Dispose();
                }
                _layerAnimations.Clear();
                _layerAnimations = null;
            }

            _compositeFrames?.Clear();
            _compositeFrames = null;
            _alsParser = null;

            _tokenSource?.Dispose();
            _tokenSource = null;

            CurrentFrame = null;
        }
    }

    /// <summary>
    /// ALS合成帧
    /// </summary>
    internal class AlsCompositeFrame
    {
        /// <summary>
        /// 父动画帧
        /// </summary>
        public FRAMEModel ParentFrame { get; set; }

        /// <summary>
        /// 帧延迟（毫秒）
        /// </summary>
        public int Delay { get; set; }

        /// <summary>
        /// 动画层帧列表
        /// </summary>
        public List<AlsLayerFrameInfo> LayerFrames { get; set; }
    }

    /// <summary>
    /// ALS动画层帧信息
    /// </summary>
    internal class AlsLayerFrameInfo
    {
        /// <summary>
        /// 动画唯一名称
        /// </summary>
        public string UniqueName { get; set; }

        /// <summary>
        /// 层号
        /// </summary>
        public int LayerIndex { get; set; }

        /// <summary>
        /// 帧数据
        /// </summary>
        public FRAMEModel Frame { get; set; }
    }
}
