using PvfCode.Dot;
using PvfCode.NPK.Utils.Lib;
using PvfCode.NPK.Utils.Models;
using PvfCode.NPK.Utils.Models.Enums;
using System;
using System.CodeDom;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

//using System.Windows.Media;
using Utools;

namespace PvfCode.NPK.Utils
{
    public static class NpkCoder
    {
        public const string NPK_FlAG = "NeoplePack_Bill";
        public const string IMG_FLAG = "Neople Img File";
        public const string IMAGE_FLAG = "Neople Image File";

        public const string IMAGE_DIR = "ImagePacks2";

        public const string SOUND_DIR = "SoundPacks";

        private const string KEY_HEADER = "puchikon@neople dungeon and fighter ";
        private const FileShare ReadCompatibleShare = FileShare.ReadWrite | FileShare.Delete;

        public static Encoding Encoding = Encoding.UTF8;

        private static byte[] key;

        private static byte[] Key
        {
            get
            {
                if (key != null)
                {
                    return key;
                }
                var cs = new byte[256];
                int length = Encoding.GetBytes(KEY_HEADER, 0, KEY_HEADER.Length, cs, 0);
                var ds = Encoding.GetBytes("DNF");
                for (var i = length; i < 255; i++)
                {
                    cs[i] = ds[i % 3];
                }
                cs[255] = 0;
                return key = cs;
            }
        }

        private static FileStream OpenReadCompatible(string filePath, bool useAsync = false)
        {
            // 读取NPK时允许其他进程继续读写或替换文件，减少预览与扫描/同步/补丁进程之间的文件占用冲突。
            return new FileStream(filePath, FileMode.Open, FileAccess.Read, ReadCompatibleShare, bufferSize: 4096, useAsync: useAsync);
        }

        /// <summary>
        ///     读取img路径
        /// </summary>
        /// <param name="stream"></param>
        /// <returns></returns>
        public static string ReadPath(this Stream stream)
        {
            var data = new byte[256];
            var i = 0;
            while (i < 256)
            {
                data[i] = (byte)(stream.ReadByte() ^ Key[i]);
                if (data[i] == 0)
                {
                    break;
                }
                i++;
            }
            stream.Seek(255 - i); //防止因加密导致的文件名读取错误
            return Encoding.GetEncoding("gbk").GetString(data, 0, i);
        }

        public static async Task<string> ReadPathNewAsync(this Stream stream)
        {
            var data = new byte[256];
            var i = 0;
            while (i < 256)
            {
                var b = await stream.ReadByteAsync();
                if (b == -1)
                {
                    break;
                }
                data[i] = (byte)(b ^ Key[i]);
                if (data[i] == 0)
                {
                    break;
                }
                i++;
            }
            stream.Seek(255 - i, SeekOrigin.Current); //防止因加密导致的文件名读取错误
            return Encoding.GetEncoding("gbk").GetString(data, 0, i);
        }

        /// <summary>
        ///     写入img路径
        /// </summary>
        /// <param name="stream"></param>
        /// <param name="str"></param>
        private static void WritePath(this Stream stream, string str)
        {
            var data = new byte[256];
            Encoding.GetBytes(str, 0, str.Length, data, 0);
            for (var i = 0; i < data.Length; i++)
            {
                data[i] = (byte)(data[i] ^ Key[i]);
            }
            stream.Write(data);
        }

        /// <summary>
        ///     读取一个贴图
        /// </summary>
        /// <param name="stream"></param>
        /// <param name="entity"></param>
        /// <returns></returns>
        public static Bitmap ReadImage(Stream stream, ImgFile entity)
        {
            var data = new byte[entity.Width * entity.Height * 4];
            for (var i = 0; i < data.Length; i += 4)
            {
                var bits = entity.Type;
                if (entity.Version == ImgVersion.Ver4 && bits == ColorBits.ARGB_1555)
                {
                    bits = ColorBits.ARGB_8888;
                }
                Colors.ReadColor(stream, bits, data, i);
            }
            return Bitmaps.FromArray(data, entity.Size);
        }

