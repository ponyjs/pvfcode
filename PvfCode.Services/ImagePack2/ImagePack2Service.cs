using Collections.Pooled;
using DevExpress.Mvvm;
using DevExpress.Mvvm.Native;
using Newtonsoft.Json;
using PvfCode.Dot;
using PvfCode.Models.Pvf;
using PvfCode.Models.Pvf.Enums;
using PvfCode.NPK.Utils;
using PvfCode.NPK.Utils.Lib;
using PvfCode.NPK.Utils.Models;
using PvfCode.Services.ImagePack2;
using PvfCode.Services.PreviewPvfFileFolder.Stackable;
using System.CodeDom;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Drawing;
using System.Net.WebSockets;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Media;

using Utools;
using WinCopies.Util;

namespace PvfCode
{
    [JsonObject(MemberSerialization.OptOut)]
    public class ImagePack2Service : ViewModelBase
    {
        /// <summary>
        /// 工作中 禁止调用使用
        /// </summary>
        [JsonIgnore]
        public bool IsWork { get; set; }

        private static ImagePack2Service _Instance;

        [JsonIgnore]
        public static ImagePack2Service Instance
        {
            get
            {
                if (_Instance == null)
                {
                    _Instance = new ImagePack2Service();
                }
                return _Instance;
            }
        }

        public IDictionary<string, UtImgFile> NpkImgDIC { get; private set; }

        /// <summary>
        /// 储存 NpkImgDIC 的文件名避免每个对象对储存
        /// </summary>
        public Dictionary<int, string> NpkFilePathDic { get; set; }

        /// <summary>
        /// 附魔卡片的等级 图标
        /// </summary>
        [JsonIgnore]
        public Dictionary<RarityType, Dictionary<int, EnchantCardInfoLevelIconInfo>> EnchantCardInfoLevelIcons { get; set; }

        [JsonIgnore]
        public Dictionary<MonsterCategoryType, ImageSource> MonsterTypeIcons { get; set; }

        [JsonIgnore]
        public Dictionary<string, Dictionary<int, ImageSource>> TreeFileIconList { get; private set; }

        /// <summary>
        /// 任务类型图标列表
        /// </summary>
        [JsonIgnore]
        public List<ImageSource> QuestTypeIconList { get; set; }

        [JsonIgnore]
        public PooledDictionary<string, ImageSource> EmoIconList { get; set; }

        [JsonIgnore]
        public int Count
        {
            get
            {
                return NpkImgDIC == null ? 0 : NpkImgDIC.Count;
            }
        }

        /// <summary>
        /// 是否已经加载图标库
        /// </summary>
        /// <returns></returns>
        public bool IsLoadedTreeIcon()
        {
            return this.TreeFileIconList != null && TreeFileIconList.Count > 0;
        }

        /// <summary>
        /// 设置 img数据源
        /// </summary>
        /// <param name="idic"></param>
        public void SetSource(IDictionary<string, UtImgFile> idic)
        {
            NpkImgDIC = new Dictionary<string, UtImgFile>(idic);
        }

