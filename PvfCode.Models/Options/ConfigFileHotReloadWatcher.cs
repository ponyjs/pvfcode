using System.IO;
using System.Threading;

namespace PvfCode.Models.Options
{
    /// <summary>
    /// 监听单个配置文件，并对连续变更做防抖后触发重载。
    /// </summary>
    public sealed class ConfigFileHotReloadWatcher : IDisposable
    {
        private readonly string _filePath;
        private readonly Action _reloadAction;
        private readonly Action<Exception>? _errorHandler;
        private readonly int _debounceMilliseconds;
        private FileSystemWatcher? _watcher;
        private int _reloadVersion;
        private int _disposed;

        public ConfigFileHotReloadWatcher(string filePath, Action reloadAction, Action<Exception>? errorHandler = null, int debounceMilliseconds = 400)
        {
            _filePath = filePath ?? throw new ArgumentNullException(nameof(filePath));
            _reloadAction = reloadAction ?? throw new ArgumentNullException(nameof(reloadAction));
            _errorHandler = errorHandler;
            _debounceMilliseconds = debounceMilliseconds < 0 ? 0 : debounceMilliseconds;
        }

        public void Start()
        {
            ThrowIfDisposed();

            if (_watcher != null)
            {
                _watcher.EnableRaisingEvents = true;
                return;
            }

            var directory = Path.GetDirectoryName(_filePath);
            var fileName = Path.GetFileName(_filePath);

            if (string.IsNullOrWhiteSpace(directory) || string.IsNullOrWhiteSpace(fileName))
            {
                return;
            }

            _watcher = new FileSystemWatcher(directory, fileName)
            {
                IncludeSubdirectories = false,
                NotifyFilter = NotifyFilters.FileName | NotifyFilters.LastWrite | NotifyFilters.Size | NotifyFilters.CreationTime
            };

            _watcher.Changed += OnFileChanged;
            _watcher.Created += OnFileChanged;
            _watcher.Renamed += OnFileRenamed;
            _watcher.EnableRaisingEvents = true;
        }

        /// <summary>
        /// 对外暴露调度入口，便于手动触发和自动化测试。
        /// </summary>
        public void ScheduleReload()
        {
            if (Volatile.Read(ref _disposed) == 1)
            {
                return;
            }

            var version = Interlocked.Increment(ref _reloadVersion);
            _ = Task.Run(async () =>
            {
                try
                {
                    await Task.Delay(_debounceMilliseconds).ConfigureAwait(false);
                    if (Volatile.Read(ref _disposed) == 1 || version != Volatile.Read(ref _reloadVersion))
                    {
                        return;
                    }

                    _reloadAction();
                }
                catch (Exception ex)
                {
                    _errorHandler?.Invoke(ex);
                }
            });
        }

        private void OnFileChanged(object sender, FileSystemEventArgs e)
        {
            ScheduleReload();
        }

        private void OnFileRenamed(object sender, RenamedEventArgs e)
        {
            ScheduleReload();
        }

        private void ThrowIfDisposed()
        {
            if (Volatile.Read(ref _disposed) == 1)
            {
                throw new ObjectDisposedException(nameof(ConfigFileHotReloadWatcher));
            }
        }

        public void Dispose()
        {
            if (Interlocked.Exchange(ref _disposed, 1) == 1)
            {
                return;
            }

            if (_watcher == null)
            {
                return;
            }

            _watcher.EnableRaisingEvents = false;
            _watcher.Changed -= OnFileChanged;
            _watcher.Created -= OnFileChanged;
            _watcher.Renamed -= OnFileRenamed;
            _watcher.Dispose();
            _watcher = null;
        }
    }
}