        /// <summary>
        ///     计算NPK的校验码
        /// </summary>
        /// <param name="count"></param>
        /// <param name="source"></param>
        /// <returns></returns>
        private static byte[] CompileHash(byte[] data)
        {
            if (data.Length == 0)
            {
                return new byte[0];
            }
            try
            {
                using (var sha = new HMACSHA256())
                {
                    return sha.ComputeHash(data, 0, data.Length / 17 * 17);
                }
            }
            catch
            {
                throw new FipsException();
            }
        }

        public static List<ImagePack> ReadInfo(Stream stream)
        {
            var flag = stream.ReadString();
            var List = new List<ImagePack>();
            if (flag != NPK_FlAG)
            {
                return List;
            }
            var count = stream.ReadInt();
            for (var i = 0; i < count; i++)
            {
                var pack = new ImagePack
                {
                    Offset = stream.ReadInt(),
                    Length = stream.ReadInt(),
                    Path = stream.ReadPath()
                };
                List.Add(pack);
            }

            return List;
        }

        /// <summary>
        ///     读取IMG或NPK
        /// </summary>
        /// <param name="stream"></param>
        /// <param name="file">当格式非NPK时，需要得到文件名</param>
        /// <returns></returns>
        public static List<ImagePack> ReadNpk(Stream stream, string file)
        {
            var List = new List<ImagePack>();
            var flag = stream.ReadString();
            if (flag == NPK_FlAG)
            {
                //当文件是NPK时
                stream.Seek(0, SeekOrigin.Begin);
                List.AddRange(ReadInfo(stream));
                if (List.Count > 0)
                {
                    stream.Seek(32);
                }
            }
            else
            {
                var album = new ImagePack();
                if (file != null)
                {
                    album.Path = file.GetSuffix();
                }
                List.Add(album);
            }
            for (var i = 0; i < List.Count; i++)
            {
                var length = i < List.Count - 1 ? List[i + 1].Offset : stream.Length;
                ReadImg(stream, List[i], length);
            }
            return List;
        }

        public static List<ImagePack> ReadNpk(Stream stream)
        {
            return ReadNpk(stream, null);
        }

        public static List<ImagePack> ReadNpk(string filePath)
        {
            using (var stream = OpenReadCompatible(filePath))
            {
                return ReadNpk(stream);
            }
        }

        public static async Task<ResultData<Dictionary<string, UtImgFile>, string, Dictionary<int, string>>> ParallelReadNpkList2(string dirName)
        {
            _fileNameIdCounter = 1;
            StringBuilder buiError = new StringBuilder();
            await Task.Delay(1);
            ConcurrentDictionary<string, UtImgFileTemp> dic = new();
            List<string> npkFileList = new List<string>(Directory.EnumerateFiles(dirName, "*.npk", SearchOption.TopDirectoryOnly));

            var scheduler = new LimitedConcurrencyLevelTaskScheduler(10);
            var factory = new TaskFactory(scheduler);
            var tasks = new List<Task>();
            ConcurrentDictionary<int, string> npkFilePathDic = new ConcurrentDictionary<int, string>();
            //foreach (var file in npkFileList)
            //    tasks.Add(factory.StartNew(() => ReadNpkInfo2(file, dic, buiError, npkFilePathDic)));
            //Task.WaitAll(tasks.ToArray());

            foreach (var file in npkFileList)
            {
                ReadNpkInfo2(file, dic, buiError, npkFilePathDic);
            }
            return new ResultData<Dictionary<string, UtImgFile>, string, Dictionary<int, string>>()
            {
                Data = dic.ToDictionary(it => it.Key, it => it.Value as UtImgFile),
                Data2 = buiError.ToString(),
                Data3 = npkFilePathDic.ToDictionary(it => it.Key, it => it.Value)
            };
        }