        public ResultData<ImageSource> GetImage(string imgPath, int index)
        {
            if (imgPath == null) return new ResultData<ImageSource>();

            if (index < 0)
            {
                return new ResultData<ImageSource>()
                {
                    Msg = AppSetting.Instance.GetIlogger().GetStr("mess_ImageIndexError")
                };
            }
            if (this.Count == 0)
            {
                return new ResultData<ImageSource>()
                {
                    Msg = AppSetting.Instance.GetIlogger().GetStrNoReplace("EditorToolTipStyle_ItemCodeHover_NoImagePack2ModelDir")
                };
            }
            imgPath = "sprite/" + imgPath.ToLower();
            if (NpkImgDIC.TryGetValue(imgPath, out var val))
            {
                if (index < val.Count)
                {
                    try
                    {
                        var packList = PvfCode.NPK.Utils.NpkCoder.ReadNpk(GetNpkFilePath(val));
                        if (packList != null && packList.Any())
                        {
                            var img = packList.FirstOrDefault(it => it.Path == imgPath);
                            if (img != null && img.ImgList != null && index < img.ImgList.Count)
                            {
                                return new ResultData<ImageSource>()
                                {
                                    Data = img.ImgList[index].ImageSource
                                };
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        if (!ex.Message.Contains("NPK已被加密 已忽略..."))
                        {
                        }
                    }
                }
            }
            return new ResultData<ImageSource>()
            {
            };
        }

        public ResultData<Bitmap> GetImage2(string imgPath, int index)
        {
            if (this.Count == 0)
            {
                return new ResultData<Bitmap>()
                {
                    Msg = AppSetting.Instance.GetIlogger().GetStrNoReplace("EditorToolTipStyle_ItemCodeHover_NoImagePack2ModelDir")
                };
            }
            imgPath = "sprite/" + imgPath.ToLower();
            if (NpkImgDIC.TryGetValue(imgPath, out var val))
            {
                if (index < val.Count)
                {
                    try
                    {
                        var packList = PvfCode.NPK.Utils.NpkCoder.ReadNpk(GetNpkFilePath(val));
                        if (packList != null && packList.Any())
                        {
                            var img = packList.FirstOrDefault(it => it.Path == imgPath);
                            if (img != null && img.ImgList != null && index < img.ImgList.Count)
                            {
                                return new ResultData<Bitmap>()
                                {
                                    Data = img.ImgList[index].Picture
                                };
                            }
                        }
                    }
                    catch (Exception)
                    {
                    }
                }
            }
            return new ResultData<Bitmap>()
            {
            };
        }

        //提供IMG 转到文件
        public ResultData ImgGoToNpkFile(string imgPath)
        {
            ResultData re = new ResultData();
            if (this.IsWork)
            {
                re.Msg = AppSetting.Instance.GetIlogger().GetStrNoReplace("mess_ImagePack2_LoadWork");
                return re;
            }
            if (this.Count == 0)
            {
                re.Msg = AppSetting.Instance.GetIlogger().GetStr("EditorToolTipStyle_ItemCodeHover_NoImagePack2ModelDir");
                return re;
            }
            imgPath = CombineImgPath(imgPath).ToLower();
            //if (NpkImgDIC.Keys.Contains("monstercard_image.img"))
            //{
            //    var r = 1;
            //}
            if (this.NpkImgDIC.TryGetValue(imgPath, out UtImgFile val))
            {
                string npkFilePath = this.GetNpkFilePath(val);
                if (!File.Exists(npkFilePath))
                {
                    re.Msg = string.Format(AppSetting.Instance.GetIlogger().GetStr("mess_NpkNotExists"), npkFilePath);
                }
                else
                {
                    Utools.FileHelper.OpenFolderAndSelectFile(npkFilePath);
                }
            }
            else
            {
                re.Msg = string.Format(AppSetting.Instance.GetIlogger().GetStr("mess_ImgNotExists"), imgPath);
            }
            return re;
        }

        private string GetNpkFilePath(string fileName)
        {
            return System.IO.Path.Combine(AppSetting.Instance.ImagePacks2Options.ImagePacks2Path, fileName);
        }

        public string GetNpkFilePath(int id)
        {
            if (NpkFilePathDic == null)
            {
                return null;
            }
            return GetNpkFilePath(NpkFilePathDic[id]);
        }

        public string GetNpkFilePath(UtImgFile utImgFile)
        {
            if (NpkFilePathDic == null)
            {
                return null;
            }
            return GetNpkFilePath(NpkFilePathDic[utImgFile.FileNameId]);
        }

        public string CombineImgPath(string imgPath)
        {
            return "sprite/" + imgPath;
        }

        //查找img
        public ResultData<UtImgFile> First(string imgPath)
        {
            ResultData<UtImgFile> re = new ResultData<UtImgFile>();
            if (this.IsWork)
            {
                re.Msg = AppSetting.Instance.GetIlogger().GetStrNoReplace("mess_ImagePack2_LoadWork");
                return re;
            }
            if (this.Count == 0)
            {
                //EditorToolTipStyle_ItemCodeHover_NoImagePack2ModelDir
                re.Msg = AppSetting.Instance.GetIlogger().GetStrNoReplace("mess_ImagePacks2NotCreated");
                return re;
            }

            imgPath = this.CombineImgPath(imgPath);

            if (this.NpkImgDIC.TryGetValue(imgPath, out var val))
            {
                return new ResultData<UtImgFile>()
                {
                    Data = val
                };
            }
            re.Msg = string.Format(AppSetting.Instance.GetIlogger().GetStr("mess_ImgNotExists"), imgPath);
            return re;
        }

        public ResultData<UtImgFile> First(string imgPath, int index)
        {
            ResultData<UtImgFile> re = new();
            if (this.IsWork)
            {
                re.Msg = AppSetting.Instance.GetIlogger().GetStrNoReplace("mess_ImagePack2_LoadWork");
                return re;
            }
            if (this.Count == 0)
            {
                re.Msg = AppSetting.Instance.GetIlogger().GetStrNoReplace("mess_ImagePacks2NotCreated");
                return re;
            }

            imgPath = this.CombineImgPath(imgPath);

            if (this.NpkImgDIC.TryGetValue(imgPath, out var val))
            {
                if (index < val.Count)
                {
                    return new ResultData<UtImgFile>()
                    {
                        Data = val
                    };
                }
                else
                {
                    re.Msg = string.Format(AppSetting.Instance.GetIlogger().GetStr("mess_ImgIndexNotExists"), imgPath, index);
                }
            }
            else
            {
                re.Msg = string.Format(AppSetting.Instance.GetIlogger().GetStr("mess_ImgNotExists"), imgPath);
            }
            return re;
        }

        public async Task<ResultData> LoadImagePack2Async(string dir)
        {
            //检查硬盘是不是SSD
            var ext = DiskDetectionUtils.DetectDrive(AppSetting.Instance.ImagePacks2Options.ImagePacks2Path);

            if (ext.HardwareType != HardwareType.Ssd)
            {
                AppSetting.Instance.GetIlogger().Warning(AppSetting.Instance.GetIlogger().GetStrNoReplace("Mess_NotSSD"));
                // do sht.
            }
            ResultData re = new ResultData();

            this.NpkImgDIC = new Dictionary<string, UtImgFile>();
            this.RaisePropertyChanged(nameof(Count));
            Stopwatch sw = new Stopwatch();
            sw.Start();
            var status = await PvfCode.NPK.Utils.NpkCoder.ParallelReadNpkList2(dir);
            sw.Stop();
            TimeSpan ts2 = sw.Elapsed;
            //AppSetting.Instance.GetIlogger().Success($"总共花费{ts2.TotalMilliseconds}ms.");

            if (status.IsError)
            {
                return new ResultData()
                {
                    Msg = status.Msg
                };
            }
            if (status.Data2 != null && status.Data2.Length > 0)
            {
                AppSetting.Instance.GetIlogger()?.Error(status.Data2);
            }
            this.NpkImgDIC = status.Data;
            this.NpkFilePathDic = status.Data3;
            this.RaisePropertyChanged(nameof(Count));
            AppSetting.Instance.GetIlogger()?.Success(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_ImagePacks2ModelDirLoadSuccess"), Count));

            return re;
        }

        #region TreeIcon

        public void LoadTreeIcons(PvfGroup pvf)
        {
            if (!AppSetting.Instance.TreeSetting.TreeShowNpkIcon)
            {
                return;
            }
            if (this.Count == 0)
            {
                return;
            }
            if (pvf == null || !pvf.PvfIsOpen) return;
            AppSetting.Instance.GetIlogger()?.Warning(AppSetting.Instance.GetIlogger().GetStrNoReplace("Mess_LoadingTheNPKIconLibrary"));
            LoadTreeIconNew(pvf);

            AppSetting.Instance.GetIlogger()?.Success(AppSetting.Instance.GetIlogger().GetStrNoReplace("Mess_NPKIconLibraryIsLoaded"));
            SaveToDisk();
        }

        /// <summary>
        /// 加载任务图标
        /// </summary>
        private void LoadQuestTypeIcons()
        {
            var questTypeIconList = new List<ImageSource>();
            string questImagePackPath = "sprite/interface/quest/quest_tag.img";
            if (this.NpkImgDIC.TryGetValue(questImagePackPath, out var utImg))
            {
                var npkFilePath = this.GetNpkFilePath(utImg);
                if (File.Exists(npkFilePath))
                {
                    List<ImagePack> imagePackList = null;
                    try
                    {
                        imagePackList = NPK.Utils.NpkCoder.ReadNpk(npkFilePath);
                        if (imagePackList != null && imagePackList.Count > 0)
                        {
                            var questImagePack = imagePackList.FirstOrDefault(it => it.Path == questImagePackPath);
                            if (questImagePack != null && questImagePack.ImgList != null)
                            {
                                foreach (var item in questImagePack.ImgList)
                                {
                                    var source = item.GetImageSouce();
                                    source.Freeze();
                                    questTypeIconList.Add(source);
                                }
                            }
                        }
                        try
                        {
                            this.IsWork = true;
                            QuestTypeIconList = questTypeIconList;
                        }
                        catch (Exception)
                        {
                        }
                        finally { this.IsWork = false; }
                    }
                    catch (Exception ex)
                    {
                        if (ex.Message.Contains("because it is being used by another process"))
                        {
                            AppSetting.Instance.GetIlogger()?.Error(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_FileInUse"), npkFilePath));
                        }
                        else
                        {
                            AppSetting.Instance.GetIlogger()?.ErrorUploadDialog(ex, "LoadQuestTypeIcons");
                        }
                    }
                }
            }
        }

        private void LoadTreeIconNew(PvfGroup pvf)
        {
            //return;
            //先拿到所有图标数据
            ConcurrentDictionary<string, ConcurrentDictionary<string, ConcurrentHashSet<int>>> targetDic = new ConcurrentDictionary<string, ConcurrentDictionary<string, ConcurrentHashSet<int>>>();

            Parallel.ForEach(pvf.FileList.Values.ToArray(), file =>
            {
                if (file != null && file.GetIcon(pvf, out var iconInfo))
                {
                    string iconFullPath = this.CombineImgPath(iconInfo.Value.Key.ToLower());
                    if (this.NpkImgDIC.TryGetValue(iconFullPath, out var npkinfo))
                    {
                        var npkFullPath = GetNpkFilePath(npkinfo);
                        var dic2 = targetDic.GetOrAdd(npkFullPath, new ConcurrentDictionary<string, ConcurrentHashSet<int>>());
                        var has = dic2.GetOrAdd(iconFullPath, new ConcurrentHashSet<int>());
                        has.Add(iconInfo.Value.Value);
                    }
                }
            });

            //return;
            var dic = new ConcurrentDictionary<string, ConcurrentDictionary<int, ImageSource>>();
            if (targetDic.Count > 0)
            {
                var result = NpkCoder.ReadNpkTreeIcon(targetDic).ToDictionary(it => it.Key, it => it.Value.ToDictionary(ot => ot.Key, ot => ot.Value));
                TreeFileIconList = result;
                //var datas = ReadNpkTreeIcon(targetDic);
                //TreeFileIconList = datas;
            }
            LoadQuestTypeIcons();//加载任务类型图标
            LoadEmoIconList(pvf);//加载表情类图标
            LoadEnchantCardInfoLevelIcons();//加载附魔卡片等级数字图标
            LoadMonsterTypeIcons();

            //然后再提供图标数据按需加载NPK
        }

        /// <summary>
        /// 加载表情图标
        /// </summary>
        private void LoadEmoIconList(PvfGroup pvf)
        {
            var emoIconList = new PooledDictionary<string, ImageSource>();
            using (var npkFileDic = new PooledDictionary<string, List<ImagePack>>())
            {
                foreach (var filePath in pvf.GetFiles("chatemoticon"))
                {
                    if (pvf.FileList.TryGetValue(filePath, out var file))
                    {
                        if (file == null) continue;
                        if (file.GetEmoAniPath(pvf, out var aniPath))
                        {
                            if (pvf.FileList.TryGetValue(aniPath, out var aniFile))
                            {
                                if (Services.BinaryAniCompiler.DecompileAniToModel(aniFile, out var aniModel))
                                {
                                    if (aniModel.Count > 0)
                                    {
                                        var frame = aniModel.Items.FirstOrDefault();
                                        if (frame.Image == null) continue;
                                        string iconFullPath = frame.Image.ImgFullPath;
                                        if (string.IsNullOrEmpty(iconFullPath)) continue;
                                        if (!this.NpkImgDIC.TryGetValue(iconFullPath, out var utImg)) continue;
                                        string npkFilePath = this.GetNpkFilePath(utImg);
                                        if (!npkFileDic.TryGetValue(npkFilePath, out var imagePackList))
                                        {
                                            if (System.IO.File.Exists(npkFilePath))
                                            {
                                                try
                                                {
                                                    //读取时可能有错误 写完记得处理
                                                    imagePackList = NPK.Utils.NpkCoder.ReadNpk(npkFilePath);
                                                }
                                                catch (Exception ex)
                                                {
                                                    if (ex.Message.Contains("because it is being used by another process"))
                                                    {
                                                        AppSetting.Instance.GetIlogger()?.Error(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_FileInUse"), npkFilePath));
                                                    }
                                                    else
                                                    {
                                                        AppSetting.Instance.GetIlogger()?.ErrorUploadDialog(ex, "LoadEmoIconList");
                                                    }
                                                    imagePackList = new List<ImagePack>();
                                                }

                                                npkFileDic.Add(npkFilePath, imagePackList);
                                            }
                                            else
                                            {
                                                imagePackList = new List<ImagePack>();
                                                npkFileDic.Add(npkFilePath, imagePackList);
                                            }
                                        }
                                        if (imagePackList.Count == 0) continue;
                                        var imgList = imagePackList.FirstOrDefault(it => it.Path == iconFullPath)?.ImgList;

                                        if (imgList != null && frame.Image.Index < imgList.Count)
                                        {
                                            var source = imgList[frame.Image.Index].GetImageSouce();
                                            source.Freeze();
                                            emoIconList.Add(filePath, source);
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            try
            {
                this.IsWork = true;
                this.EmoIconList = emoIconList;
            }
            catch (Exception)
            {
            }
            finally { this.IsWork = false; }
        }

        //加载附魔卡片等级图标
        private void LoadEnchantCardInfoLevelIcons()
        {
            const string imgPath = "sprite/interface/monstercard/cut_source.img";
            try
            {
                if (NpkImgDIC != null && this.NpkImgDIC.TryGetValue(imgPath, out var npkData))
                {
                    string npkPath = this.GetNpkFilePath(npkData);
                    if (File.Exists(npkPath))
                    {
                        var packList = NpkCoder.ReadNpk(npkPath);
                        if (packList == null || packList.Count == 0) return;
                        var levelPack = packList.Where(it => it.Path == imgPath).FirstOrDefault();
                        if (levelPack == null || levelPack.Count < 50) return;//至少50张
                        var pos = 0;

                        var imgList = levelPack.ImgList.ToList();
                        EnchantCardInfoLevelIcons = new Dictionary<RarityType, Dictionary<int, EnchantCardInfoLevelIconInfo>>();
                        EnchantCardInfoLevelIcons.Add(RarityType.史诗, AddEnchantCardInfoLevelIcons(imgList.GetRange(0, 10)));
                        EnchantCardInfoLevelIcons.Add(RarityType.神器, AddEnchantCardInfoLevelIcons(imgList.GetRange(10, 10)));
                        EnchantCardInfoLevelIcons.Add(RarityType.稀有, AddEnchantCardInfoLevelIcons(imgList.GetRange(20, 10)));
                        EnchantCardInfoLevelIcons.Add(RarityType.高级, AddEnchantCardInfoLevelIcons(imgList.GetRange(30, 10)));
                        EnchantCardInfoLevelIcons.Add(RarityType.普通, AddEnchantCardInfoLevelIcons(imgList.GetRange(40, 10)));
                    }
                }
            }
            catch (Exception)
            {
            }
        }

        /// <summary>
        /// 加载怪物类别图标
        /// </summary>
        private void LoadMonsterTypeIcons()
        {
            const string imgPath = "sprite/common/etc/category.img";
            try
            {
                if (NpkImgDIC != null && this.NpkImgDIC.TryGetValue(imgPath, out var npkData))
                {
                    string npkPath = this.GetNpkFilePath(npkData);
                    if (File.Exists(npkPath))
                    {
                        var packList = NpkCoder.ReadNpk(npkPath);
                        if (packList == null || packList.Count == 0) return;
                        var levelPack = packList.Where(it => it.Path == imgPath).FirstOrDefault();
                        if (levelPack == null || levelPack.Count < 1) return;
                        MonsterTypeIcons = new Dictionary<MonsterCategoryType, ImageSource>();
                        foreach (var item in levelPack.ImgList)
                        {
                            var type = (MonsterCategoryType)item.Index;
                            if (!MonsterTypeIcons.ContainsKey(type))
                            {
                                var img = item.GetImageSouce(); img?.Freeze();
                                MonsterTypeIcons.Add(type, img);
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
            }
        }

        /// <summary>
        /// EnchantCardInfoLevelIcon
        /// </summary>
        public KeyValuePair<EnchantCardInfoLevelIconInfo?, EnchantCardInfoLevelIconInfo?>? GetEnchantCardInfoLevelIcon(int level, RarityType rarityType)
        {
            if (level < 0) return null;
            if (level > 99)
            {
                level = 99;
            }
            if (EnchantCardInfoLevelIcons == null || !EnchantCardInfoLevelIcons.TryGetValue(rarityType, out var source)) return null;

            if (level > 9)
            {
                string str = level.ToString();

                int left = str[0].ToString().ToInt();
                int right = str[1].ToString().ToInt();
                return new(source[left], source[right]);
            }
            else
            {
                return new(source[level], null);
            }
        }

        private Dictionary<int, EnchantCardInfoLevelIconInfo> AddEnchantCardInfoLevelIcons(List<ImgFile> imgs)
        {
            Dictionary<int, EnchantCardInfoLevelIconInfo> keyValuePairs = new();
            for (int i = 0; i < imgs.Count; i++)
            {
                var imgSource = imgs[i].GetImageSouce();

                imgSource.Freeze();
                keyValuePairs.Add(i, new EnchantCardInfoLevelIconInfo(imgSource, imgs[i].Width, imgs[i].Height));
            }
            return keyValuePairs;
        }

        public bool GetIcon(PvfGroup pvf, PvfFile file, out ImageSource? imageSource)
        {
            imageSource = null;
            if (this.IsWork)
            {
                return false;
            }
            if (file == null) return false;
            if (TreeGetIcon(pvf, file, out imageSource)) return true;
            //没有在缓存中找到则从硬盘获取
            if (file.GetIcon(pvf, out var iconInfo))
            {
                var status = this.GetImage(iconInfo.Value.Key, iconInfo.Value.Value);
                if (status.IsError)
                {
                    return false;
                }
                imageSource = status.Data;
                return true;
            }
            return false;
        }

        public bool TreeGetIcon(PvfGroup pvf, PvfFile file, out ImageSource? imageSource)
        {
            if (this.IsWork)
            {
                imageSource = null;
                return false;
            }
            if (file.FileType == PvfFileType.qst)
            {
                return GetQuestTypeIcon(pvf, file, out imageSource);
            }
            if (file.FileType == PvfFileType.emo)
            {
                return GetEmoIcon(pvf, file, out imageSource);
            }
            if (TreeFileIconList == null || TreeFileIconList.Count == 0)
            {
                imageSource = null;
                return false;
            }
            if (file.GetIcon(pvf, out var iconInfo))
            {
                if (TreeFileIconList != null && TreeFileIconList.TryGetValue(this.CombineImgPath(iconInfo.Value.Key.ToLower()), out var iconDic) && iconDic.TryGetValue(iconInfo.Value.Value, out imageSource))
                {
                    //imageSource = source;
                    return true;
                }
            }
            imageSource = null;
            return false;
        }

        private bool GetQuestTypeIcon(PvfGroup pvf, PvfFile file, out ImageSource? imageSource)
        {
            if (QuestTypeIconList == null || QuestTypeIconList.Count == 0)
            {
                imageSource = null;

                return false;
            }
            var type = file.GetQuestType(pvf);
            if (type == null)
            {
                imageSource = null;
                return false;
            }
            int index = (int)type;
            if (index < QuestTypeIconList.Count)
            {
                imageSource = QuestTypeIconList[index];
                return true;
            }
            imageSource = null;
            return false;
        }

        /// <summary>
        /// 获取表情图标
        /// </summary>
        /// <returns></returns>
        private bool GetEmoIcon(PvfGroup pvf, PvfFile file, out ImageSource? imageSource)
        {
            imageSource = null;
            if (this.EmoIconList == null || this.EmoIconList.Count == 0) return false;
            return EmoIconList.TryGetValue(file.FileName, out imageSource);
        }

        #endregion TreeIcon

        /// <summary>
        /// 清空已加载的NPK图标库
        /// </summary>
        public void ClearTreeIcon()
        {
            TreeFileIconList?.Clear();
            //TreeFileIconList?.Dispose();
            TreeFileIconList = null;
            this.QuestTypeIconList?.Clear();
            this.QuestTypeIconList = null;
            this.EmoIconList?.Clear();
            this.EmoIconList?.Dispose();
            this.EmoIconList = null;
        }

        public void Clear()
        {
            this.NpkImgDIC?.Clear();
            ClearTreeIcon();
            this.RaisePropertyChanged(nameof(Count));
        }

        public async void SaveToDisk()
        {
            return;
            Dictionary<string, Dictionary<int, string>> temp = new Dictionary<string, Dictionary<int, string>>();
            foreach (var item in TreeFileIconList)
            {
                Dictionary<int, string> t = new Dictionary<int, string>();
                foreach (var it in item.Value)
                {
                    t.Add(it.Key, ConvertImageSourceToBase64(it.Value));
                }

                temp.Add(item.Key, t);
            }

            //var json2 = JsonConvert.SerializeObject(temp);
            //System.IO.File.WriteAllText(Path.Combine(AppSetting.AppBasePath, "ImagePack2_Icons.json"), json2);

            var json = JsonConvert.SerializeObject(this);
            await System.IO.File.WriteAllTextAsync(Path.Combine(AppSetting.AppBasePath, "ImagePack2.json"), json);
        }

        public static string ConvertImageSourceToBase64(ImageSource imageSource)
        {
            if (imageSource == null) return null;

            System.Windows.Media.Imaging.BitmapEncoder encoder = new System.Windows.Media.Imaging.PngBitmapEncoder();
            encoder.Frames.Add(System.Windows.Media.Imaging.BitmapFrame.Create((System.Windows.Media.Imaging.BitmapSource)imageSource));

            using (MemoryStream ms = new MemoryStream())
            {
                encoder.Save(ms);
                byte[] imageBytes = ms.ToArray();
                return Convert.ToBase64String(imageBytes);
            }
        }

        public HashSet<string> ImgGetNpkFilePath(string imgPath)
        {
            var list = this.NpkImgDIC.Where(it => it.Key.Contains(imgPath.ToLower()));
            HashSet<string> path = new HashSet<string>();
            foreach (var item in list)
            {
                path.Add(this.GetNpkFilePath(item.Value));
            }
            return path;
        }

        public ResultData<Dictionary<string, string>> FilesToIconBase64(List<string> files, PvfGroup pvf)
        {
            ResultData<Dictionary<string, string>> re = new ResultData<Dictionary<string, string>>();

            if (!pvf.PvfIsOpen)
            {
                re.Msg = "请先载入PVF";
                return re;
            }
            if (this.IsWork)
            {
                re.Msg = AppSetting.Instance.GetIlogger().GetStrNoReplace("mess_ImagePack2_LoadWork");
                return re;
            }
            if (this.Count == 0)
            {
                re.Msg = AppSetting.Instance.GetIlogger().GetStr("EditorToolTipStyle_ItemCodeHover_NoImagePack2ModelDir");
                return re;
            }
            Dictionary<string, string> dic = new Dictionary<string, string>();
            foreach (var filePath in files.ToHashSet())
            {
                if (!pvf.FileList.TryGetValue(filePath, out var file)) continue;

                if (!this.TreeGetIcon(pvf, file, out var imageSource) || imageSource == null) continue;
                try
                {
                    dic.Add(filePath, ImageSourceToBase64(imageSource));
                }
                catch (Exception)
                {
                }
            }
            re.Data = dic;
            return re;
        }

        public class FilesToIconBase64Reponse
        {
            public string Path { get; set; }

            /// <summary>
            /// base64图标
            /// </summary>
            public string Icon { get; set; }
        }

        public ResultData<Dictionary<int, FilesToIconBase64Reponse>> FilesToIconBase64New(List<string> files, PvfGroup pvf)
        {
            ResultData<Dictionary<int, FilesToIconBase64Reponse>> re = new();

            if (!pvf.PvfIsOpen)
            {
                re.Msg = "请先载入PVF";
                return re;
            }
            if (this.IsWork)
            {
                re.Msg = AppSetting.Instance.GetIlogger().GetStrNoReplace("mess_ImagePack2_LoadWork");
                return re;
            }
            if (this.Count == 0)
            {
                re.Msg = AppSetting.Instance.GetIlogger().GetStr("EditorToolTipStyle_ItemCodeHover_NoImagePack2ModelDir");
                return re;
            }
            Dictionary<int, FilesToIconBase64Reponse> dic = new();
            foreach (var filePath in files.ToHashSet())
            {
                if (!pvf.FileList.TryGetValue(filePath, out var file)) continue;
                int? code = file.ItemCode;
                if (code == null) continue;
                if (!this.TreeGetIcon(pvf, file, out var imageSource) || imageSource == null) continue;
                try
                {
                    if (dic.ContainsKey(code.Value)) continue;
                    dic.Add(code.Value, new FilesToIconBase64Reponse
                    {
                        Icon = ImageSourceToBase64(imageSource),
                        Path = filePath
                    });
                }
                catch (Exception)
                {
                }
            }
            re.Data = dic;
            return re;
        }

        private string ImageSourceToBase64(ImageSource imageSource)
        {
            var bitmapSource = imageSource as System.Windows.Media.Imaging.BitmapSource;

            if (bitmapSource == null)
            {
                // Convert to BitmapSource if imageSource is not already a BitmapSource
                var drawingVisual = new DrawingVisual();
                using (var drawingContext = drawingVisual.RenderOpen())
                {
                    drawingContext.DrawImage(imageSource, new Rect(new System.Windows.Size(imageSource.Width, imageSource.Height)));
                }
                var rtb = new System.Windows.Media.Imaging.RenderTargetBitmap((int)imageSource.Width, (int)imageSource.Height, 96, 96, PixelFormats.Default);
                rtb.Render(drawingVisual);
                bitmapSource = rtb;
            }

            var encoder = new System.Windows.Media.Imaging.PngBitmapEncoder();
            var memoryStream = new MemoryStream();
            encoder.Frames.Add(System.Windows.Media.Imaging.BitmapFrame.Create(bitmapSource));
            encoder.Save(memoryStream);

            byte[] bitmapBytes = memoryStream.ToArray();

            return Convert.ToBase64String(bitmapBytes);
        }
    }

    public class JsonData
    {
        public IDictionary<string, UtImgFile> NpkImgDIC { get; private set; }

        /// <summary>
        /// 储存 NpkImgDIC 的文件名避免每个对象对储存
        /// </summary>
        public Dictionary<int, string> NpkFilePathDic { get; set; }

        public Dictionary<string, Dictionary<int, ImageSource>> TreeFileIconList { get; private set; }

        /// <summary>
        /// 任务类型图标列表
        /// </summary>
        public List<ImageSource> QuestTypeIconList { get; set; }

        public PooledDictionary<string, ImageSource> EmoIconList { get; set; }

        public string ToJson()
        {
            return JsonConvert.SerializeObject(this);
        }

        public static JsonData De(string json)
        {
            return JsonConvert.DeserializeObject<JsonData>(json);
        }
    }
}