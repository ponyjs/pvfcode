using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using Nito.AsyncEx;
using PvfCode.Services.PvfParsingNew;
using PvfCode.ViewModels.DocumentFolder.PreviewControls.Ani;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;

namespace PvfCode.ViewModels.Preview
{
    /// <summary>
    /// OBJ(被动对象脚本) 文件预览数据：解析引用的 ANI 并叠加显示。
    /// [basic motion] 作为基础动画，[etc motion] 作为叠加图层。
    /// </summary>
    public class FilePreviewData_Obj : Services.PreviewPvfFileFolder.FilePreviewDataBase, IDisposable
    {
        private static readonly Regex BacktickRegex = new Regex("`([^`]*)`", RegexOptions.Compiled);
        private readonly AsyncLock _mutex = new AsyncLock();

        private bool _isDisposed;
        private bool _isParsed;
        private CancellationTokenSource _tokenSource;

        // 基础动画 (basic motion)
        private string _basicMotionPath;
        private AniFileGroup _basicMotionData;

        // 叠加动画层 (etc motion)
        private List<string> _etcMotionPaths = new List<string>();
        private Dictionary<string, AniFileGroup> _etcMotionData = new Dictionary<string, AniFileGroup>();

        // 合成帧列表
        private List<ObjCompositeFrame> _compositeFrames;

        private readonly Dictionary<string, IReadOnlyList<int>> _aniImgFormatArgsByPath = new Dictionary<string, IReadOnlyList<int>>();

        public FilePreviewData_Obj(PvfGroup pvf, PvfFile file, ImageSource imageSource = null)
            : base(pvf, file, imageSource)
        {
            ObjectName = "";
            Message = "";
            AniPaths = new ObservableCollection<string>();
            StringDataEntries = new ObservableCollection<ObjStringDataEntry>();
            PreviewWidth = 200;
            PreviewHeight = 200;
            CanvasOffsetX = 0;
            CanvasOffsetY = 0;
            FrameInfo = "";
        }

        public string ObjectName
        {
            get { return GetProperty(() => ObjectName); }
            set { SetProperty(() => ObjectName, value); }
        }

        public string Layer
        {
            get { return GetProperty(() => Layer); }
            set { SetProperty(() => Layer, value); }
        }

        public int? FloatingHeight
        {
            get { return GetProperty(() => FloatingHeight); }
            set { SetProperty(() => FloatingHeight, value); }
        }

        public bool IsLoading
        {
            get { return GetProperty(() => IsLoading); }
            set { SetProperty(() => IsLoading, value); }
        }

        public bool IsLoaded
        {
            get { return GetProperty(() => IsLoaded); }
            set { SetProperty(() => IsLoaded, value); }
        }

        public bool IsPlaying
        {
            get { return GetProperty(() => IsPlaying); }
            set { SetProperty(() => IsPlaying, value); }
        }

        public string Message
        {
            get { return GetProperty(() => Message); }
            set { SetProperty(() => Message, value); }
        }

        /// <summary>
        /// 所有发现的 ANI 路径（用于显示列表）
        /// </summary>
        public ObservableCollection<string> AniPaths
        {
            get { return GetProperty(() => AniPaths); }
            private set { SetProperty(() => AniPaths, value); }
        }

        /// <summary>
        /// 当前帧（基础动画）
        /// </summary>
        public FRAMEModel CurrentFrame
        {
            get { return GetProperty(() => CurrentFrame); }
            set { SetProperty(() => CurrentFrame, value); }
        }