        private static int _fileNameIdCounter = 1;

        private static void ReadNpkInfo2(string filePath, ConcurrentDictionary<string, UtImgFileTemp> dic, StringBuilder buiError, ConcurrentDictionary<int, string> npkFilePathDic)
        {
            if (!System.IO.File.Exists(filePath)) return;
            string fileName = Path.GetFileName(filePath);
            int fileNameId = Interlocked.Increment(ref _fileNameIdCounter);
            npkFilePathDic.TryAdd(fileNameId, fileName);
            try
            {
                using (var stream = OpenReadCompatible(filePath, useAsync: true))
                {
                    if (stream.ReadString(Encoding.Default) == NPK_FlAG)
                    {
                        stream.Seek(0, SeekOrigin.Begin);
                        if (stream.ReadString(Encoding.Default) == NPK_FlAG)
                        {
                            var count = stream.ReadInt();
                            if (count > 0)
                            {
                                var images = new (int Offset, string Path)[count];

                                for (int i = 0; i < count; i++)
                                {
                                    var offset = stream.ReadInt();
                                    stream.Seek(4); //跳过索引偏移和数据长度
                                    var imgPath = stream.ReadPath();
                                    images[i] = (offset, imgPath);
                                }

                                stream.Seek(32);
                                var buffer = new byte[16];
                                foreach (var (offset, imgPath) in images)
                                {
                                    stream.Seek(offset, SeekOrigin.Begin);
                                    //stream.Seek(12);
                                    //dic[imgPath].Count = stream.ReadInt();

                                    var albumFlag = stream.ReadString();
                                    if (albumFlag == IMG_FLAG || albumFlag == IMAGE_FLAG)
                                    {
                                        if (!dic.ContainsKey(imgPath))
                                        {
                                            dic.TryAdd(imgPath, new UtImgFileTemp(offset, fileNameId));
                                        }
                                        stream.Seek(12);
                                        dic[imgPath].Count = stream.ReadInt();
                                    }

                                    //if (stream.ReadString() == IMG_FLAG)
                                    //{
                                    //    stream.Seek(12);
                                    //    dic[imgPath].Count = stream.ReadInt();
                                    //    //img.Count = stream.ReadInt();
                                    //}

                                    //if (stream.Read(buffer, 0, 4) != 4) continue;
                                    //if (Encoding.Default.GetString(buffer, 0, 4) != IMG_FLAG) continue;
                                    //if (stream.Read(buffer, 0, 4) != 4) continue;
                                    //var countBytes = buffer.Take(4).ToArray();
                                    //if (BitConverter.IsLittleEndian) Array.Reverse(countBytes);
                                    //var cNum = BitConverter.ToInt32(countBytes, 0);
                                    //if (dic.TryGetValue(imgPath, out var img))
                                    //{
                                    //    img.Count = cNum;
                                    //}
                                }
                            }
                        }
                    }
                }
            }
            catch (IOException ex) when (ex.InnerException is null || ex.InnerException is ArgumentException)
            {
                if (ex.Message.Contains("because it is being used by another process"))
                {
                    lock (buiError)
                    {
                        buiError.AppendLine("文件被其他进程占用无法读取：" + filePath);
                    }
                }
            }
            catch (Exception ex)
            {
                lock (buiError)
                {
                    buiError.AppendLine($"读取文件 {filePath} 时出现错误：{ex.Message}");
                }
            }
        }

        public class UtImgFileTempWrapper
        {
            public UtImgFileTemp Value { get; }

            public UtImgFileTempWrapper(UtImgFileTemp value)
            {
                Value = value;
            }
        }

