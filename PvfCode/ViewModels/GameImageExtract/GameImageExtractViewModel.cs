using DevExpress.Data.Async;
using DevExpress.Data.Filtering;
using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using DevExpress.Pdf.Xmp;
using PvfCode.NPK.Utils;
using PvfCode.NPK.Utils.Models;
using Swordfish.NET.Collections;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Xml.Linq;
using Utools.内存;

namespace PvfCode.ViewModels.GameImageExtract
{
    public class GameImageExtractViewModel : ViewModelBase, IDisposable
    {
        public ConcurrentObservableDictionary<string, ImageInfo> LogList { get; set; }

        private Dictionary<string, List<ImagePack>> NpkList { get; set; }

        public KeyValuePair<string, ImageInfo>? CurrentLog
        {
            get
            {
                return GetProperty(() => CurrentLog);
            }
            set
            {
                SetProperty(() => CurrentLog, value);
                if (value != null && value.Value.Value.IndexItems?.Any() == true)
                {
                    CurrentIndex = value.Value.Value.IndexItems.FirstOrDefault();
                }
            }
        }

        public uint? CurrentIndex
        {
            get { return GetProperty(() => CurrentIndex); }
            set { SetProperty(() => CurrentIndex, value, CurrentIndexChanged); }
        }

        public ImgFile? CurrentImgFile
        {
            get { return GetProperty(() => CurrentImgFile); }
            set { SetProperty(() => CurrentImgFile, value, CurrentIndexChanged); }
        }

        private void CurrentIndexChanged()
        {
            if (!SetCurrentItem())
            {
                CurrentImgFile = null;
            }
        }

        private bool SetCurrentItem()
        {
            if (CurrentIndex == null || CurrentLog == null) return false;
            var imgService = ImagePack2Service.Instance;
            var arr = CurrentLog.Value.Key.Split("----");
            if (arr?.Any() == false) return false;

            string imgPath = "sprite/" + arr[0].ToLower().Replace("\\", "/");

            if (!imgService.NpkImgDIC.TryGetValue(imgPath, out var imgInfo) || imgInfo == null) return false;
            string npkFilePath = imgService.GetNpkFilePath(imgInfo);
            if (!this.NpkList.TryGetValue(npkFilePath, out var packs))
            {
                packs = NpkCoder.ReadNpk(npkFilePath);
                NpkList.Add(npkFilePath, packs);
            }
            var img = packs.Where(it => it.Path == imgPath).FirstOrDefault();
            if (img == null) return false;
            if (CurrentIndex >= img.Count) return false;
            CurrentImgFile = img.ImgList[(int)CurrentIndex];
            return true;
        }

        public bool IsStart
        {
            get
            {
                return GetProperty(() => IsStart);
            }
            set
            {
                SetProperty(() => IsStart, value);
            }
        }

        private HwndSource _source;

        public GameImageExtractViewModel()
        {
            NpkList = new Dictionary<string, List<ImagePack>>();
            LogList = new();
        }

        [Command]
        public void OnStart(Window win)
        {
            Start(win);
        }

        [Command]
        public void OnStop()
        {
            Stop();
        }

        [Command]
        public void OnClearLog()
        {
            this.LogList.Clear();
        }

        public void Start(Window win)
        {
            if (_source == null)
            {
                // 获取窗口句柄
                _source = HwndSource.FromHwnd(new WindowInteropHelper(win).Handle);
                // 注册鼠标事件钩子函数
                _source.AddHook(WndProc);
            }

            Task.Run(inits);
        }

        private MemoryUtils _mem;
        private Process process;