        /// <summary>
        /// 当前帧的图层列表（etc motion 叠加层）
        /// </summary>
        public List<FRAMEModel> CurrentLayerFrames
        {
            get { return GetProperty(() => CurrentLayerFrames); }
            set { SetProperty(() => CurrentLayerFrames, value); }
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

        public ObservableCollection<ObjStringDataEntry> StringDataEntries
        {
            get { return GetProperty(() => StringDataEntries); }
            private set { SetProperty(() => StringDataEntries, value); }
        }

        [Command]
        public async void LoadData()
        {
            // 如果已经加载过数据，直接开始播放
            if (IsLoaded && !IsPlaying && !_isDisposed)
            {
                await StartPlayAsync();
                return;
            }

            if (_isDisposed || IsLoading)
                return;

            using (await _mutex.LockAsync())
            {
                if (_isDisposed || IsLoading || IsLoaded)
                    return;

                IsLoading = true;
                Message = "";

                try
                {
                    // 检查ImagePack2是否已加载
                    if (ImagePack2Service.Instance.Count == 0)
                    {
                        Message = "请先加载ImagePack2";
                        IsLoading = false;
                        return;
                    }

                    string objText = await Task.Run(ReadObjTextSafe);
                    ParseObjText(objText);

                    _isParsed = true;

                    // 检查是否有可用的动画
                    if (string.IsNullOrWhiteSpace(_basicMotionPath) && _etcMotionPaths.Count == 0)
                    {
                        Message = "未在 OBJ 中找到可预览的 ANI 引用";
                        IsLoading = false;
                        return;
                    }

                    // 加载动画数据
                    await LoadAnimationDataAsync();

                    if (_basicMotionData == null && _etcMotionData.Count == 0)
                    {
                        Message = "动画数据加载失败";
                        IsLoading = false;
                        return;
                    }

                    // 构建合成帧
                    await Task.Run(BuildCompositeFrames);

                    if (_compositeFrames == null || _compositeFrames.Count == 0)
                    {
                        Message = "无有效动画帧";
                        IsLoading = false;
                        return;
                    }

                    FrameCount = _compositeFrames.Count;

                    // 计算预览尺寸
                    if (!CalculatePreviewSize())
                    {
                        Message = "无图片数据";
                        IsLoading = false;
                        return;
                    }

                    IsLoaded = true;
                    IsLoading = false;

                    // 显示第一帧
                    ShowFirstFrame();

                    // 开始播放（在锁外启动，避免死锁）
                    StartPlayInternal();
                }
                catch (Exception ex)
                {
                    Message = $"OBJ 预览加载失败: {ex.Message}";
                    IsLoading = false;
                }
            }
        }

        /// <summary>
        /// 内部启动播放（不获取锁）
        /// </summary>
        private void StartPlayInternal()
        {
            if (!IsLoaded || _isDisposed || IsPlaying)
                return;

            if (_compositeFrames == null || _compositeFrames.Count == 0)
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

        /// <summary>
        /// 加载动画数据
        /// </summary>
        private async Task LoadAnimationDataAsync()
        {
            string baseDir = (Path.GetDirectoryName(File.FileName) ?? "").Replace('\\', '/');

            // 加载基础动画
            if (!string.IsNullOrWhiteSpace(_basicMotionPath))
            {
                string resolved = ResolveRelativePath(baseDir, _basicMotionPath);
                if (Pvf?.FileList != null && Pvf.FileList.TryGetValue(resolved, out var aniFile) && aniFile != null)
                {
                    _aniImgFormatArgsByPath.TryGetValue(resolved, out var args);
                    _basicMotionData = new AniFileGroup();
                    await Task.Run(() => _basicMotionData.LoadData(this.Pvf, aniFile, imgPathFormatArgs: args));
                }
            }

            // 加载叠加动画层
            foreach (var etcPath in _etcMotionPaths)
            {
                string resolved = ResolveRelativePath(baseDir, etcPath);
                if (Pvf?.FileList != null && Pvf.FileList.TryGetValue(resolved, out var aniFile) && aniFile != null)
                {
                    _aniImgFormatArgsByPath.TryGetValue(resolved, out var args);
                    var etcData = new AniFileGroup();
                    if (await Task.Run(() => etcData.LoadData(this.Pvf, aniFile, imgPathFormatArgs: args)))
                    {
                        _etcMotionData[resolved] = etcData;
                    }
                }
            }
        }

        /// <summary>
        /// 构建合成帧列表
        /// </summary>
        private void BuildCompositeFrames()
        {
            _compositeFrames = new List<ObjCompositeFrame>();

            // 确定基础帧数（取最长的动画）
            int maxFrameCount = 0;

            if (_basicMotionData?.AniFileData?.Items != null)
            {
                maxFrameCount = Math.Max(maxFrameCount, _basicMotionData.AniFileData.Items.Count);
            }

            foreach (var kvp in _etcMotionData)
            {
                if (kvp.Value?.AniFileData?.Items != null)
                {
                    maxFrameCount = Math.Max(maxFrameCount, kvp.Value.AniFileData.Items.Count);
                }
            }

            if (maxFrameCount == 0)
                return;

            for (int i = 0; i < maxFrameCount; i++)
            {
                var compositeFrame = new ObjCompositeFrame
                {
                    LayerFrames = new List<FRAMEModel>(),
                    Delay = 100 // 默认延迟
                };

                // 基础动画帧（循环播放）
                if (_basicMotionData?.AniFileData?.Items != null && _basicMotionData.AniFileData.Items.Count > 0)
                {
                    int basicIndex = i % _basicMotionData.AniFileData.Items.Count;
                    compositeFrame.BasicFrame = _basicMotionData.AniFileData.Items[basicIndex];
                    if (compositeFrame.BasicFrame.DELAY > 0)
                    {
                        compositeFrame.Delay = compositeFrame.BasicFrame.DELAY;
                    }
                }

                // 叠加层动画帧（循环播放）
                foreach (var kvp in _etcMotionData)
                {
                    if (kvp.Value?.AniFileData?.Items != null && kvp.Value.AniFileData.Items.Count > 0)
                    {
                        int etcIndex = i % kvp.Value.AniFileData.Items.Count;
                        var etcFrame = kvp.Value.AniFileData.Items[etcIndex];
                        compositeFrame.LayerFrames.Add(etcFrame);

                        // 如果没有基础动画，从叠加层获取延迟
                        if (compositeFrame.BasicFrame == null && etcFrame.DELAY > 0)
                        {
                            compositeFrame.Delay = etcFrame.DELAY;
                        }
                    }
                }

                _compositeFrames.Add(compositeFrame);
            }
        }

        /// <summary>
        /// 计算预览框尺寸
        /// </summary>
        private bool CalculatePreviewSize()
        {
            if (_compositeFrames == null || _compositeFrames.Count == 0)
                return false;

            double minX = double.MaxValue;
            double minY = double.MaxValue;
            double maxX = double.MinValue;
            double maxY = double.MinValue;

            foreach (var compositeFrame in _compositeFrames)
            {
                // 处理基础动画帧
                if (compositeFrame.BasicFrame?.Image?.ImgFile != null)
                {
                    var frame = compositeFrame.BasicFrame;
                    double left = frame.ActualX;
                    double top = frame.ActualY;
                    double right = left + frame.CompositeWidth;
                    double bottom = top + frame.CompositeHeight;

                    if (left < minX) minX = left;
                    if (top < minY) minY = top;
                    if (right > maxX) maxX = right;
                    if (bottom > maxY) maxY = bottom;
                }

                // 处理叠加层帧
                foreach (var layerFrame in compositeFrame.LayerFrames)
                {
                    if (layerFrame?.Image?.ImgFile != null)
                    {
                        double left = layerFrame.ActualX;
                        double top = layerFrame.ActualY;
                        double right = left + layerFrame.CompositeWidth;
                        double bottom = top + layerFrame.CompositeHeight;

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
        /// 显示第一帧
        /// </summary>
        private void ShowFirstFrame()
        {
            try
            {
                var first = _compositeFrames?.FirstOrDefault();
                if (first != null)
                {
                    Application.Current?.Dispatcher?.Invoke(() =>
                    {
                        CurrentFrame = first.BasicFrame;
                        // 创建新列表以确保触发绑定更新
                        CurrentLayerFrames = first.LayerFrames?.ToList();
                        CurrentFrameIndex = 1;
                        int layerCount = first.LayerFrames?.Count ?? 0;
                        FrameInfo = layerCount > 0
                            ? $"1/{FrameCount} (+{layerCount}层)"
                            : $"1/{FrameCount}";
                    });
                }
            }
            catch
            {
            }
        }

        /// <summary>
        /// 开始播放动画（外部调用）
        /// </summary>
        public async Task StartPlayAsync()
        {
            if (!IsLoaded || _isDisposed)
                return;

            if (_compositeFrames == null || _compositeFrames.Count == 0)
                return;

            if (IsPlaying)
                return;

            StartPlayInternal();
            await Task.CompletedTask;
        }

        /// <summary>
        /// 播放循环
        /// </summary>
        private async Task PlayLoopAsync(CancellationToken token)
        {
            IsPlaying = true;

            try
            {
                int frameCount = _compositeFrames.Count;

                while (!token.IsCancellationRequested && !_isDisposed)
                {
                    for (int i = 0; i < frameCount; i++)
                    {
                        if (token.IsCancellationRequested || _isDisposed)
                            break;

                        var compositeFrame = _compositeFrames[i];

                        // 在UI线程上更新
                        Application.Current?.Dispatcher?.Invoke(() =>
                        {
                            if (!token.IsCancellationRequested && !_isDisposed)
                            {
                                CurrentFrame = compositeFrame.BasicFrame;
                                // 创建新列表以确保触发绑定更新
                                CurrentLayerFrames = compositeFrame.LayerFrames?.ToList();
                                CurrentFrameIndex = i + 1;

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

        [Command]
        public void StopPlay()
        {
            try
            {
                _tokenSource?.Cancel();
            }
            catch
            {
            }
        }

        private string ReadObjTextSafe()
        {
            if (File == null)
                return "";

            // OBJ 属于脚本文件：统一走 ScriptFileParserNew（兼容 PVF 二进制脚本格式）
            var parser = new ScriptFileParserNew(File, Pvf);
            return parser.PraseText() ?? "";
        }

        private void ParseObjText(string text)
        {
            AniPaths.Clear();
            StringDataEntries.Clear();
            _aniImgFormatArgsByPath.Clear();
            _basicMotionPath = null;
            _etcMotionPaths.Clear();
            ObjectName = "";
            Layer = "";
            FloatingHeight = null;

            if (string.IsNullOrWhiteSpace(text))
                return;

            string baseDir = (Path.GetDirectoryName(File.FileName) ?? "").Replace('\\', '/');

            string currentTag = null;
            bool inStringData = false;
            bool inIntData = false;

            var stringData = new List<string>();
            var intData = new List<int>();

            var discoveredAniPaths = new List<string>();

            foreach (var rawLine in SplitLines(text))
            {
                if (_isDisposed)
                    return;

                string line = StripComments(rawLine).Trim();
                if (line.Length == 0)
                    continue;

                if (line.StartsWith("#"))
                    continue;

                if (line.StartsWith("[/"))
                {
                    string endTag = NormalizeTag(line);
                    if (endTag == "string data")
                        inStringData = false;
                    if (endTag == "int data")
                        inIntData = false;

                    currentTag = null;
                    continue;
                }

                if (line.StartsWith("["))
                {
                    currentTag = NormalizeTag(line);
                    inStringData = currentTag == "string data";
                    inIntData = currentTag == "int data";

                    string rest = ExtractRestAfterTag(line);
                    if (!string.IsNullOrWhiteSpace(rest))
                    {
                        ProcessValueLine(currentTag, rest, stringData, intData, discoveredAniPaths);
                    }
                    continue;
                }

                if (currentTag == null && !inStringData && !inIntData)
                    continue;

                ProcessValueLine(currentTag, line, stringData, intData, discoveredAniPaths);
            }

            // 生成 string/int 对照表（常见：每条 string 对应 2 个 int）
            BuildStringDataEntries(stringData, intData);

            // 去重、过滤并转成 PVF 规范路径（lower）
            foreach (var aniRef in discoveredAniPaths)
            {
                string resolved = ResolveRelativePath(baseDir, aniRef);
                if (string.IsNullOrWhiteSpace(resolved))
                    continue;

                if (!resolved.EndsWith(".ani", StringComparison.OrdinalIgnoreCase))
                    continue;

                if (Pvf?.FileList != null && Pvf.FileList.ContainsKey(resolved))
                {
                    if (!AniPaths.Contains(resolved))
                        AniPaths.Add(resolved);
                }
            }

            // 若 ANI 来源于 [string data]，则按条目索引绑定对应的 int data 参数（常见：每条 string 对应 2 个 int）
            // 同时将 [string data] 中的 ANI 也加入到动画加载列表
            foreach (var entry in StringDataEntries)
            {
                if (entry == null || string.IsNullOrWhiteSpace(entry.Value))
                    continue;
                if (!entry.Value.EndsWith(".ani", StringComparison.OrdinalIgnoreCase))
                    continue;

                string resolved = ResolveRelativePath(baseDir, entry.Value);
                if (string.IsNullOrWhiteSpace(resolved))
                    continue;
                if (Pvf?.FileList == null || !Pvf.FileList.ContainsKey(resolved))
                    continue;

                var args = new List<int>();
                if (entry.IntA.HasValue) args.Add(entry.IntA.Value);
                if (entry.IntB.HasValue) args.Add(entry.IntB.Value);

                if (args.Count > 0)
                {
                    _aniImgFormatArgsByPath[resolved] = args;
                }

                // 将 [string data] 中的 ANI 添加到叠加层列表（如果还没有基础动画，则作为基础动画）
                if (string.IsNullOrWhiteSpace(_basicMotionPath))
                {
                    _basicMotionPath = entry.Value;
                }
                else if (!_etcMotionPaths.Contains(entry.Value))
                {
                    _etcMotionPaths.Add(entry.Value);
                }
            }
        }

        private void BuildStringDataEntries(List<string> stringData, List<int> intData)
        {
            if (stringData == null || stringData.Count == 0)
                return;

            int pairCount = intData.Count / 2;
            for (int i = 0; i < stringData.Count; i++)
            {
                int? a = null;
                int? b = null;
                if (i < pairCount)
                {
                    a = intData[i * 2];
                    b = intData[i * 2 + 1];
                }
                else if (i < intData.Count)
                {
                    a = intData[i];
                }

                StringDataEntries.Add(new ObjStringDataEntry
                {
                    Index = i,
                    Value = stringData[i],
                    IntA = a,
                    IntB = b
                });
            }

            // 同步一个更友好的名字（若 obj 使用 string data 存名字，这里也能兜底）
            if (string.IsNullOrWhiteSpace(ObjectName))
            {
                var maybeName = stringData.FirstOrDefault(s => !string.IsNullOrWhiteSpace(s) && !s.Contains("/") && !s.EndsWith(".ani", StringComparison.OrdinalIgnoreCase));
                if (!string.IsNullOrWhiteSpace(maybeName))
                    ObjectName = maybeName;
            }
        }

        private void ProcessValueLine(
            string currentTag,
            string line,
            List<string> stringData,
            List<int> intData,
            List<string> discoveredAniPaths)
        {
            string tag = (currentTag ?? "").Trim();
            if (tag.Length == 0)
                return;

            if (tag == "name")
            {
                var v = ExtractFirstBacktick(line);
                if (!string.IsNullOrWhiteSpace(v))
                {
                    ObjectName = v;
                }
                return;
            }

            if (tag == "layer")
            {
                var v = ExtractFirstBacktick(line);
                if (!string.IsNullOrWhiteSpace(v))
                    Layer = v;
                return;
            }

            if (tag == "floating height")
            {
                var ints = ExtractInts(line).ToList();
                if (ints.Count > 0)
                    FloatingHeight = ints[0];
                return;
            }

            if (tag == "string data")
            {
                foreach (var s in ExtractBackticks(line))
                {
                    if (string.IsNullOrWhiteSpace(s))
                        continue;
                    stringData.Add(s);
                    if (s.EndsWith(".ani", StringComparison.OrdinalIgnoreCase))
                    {
                        discoveredAniPaths.Add(s);
                    }
                }
                return;
            }

            if (tag == "int data")
            {
                foreach (var n in ExtractInts(line))
                {
                    intData.Add(n);
                }
                return;
            }

            // 基础动画 [basic motion] - 作为底层
            if (tag == "basic motion")
            {
                var ani = ExtractFirstBacktick(line);
                if (!string.IsNullOrWhiteSpace(ani))
                {
                    _basicMotionPath = ani;
                    discoveredAniPaths.Add(ani);
                }
                return;
            }

            // 叠加动画层 [etc motion] - 叠加在 basic motion 之上
            if (tag == "etc motion")
            {
                foreach (var ani in ExtractBackticks(line))
                {
                    if (!string.IsNullOrWhiteSpace(ani))
                    {
                        _etcMotionPaths.Add(ani);
                        discoveredAniPaths.Add(ani);
                    }
                }
                return;
            }

            if (tag == "add object effect")
            {
                // 形如：`Animation/xxx.ani` 10 或者 1 `Animation/xxx.ani` 100
                var ani = ExtractFirstBacktick(line);
                if (!string.IsNullOrWhiteSpace(ani) && ani.EndsWith(".ani", StringComparison.OrdinalIgnoreCase))
                {
                    // 添加到叠加层列表
                    if (!_etcMotionPaths.Contains(ani))
                    {
                        _etcMotionPaths.Add(ani);
                    }
                    discoveredAniPaths.Add(ani);
                }
                return;
            }
        }

        private static IEnumerable<string> SplitLines(string text)
        {
            using var reader = new StringReader(text);
            string line;
            while ((line = reader.ReadLine()) != null)
            {
                yield return line;
            }
        }

        private static string StripComments(string line)
        {
            if (string.IsNullOrEmpty(line))
                return line;

            int idx = line.IndexOf("//", StringComparison.Ordinal);
            if (idx < 0)
                return line;

            // 保守：若注释出现在首个反引号之前，视为注释开始
            int backtick = line.IndexOf('`');
            if (backtick >= 0 && backtick < idx)
                return line;

            return line.Substring(0, idx);
        }

        private static string NormalizeTag(string line)
        {
            int open = line.IndexOf('[');
            int close = line.IndexOf(']');
            if (open < 0 || close <= open)
                return "";

            string tag = line.Substring(open + 1, close - open - 1).Trim();
            if (tag.StartsWith("/"))
                tag = tag.Substring(1).Trim();

            return tag.ToLowerInvariant();
        }

        private static string ExtractRestAfterTag(string line)
        {
            int close = line.IndexOf(']');
            if (close < 0 || close == line.Length - 1)
                return "";
            return line.Substring(close + 1).Trim();
        }

        private static string ExtractFirstBacktick(string line)
        {
            if (string.IsNullOrWhiteSpace(line))
                return null;

            var m = BacktickRegex.Match(line);
            if (!m.Success)
                return null;

            return m.Groups[1].Value?.Trim();
        }

        private static IEnumerable<string> ExtractBackticks(string line)
        {
            if (string.IsNullOrWhiteSpace(line))
                yield break;

            foreach (Match m in BacktickRegex.Matches(line))
            {
                var v = m.Groups[1].Value?.Trim();
                if (v != null)
                    yield return v;
            }
        }

        private static IEnumerable<int> ExtractInts(string line)
        {
            if (string.IsNullOrWhiteSpace(line))
                yield break;

            var parts = line.Split(new[] { ' ', '\t', ',' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (var p in parts)
            {
                if (int.TryParse(p, out var n))
                    yield return n;
            }
        }

        private static string ResolveRelativePath(string basePath, string relativePath)
        {
            if (string.IsNullOrWhiteSpace(relativePath))
                return null;

            basePath = (basePath ?? "").Replace('\\', '/').TrimEnd('/');
            relativePath = relativePath.Replace('\\', '/').Trim();

            // 绝对路径：去掉开头 /
            if (relativePath.StartsWith("/"))
            {
                return relativePath.TrimStart('/').ToLowerInvariant();
            }

            var baseParts = new List<string>(basePath.Split(new[] { '/' }, StringSplitOptions.RemoveEmptyEntries));

            while (relativePath.StartsWith("../", StringComparison.Ordinal))
            {
                if (baseParts.Count > 0)
                    baseParts.RemoveAt(baseParts.Count - 1);
                relativePath = relativePath.Substring(3);
            }

            if (relativePath.StartsWith("./", StringComparison.Ordinal))
            {
                relativePath = relativePath.Substring(2);
            }

            string result = baseParts.Count > 0
                ? string.Join("/", baseParts) + "/" + relativePath
                : relativePath;

            return result.Trim().TrimStart('/').ToLowerInvariant();
        }

        public void Dispose()
        {
            if (_isDisposed)
                return;

            _isDisposed = true;
            StopPlay();

            // 释放基础动画
            _basicMotionData?.Dispose();
            _basicMotionData = null;

            // 释放叠加动画层
            foreach (var kvp in _etcMotionData)
            {
                try
                {
                    kvp.Value?.Dispose();
                }
                catch
                {
                }
            }
            _etcMotionData.Clear();

            _compositeFrames?.Clear();
            _compositeFrames = null;

            _tokenSource?.Dispose();
            _tokenSource = null;

            CurrentFrame = null;
            CurrentLayerFrames = null;
        }

        public class ObjStringDataEntry
        {
            public int Index { get; set; }
            public string Value { get; set; }
            public int? IntA { get; set; }
            public int? IntB { get; set; }
        }
    }

    /// <summary>
    /// OBJ 合成帧
    /// </summary>
    internal class ObjCompositeFrame
    {
        /// <summary>
        /// 基础动画帧 (basic motion)
        /// </summary>
        public FRAMEModel BasicFrame { get; set; }

        /// <summary>
        /// 帧延迟（毫秒）
        /// </summary>
        public int Delay { get; set; } = 100;

        /// <summary>
        /// 叠加层动画帧列表 (etc motion)
        /// </summary>
        public List<FRAMEModel> LayerFrames { get; set; }
    }
}