        public static ConcurrentDictionary<string, ConcurrentDictionary<int, System.Windows.Media.ImageSource>> ReadNpkTreeIcon(ConcurrentDictionary<string, ConcurrentDictionary<string, ConcurrentHashSet<int>>> tsource)
        {
            ConcurrentDictionary<string, ConcurrentDictionary<int, System.Windows.Media.ImageSource>> DIC = new();

            var scheduler = new LimitedConcurrencyLevelTaskScheduler(10);
            var factory = new TaskFactory(scheduler);
            var tasks = new List<Task>();
            foreach (var item in tsource)
                tasks.Add(factory.StartNew(() => ReadNpkInfoFrom(item.Key, item.Value, DIC)));
            Task.WaitAll(tasks.ToArray());
            //foreach (var item in tsource)
            //{
            //    ReadNpkInfoFrom(item.Key, item.Value, DIC);
            //}
            return DIC;
        }

        private static void ReadNpkInfoFrom(string filePath, ConcurrentDictionary<string, ConcurrentHashSet<int>> li, ConcurrentDictionary<string, ConcurrentDictionary<int, System.Windows.Media.ImageSource>> DIC)
        {
            try
            {
                using (Stream stream = OpenReadCompatible(filePath))
                {
                    var flag = stream.ReadString();
                    if (flag == NPK_FlAG)
                    {
                        //当文件是NPK时
                        stream.Seek(0, SeekOrigin.Begin);

                        if (ReadInfoFrom(stream, li, DIC))
                        {
                            stream.Seek(32);
                        }
                    }
                }
            }
            catch (Exception)
            {
            }
        }

        public static bool ReadInfoFrom(Stream stream, ConcurrentDictionary<string, ConcurrentHashSet<int>> list, ConcurrentDictionary<string, ConcurrentDictionary<int, System.Windows.Media.ImageSource>> DIC)
        {
            var flag = stream.ReadString();

            if (flag != NPK_FlAG)
            {
                return false;
            }
            var count = stream.ReadInt();

            ConcurrentHashSet<string> log = new ConcurrentHashSet<string>();
            for (var i = 0; i < count; i++)
            {
                var pack = new ImagePack
                {
                    Offset = stream.ReadInt(),
                    Length = stream.ReadInt(),
                    Path = stream.ReadPath()
                };
                if (list.ContainsKey(pack.Path) && !log.Contains(pack.Path))
                {
                    var pos = stream.Position;
                    log.Add(pack.Path);
                    //读取NPK
                    stream.Seek(pack.Offset, SeekOrigin.Begin);
                    var albumFlag = stream.ReadString();
                    if (albumFlag == IMG_FLAG)
                    {
                        pack.IndexLength = stream.ReadLong();
                        pack.Version = (ImgVersion)stream.ReadInt();
                        pack.Count = stream.ReadInt();
                        ConcurrentDictionary<int, System.Windows.Media.ImageSource> o = new();
                        pack.IniHandle2(stream, list[pack.Path], o);
                        if (o.Count > 0)
                        {
                            DIC.TryAdd(pack.Path, o);
                        }
                    }
                    else
                    {
                        if (albumFlag == IMAGE_FLAG)
                        {
                            ConcurrentDictionary<int, System.Windows.Media.ImageSource> o = new();
                            pack.Version = ImgVersion.Ver1;
                            pack.IniHandle2(stream, list[pack.Path], o);
                            if (o.Count > 0)
                            {
                                DIC.TryAdd(pack.Path, o);
                            }
                        }
                    }
                    stream.Position = pos;
                }
            }

            return true;
        }

        public static void ReadImg(Stream stream, ImagePack pack, long length)
        {
            stream.Seek(pack.Offset, SeekOrigin.Begin);
            var albumFlag = stream.ReadString();
            if (albumFlag == IMG_FLAG)
            {
                pack.IndexLength = stream.ReadLong();
                pack.Version = (ImgVersion)stream.ReadInt();
                pack.Count = stream.ReadInt();
                pack.InitHandle(stream);
            }
            else
            {
                if (albumFlag == IMAGE_FLAG)
                {
                    pack.Version = ImgVersion.Ver1;
                }
                else
                {
                    if (length < 0)
                    {
                        length = stream.Length;
                    }
                    pack.Version = ImgVersion.Other;
                    stream.Seek(pack.Offset, SeekOrigin.Begin);
                    if (pack.Name.ToLower().EndsWith(".ogg"))
                    {
                        pack.Version = ImgVersion.Other;
                        pack.IndexLength = length - stream.Position;
                    }
                }
                pack.InitHandle(stream);
            }
        }

