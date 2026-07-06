using Microsoft.VisualStudio.TestTools.UnitTesting;
using PvfCode.Models.Options;
using PvfCode.Models.Options.Editor;
using PvfCode.Models.Options.Editor.ItemCodeHoverConfigModels;
using System.Threading;

namespace PvfCodeTest
{
    [TestClass]
    public class ConfigFileHotReloadWatcherTests
    {
        [TestMethod]
        public async Task ScheduleReload_ShouldInvokeReloadActionOnceAfterDebounce()
        {
            using var tempDir = new TempDirectory();
            var filePath = Path.Combine(tempDir.Path, "test.xml");
            await File.WriteAllTextAsync(filePath, "<root />");

            int reloadCount = 0;
            using var watcher = new ConfigFileHotReloadWatcher(
                filePath,
                () => Interlocked.Increment(ref reloadCount),
                debounceMilliseconds: 50);

            watcher.ScheduleReload();
            watcher.ScheduleReload();
            watcher.ScheduleReload();

            await Task.Delay(180);

            Assert.AreEqual(1, reloadCount);
        }

        [TestMethod]
        public void CreateSnapshot_ShouldKeepOpenedDocumentConfigAfterGlobalConfigReplaced()
        {
            var configer = new ItemCodeConvertItemNameConfiger
            {
                DIC = new Dictionary<string, List<KeyValuePair<string, ItemCodeHoverInfoBase>>>
                {
                    ["file.equ"] = new()
                    {
                        new KeyValuePair<string, ItemCodeHoverInfoBase>("[section]", new ItemCodeHoverInfoDefault
                        {
                            Description = "旧配置",
                            LstFileNames = new List<string> { "equipment" }
                        })
                    }
                }
            };
            var openedDocumentSnapshot = configer.CreateSnapshot();

            configer.DIC = new Dictionary<string, List<KeyValuePair<string, ItemCodeHoverInfoBase>>>
            {
                ["file.equ"] = new()
                {
                    new KeyValuePair<string, ItemCodeHoverInfoBase>("[section]", new ItemCodeHoverInfoDefault
                    {
                        Description = "新配置",
                        LstFileNames = new List<string> { "stackable" }
                    })
                }
            };

            var oldResult = ItemCodeConvertItemNameConfiger.Get(openedDocumentSnapshot, "file.equ", "[section]", 0, 1);
            var newResult = configer.Get("file.equ", "[section]", 0, 1);

            Assert.AreEqual("旧配置", oldResult.Single().Value.Description);
            Assert.AreEqual("新配置", newResult.Single().Value.Description);
        }

        private sealed class TempDirectory : IDisposable
        {
            public string Path { get; } = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "PvfCodeTest_" + Guid.NewGuid().ToString("N"));

            public TempDirectory()
            {
                Directory.CreateDirectory(Path);
            }

            public void Dispose()
            {
                if (Directory.Exists(Path))
                {
                    Directory.Delete(Path, true);
                }
            }
        }
    }
}