        public void inits()
        {
            //Thread.Sleep(1000);

            process = MemoryUtils.GetProcessByProcessName("dnf");

            if (process == null)
            {
                throw new Exception($"没有找到进程:dontstarve_steam,请先启动后,再使用该功能");
            }

            _mem = new MemoryUtils(process.Id);

            IntPtr getmodule()
            {
                IntPtr peb = IntPtr.Zero;
                int aaaa = _mem.QueryInformationProcess(out peb);
                if (aaaa == 0)
                {
                    int ldr = _mem.ReadToInt(peb + 0xC);//0xC
                    int start = ldr + 0xC;
                    int current = _mem.ReadToInt((IntPtr)start);
                    const string modulename = "USER32.DLL";
                    const string modulename2 = "user32.dll";
                    while (current != start)
                    {
                        int aaa = _mem.ReadToInt((IntPtr)current + 0x30);//0x30
                        string sss = Encoding.Unicode.GetString(_mem.ReadToBytes((IntPtr)aaa, 512));

                        bool tru = sss.Contains(modulename);
                        bool tru2 = sss.Contains(modulename2);
                        if (tru || tru2)
                        {
                            IntPtr moduleaddre = (IntPtr)_mem.ReadToInt((IntPtr)current + 0x18);
                            return moduleaddre;
                        }
                        current = _mem.ReadToInt((IntPtr)current);
                    }
                }
                return IntPtr.Zero;
            }

            IntPtr gethandleaddre(IntPtr handle, string addrename)
            {
                IMAGE_DOS_HEADER dos = _mem.ReadObject<IMAGE_DOS_HEADER>(handle);
                IMAGE_EXPORT_DIRECTORY exports;
                IMAGE_NT_HEADER32 nt = _mem.ReadObject<IMAGE_NT_HEADER32>((IntPtr)(handle.ToInt32() + dos.e_lfanew));

                exports = _mem.ReadObject<IMAGE_EXPORT_DIRECTORY>((IntPtr)(handle.ToInt32() + nt.OptionalHeader.DataDirectory[0].VirtualAddress));
                for (int i = 0; i < exports.NumberOfFunctions; i++)
                {
                    int offset = _mem.ReadToInt((IntPtr)(handle.ToInt32() + (exports.AddressOfNames + i * 4)));
                    string sss = Encoding.ASCII.GetString(_mem.ReadToBytes((IntPtr)(handle.ToInt32() + offset), 256));
                    string[] asda = sss.Split('\0');
                    bool tru = asda[0].Contains(addrename);
                    if (tru)
                    {
                        Int16 ordinal = _mem.ReadToShort((IntPtr)(handle.ToInt32() + exports.AddressOfNameOrdinals + i * 2));
                        int function = _mem.ReadToInt((IntPtr)(handle.ToInt32() + exports.AddressOfFunctions + ordinal * 4));
                        return handle + function;
                    }
                }
                return IntPtr.Zero;
            }

            IntPtr allo = _mem.AllocMemory(1024);

            int flag = 9527;

            IntPtr hwindow = _mem.FindWindow("321asd4");

            IntPtr userhandle = getmodule();

            IntPtr sendaddress = gethandleaddre(userhandle, "SendMessageA");

            _mem.WriteInt(allo + 108, hwindow.ToInt32());

            _mem.WriteInt(allo + 100, flag);

            byte[] code = new byte[] { 96, 106, 0, 84, 255, 53, 8, 1, 150, 15, 255, 53, 0, 1, 150, 15, 232, 211, 142, 33, 103, 97, 85, 139, 236, 93, 233, 81, 7, 134, 241 };

            _mem.BuilderValue(code, 6, allo + 100);

            _mem.BuilderValue(code, 12, allo + 108);

            _mem.BuilderValue(code, 17, sendaddress - (allo.ToInt32() + 21));

            _mem.BuilderValue(code, 27, (_mem.GetMainModuleByProcessName("dnf") + 0xDC0770) - (allo.ToInt32() + 31));

            _mem.WriteByteArray(allo, code);

            IntPtr Vtableaddre = _mem.GetMemoryAddress("dnf", 0x1B4684C, 0x0, 0x10);

            Console.WriteLine("Vtableaddre:{0:x}", Vtableaddre);
            Console.WriteLine("allo:{0:x}", allo.ToInt32());

            _mem.WriteInt(Vtableaddre, allo.ToInt32());
            int a = 0;
            IsStart = true;
        }

        public void Stop()
        {
            //_source?.RemoveHook(WndProc);
            //_source?.Dispose();
            IsStart = false;
        }

        private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            if (msg == 9527 && IsStart)
            {
                SelfStruct selfStruct = _mem.ReadObject<SelfStruct>(wParam);
                //Add(selfStruct); return IntPtr.Zero;

                string imgPath = Encoding.Unicode.GetString(_mem.ReadToBytes((IntPtr)selfStruct.addre11, 256));
                uint imgIndex = selfStruct.addre12;
                var arr = imgPath.Split("\0");
                var name = string.Join("----", arr);

                if (imgIndex > 0XFFF)
                {
                    name+= Encoding.Unicode.GetString(_mem.ReadToBytes((IntPtr)selfStruct.addre12, 256));
                }
                if (!this.LogList.TryGetValue(name, out var list))
                {
                    list = new()
                    {
                        Test = GetStruceData(selfStruct),
                        AllValue = GetAllValue(selfStruct)
                    };

                    LogList.Add(name, list);
                }

                if (!list.IndexItems.Contains(imgIndex))
                {
                    if (imgIndex > 1000)
                    {
                        var s = 1;
                    }
                    list.IndexItems.Add(imgIndex);
                }

                //Type structType = typeof(SelfStruct);
                //FieldInfo[] fields = structType.GetFields(BindingFlags.Public | BindingFlags.Instance);
                //for (int i = 0; i < fields.Length; i++)
                //{
                //    var val = fields[i].GetValue(selfStruct);
                //    if (val == null) continue;
                //    if (i > 0 && val is uint uin && uin >= 0 && uin < 0xFFF)
                //    {
                //        var imgPtr = fields[i - 1].GetValue(selfStruct);
                //        if (imgPtr == null) continue;
                //        var bytes = _mem.ReadToBytes((IntPtr)(uint)imgPtr, 256);
                //        string imgName = Encoding.Unicode.GetString(_mem.ReadToBytes((IntPtr)(uint)imgPtr, 256));

                //        if (imgName != null && (imgName.Contains("/") || imgName.Contains("/")))
                //        {
                //            var arr = imgName.Split("\0");
                //            if (arr[0] == "Item/stackable/cash.img" && uin == 18)
                //            {
                //                var t3 = Encoding.Unicode.GetString(_mem.ReadToBytes((IntPtr)(uint)fields[i+4].GetValue(selfStruct), 256));
                //                var t = 1;
                //            }
                //            var name = string.Join("----", arr);
                //            if (!this.LogList.TryGetValue(name, out var list))
                //            {
                //                list = new()
                //                {
                //                    Value = uin,
                //                    Name = fields[i].Name
                //                };

                //                LogList.Add(name, list);
                //            }
                //            if (!list.IndexItems.Contains(uin))
                //            {
                //                list.IndexItems.Add(uin);
                //            }
                //            //Console.WriteLine($"Img:{imgName},Index:{uin}");
                //        }
                //    }
                //}
            }