        #region 读取一个IMG

        public static void ReadImg(Stream stream, ImagePack album)
        {
            ReadImg(stream, album, -1);
        }

        public static ImagePack ReadImg(Stream stream, string path)
        {
            return ReadImg(stream, path, -1);
        }

        public static ImagePack ReadImg(Stream stream, string path, long length)
        {
            var album = new ImagePack()
            {
                Path = path
            };
            ReadImg(stream, album, length);
            return album;
        }

        public static void ReadImg(byte[] data, ImagePack album)
        {
            ReadImg(data, album, -1);
        }

        public static ImagePack ReadImg(byte[] data, string path)
        {
            return ReadImg(data, path, -1);
        }

        public static void ReadImg(byte[] data, ImagePack album, long length)
        {
            using (var ms = new MemoryStream(data))
            {
                ReadImg(ms, album, length);
            }
        }

        public static ImagePack ReadImg(byte[] data, string path, long length)
        {
            using (var ms = new MemoryStream(data))
            {
                return ReadImg(ms, path, length);
            }
        }

        #endregion 读取一个IMG

        /// <summary>
        ///     保存为NPK
        /// </summary>
        /// <param name="fileName"></param>
        public static void WriteNpk(Stream stream, List<ImagePack> List)
        {
            var position = 52 + List.Count * 264;
            var length = 0;
            for (var i = 0; i < List.Count; i++)
            {
                List[i].Adjust();
                if (i > 0)
                {
                    if (List[i].Target != null)
                    {
                        continue;
                    }
                    position += length;
                }
                List[i].Offset = position;
                length = List[i].Length;
            }
            List.ForEach(e =>
            {
                if (e.Target != null)
                {
                    e.Offset = e.Target.Offset;
                    e.Length = e.Target.Length;
                }
            });
            var ms = new MemoryStream();
            ms.WriteString(NPK_FlAG);
            ms.WriteInt(List.Count);
            foreach (var album in List)
            {
                ms.WriteInt(album.Offset);
                ms.WriteInt(album.Length);
                ms.WritePath(album.Path);
            }
            ms.Close();
            var data = ms.ToArray();
            stream.Write(data);
            stream.Write(CompileHash(data));
            foreach (var album in List)
            {
                if (album.Target == null)
                {
                    stream.Write(album.Data);
                }
            }
        }

        public static List<ImagePack> Find(IEnumerable<ImagePack> Items, params string[] args)
        {
            return Find(Items, false, args);
        }

        public static List<ImagePack> Find(IEnumerable<ImagePack> Items, bool allCheck, params string[] args)
        {
            var list = new List<ImagePack>(Items.Where(item =>
            {
                if (!allCheck && args.Length == 0)
                {
                    return true;
                }
                if (allCheck && !args[0].Equals(item.Name))
                {
                    return false;
                }
                return args.All(arg => item.Path.Contains(arg));
            }));
            return list;
        }

        /// <summary>
        ///     根据文件路径得到NPK名
        /// </summary>
        /// <param name="album"></param>
        /// <returns></returns>
        public static string GetFilePath(this ImagePack file)
        {
            var path = file.Path;
            var index = path.LastIndexOf("/");
            if (index > -1)
            {
                path = path.Substring(0, index);
            }
            path = path.Replace("/", "_");
            path += ".NPK";
            return path;
        }

        #region 加载保存

        public static List<ImagePack> Load(string file)
        {
            return Load(false, file);
        }

        public static List<ImagePack> Load(bool onlyPath, string file)
        {
            var list = new List<ImagePack>();
            if (Directory.Exists(file))
            {
                return Load(onlyPath, Directory.GetFiles(file));
            }
            if (!File.Exists(file))
            {
                return list;
            }
            using (var stream = OpenReadCompatible(file))
            {
                if (onlyPath)
                {
                    return ReadInfo(stream);
                }
                var enums = ReadNpk(stream, file);
                return enums;
            }
        }

        public static List<ImagePack> Load(bool onlyPath, params string[] files)
        {
            var List = new List<ImagePack>();
            foreach (var file in files)
            {
                List.AddRange(Load(onlyPath, file));
            }
            return List;
        }

        public static List<ImagePack> Load(params string[] files)
        {
            return Load(false, files);
        }

        public static ImagePack LoadWithPath(string file, string name)
        {
            using (var stream = OpenReadCompatible(file))
            {
                return LoadWithPath(stream, name);
            }
        }

        public static ImagePack LoadWithPath(Stream stream, string name)
        {
            var list = LoadWithPathArray(stream, name);
            if (list.Count > 0)
            {
                return list[0];
            }
            return null;
        }

        /// <summary>
        ///     根据已有的文件名获得img集合
        /// </summary>
        /// <param name="file"></param>
        /// <param name="names"></param>
        /// <returns></returns>
        public static List<ImagePack> LoadWithPathArray(string file, params string[] args)
        {
            using (var fs = OpenReadCompatible(file))
            {
                return LoadWithPathArray(fs, args);
            }
        }

        public static List<ImagePack> LoadWithPathArray(Stream stream, params string[] paths)
        {
            return LoadAll(stream, e => paths.Contains(e.Path));
        }

        public static List<ImagePack> LoadAll(string file, Predicate<ImagePack> predicate)
        {
            using (var fs = OpenReadCompatible(file))
            {
                return LoadAll(fs, predicate);
            }
        }

        public static List<ImagePack> LoadAll(Stream stream, Predicate<ImagePack> predicate)
        {
            var list = ReadInfo(stream);
            list = list.FindAll(predicate);
            foreach (var al in list)
            {
                stream.Seek(al.Offset, SeekOrigin.Begin);
                ReadImg(stream, al, stream.Length);
            }
            return list;
        }

        public static void Save(string file, List<ImagePack> list)
        {
            using (var fs = File.Open(file, FileMode.Create))
            {
                WriteNpk(fs, list);
            }
        }

        public static void SaveToDirectory(string dir, IEnumerable<ImagePack> array)
        {
            foreach (var img in array)
            {
                img.Save($"{dir}/{img.Name}");
            }
        }

        #endregion 加载保存

        #region 比较

        public static void Compare(string gamePath, Action<ImagePack, ImagePack> restore, params ImagePack[] array)
        {
            Compare(gamePath, IMAGE_DIR, restore, array);
        }

        /// <summary>
        ///     与游戏原文件进行对比
        /// </summary>
        /// <param name="gamePath"></param>
        /// <param name="restore"></param>
        /// <param name="array"></param>
        public static void Compare(string gamePath, string dir, Action<ImagePack, ImagePack> restore, params ImagePack[] array)
        {
            var dic = new Dictionary<string, List<string>>(); //将img按NPK分类
            foreach (var item in array)
            {
                var path = GetFilePath(item);
                path = $"{gamePath}/{dir}/{path}"; //得到游戏原文件路径
                if (!dic.ContainsKey(path))
                {
                    dic.Add(path, new List<string>());
                }
                dic[path].Add(item.Path);
            }
            var list = new List<ImagePack>();
            foreach (var item in dic.Keys)
            {
                list.AddRange(LoadWithPathArray(item, dic[item].ToArray())); //读取游戏原文件
            }
            foreach (var a2 in array)
            { //模型文件
                foreach (var a1 in list)
                { //游戏原文件
                    if (a2.Path.Equals(a1.Path))
                    {
                        restore.Invoke(a1, a2);
                    }
                }
            }
        }

        #endregion 比较
    }
}