            // 返回零表示未处理该消息
            return IntPtr.Zero;
            return wParam;
        }

        private void Add(SelfStruct selfStruct)
        {
            Type structType = typeof(SelfStruct);
            FieldInfo[] fields = structType.GetFields(BindingFlags.Public | BindingFlags.Instance);
            for (int i = 0; i < fields.Length; i++)
            {
                var val = fields[i].GetValue(selfStruct);
                if (val == null) continue;
                if (i > 0 && val is uint imgIndex && imgIndex >= 0 && imgIndex < 0xFFF)
                {
                    string text = Encoding.Unicode.GetString(_mem.ReadToBytes((IntPtr)(uint)(fields[i - 1].GetValue(selfStruct)), 2560));
                    var arr = text.Split("\0");
                    var imgPath = string.Join("----", arr);
                    if (imgPath.ToLower().Contains("/") || imgPath.Contains("\\"))
                    {
                        if (!this.LogList.TryGetValue(imgPath, out var list))
                        {
                            list = new()
                            {
                                Name = fields[i - 1].Name,
                                Value = fields[i - 1].GetValue(selfStruct),
                                Test = GetStruceData(selfStruct)
                            };

                            LogList.Add(imgPath, list);
                        }
                        if (!list.IndexItems.Contains(imgIndex))
                        {
                            list.IndexItems.Add(imgIndex);
                        }
                    }
                }
            }
        }

        private string GetStruceData(SelfStruct selfStruct)
        {
            List<string> str = new List<string>();
            Type structType = typeof(SelfStruct);
            FieldInfo[] fields = structType.GetFields(BindingFlags.Public | BindingFlags.Instance);
            for (int i = 0; i < fields.Length; i++)
            {
                var val = fields[i].GetValue(selfStruct);
                if (val == null) continue;
                if (i > 0 && val is uint uin && uin >= 0 && uin < 0xFFF)
                {
                    str.Add($"{fields[i].Name}：{uin.ToString()}");
                }
            }
            return $"[{string.Join(",", str)}]";
        }

        private string GetAllValue(SelfStruct selfStruct)
        {
            List<string> str = new List<string>();
            Type structType = typeof(SelfStruct);
            FieldInfo[] fields = structType.GetFields(BindingFlags.Public | BindingFlags.Instance);
            for (int i = 0; i < fields.Length; i++)
            {
                var val = fields[i].GetValue(selfStruct);
                if (val == null) continue;
                str.Add($"{fields[i].Name}：{val}");
            }
            return $"[{string.Join(",", str)}]";
        }

        private void AddData(string imgPath, uint imgIndex)
        {
            var arr = imgPath.Split("\0");
            var name = string.Join("----", arr);
            if (!this.LogList.TryGetValue(name, out var list))
            {
                list = new()
                {
                };

                LogList.Add(name, list);
            }
            if (!list.IndexItems.Contains(imgIndex))
            {
                list.IndexItems.Add(imgIndex);
            }
        }

        public void Dispose()
        {
            _source?.RemoveHook(WndProc);
            _source?.Dispose();
        }
    }

    public class ImageInfo
    {
        public object Uni { get; set; }
        public string Name { get; set; }
        public object Value { get; set; }
        public object Test { get; set; }
        public object AllValue { get; set; }
        public ConcurrentObservableCollection<uint> IndexItems { get; set; }

        public ImageInfo()
        {
            this.IndexItems = new();
        }
    }
}