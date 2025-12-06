using PvfCode.Models.Pvf;
using PvfCode.Models.Pvf.Enums;
using System.Text;

namespace PvfCode.Services
{
    /// <summary>
    /// 代码表操作类
    /// </summary>
    public static class ServiceItemCodeTable
    {
        public static void Init(this PvfGroup pvf)
        {
            pvf.ListFileTable.CodeDic = new Dictionary<string, Dictionary<int, LstItem>>();
            pvf.ListFileTable.LstCountCode = new Dictionary<string, int>();
            List<PvfFile> fileList;
            if (AppSetting.Instance.PvfConfig.DefaultVersionType == PvfVersionType.V110_NOW)
            {
                var targetKeys = new HashSet<string>(ListPathHeaders.Keys.Select(k => k.ToLower()));

                fileList = pvf.FileList
                    .Where(kv => targetKeys.Contains(kv.Key.ToLower()))
                    .Select(kv => kv.Value)
                    .ToList();
                if (pvf.FileAny("list/quest.lst"))
                {
                    fileList.Add(pvf.GetFile("list/quest.lst"));
                }
                if (pvf.FileAny("list/mission.lst"))
                {
                    fileList.Add(pvf.GetFile("list/mission.lst"));
                }
            }
            else {
                fileList = (from item in pvf.FileList
                    where
item.Key == Utools.PathsHelper.PathFix(item.Value.DirectoryName) + item.Value.DirectoryName + ".lst"
                    select item.Value).ToList();
                if (pvf.FileAny("n_quest/quest.lst"))
                {
                    fileList.Add(pvf.GetFile("n_quest/quest.lst"));
                }
                if (pvf.FileAny("pvp_mission/mission.lst"))
                {
                    fileList.Add(pvf.GetFile("pvp_mission/mission.lst"));
                }
            }
            
            if (pvf.FileAny("etc/independentdrop.lst"))
            {
                fileList.Add(pvf.GetFile("etc/independentdrop.lst"));
            }
            foreach (var item in fileList)
            {
                //var file = item.Value;
                //var basePath = file.PathName;

                LoadLstFileItemCodes(item, pvf);
            }
            var skillLstFiles = GetSkillListFile(pvf);
            foreach (var file in skillLstFiles)
            {
                LoadLstFileItemCodes(file, pvf);
            }
        }
        private static readonly Dictionary<string, string> ListPathHeaders = new()
{
    { "list/town.lst", "town" },
    { "list/aura.lst", "aura" },
    { "list/region.lst", "region" },
    { "stagemap/stagemap.lst", "stagemap" },
    { "list/worldmap.lst", "worldmap" },
    { "list/appendage.lst", "appendage" },
    { "list/character.lst", "character" },
    { "list/equipment.lst", "equipment" },
    { "list/pet.lst", "pet" },
    { "list/stackable.lst", "stackable" },
    { "list/aicharacter.lst", "aicharacter" },
    { "list/dungeon.lst", "dungeon" },
    { "list/chatemoticon.lst", "chatemoticon" },
    { "list/monster.lst", "monster" },
    { "list/creature.lst", "creature" },
    { "list/map.lst", "map" },
    { "list/npc.lst", "npc" },
    { "list/itemshop.lst", "itemshop" },
    { "list/passiveobject.lst", "passiveobject" },
    { "list/quest.lst", "quest" },
    { "list/mission.lst", "mission" },
};
        public static string GetPathHeader(string fileName)
        {
            fileName = fileName.ToLower();

            if (ListPathHeaders.TryGetValue(fileName, out var header))
                return header;

            return null;
        }
        /// <summary>
        /// 初始化指定lst文件的代码表
        /// 在保存代码表文件时  导入文件时都应调用此方法更新代码表
        /// </summary>
        internal static void LoadLstFileItemCodes(PvfFile lstPvfFile, PvfGroup pvf)
        {
            if (lstPvfFile == null || pvf == null) return;

            Stringtable stringtable = pvf.Strtable;
            if (stringtable == null) return;

            string basePath = lstPvfFile.DirectoryName;
            string pathHeader = basePath;
            bool isSkill = lstPvfFile.IsSkillLst();
            if (isSkill)
            {
                basePath = "skill";
                pathHeader = GetSkillLstPathHeader(pvf, lstPvfFile);
                if (pathHeader == null)
                {
                    pathHeader = "skill";
                }
            }
            if (lstPvfFile.FileName == "etc/independentdrop.lst")
            {
                pathHeader = "independentdrop";
            }
            string tpathHeader = GetPathHeader(lstPvfFile.FileName);

            if (tpathHeader != null)
            {
                pathHeader = tpathHeader;
            }
            if (string.IsNullOrWhiteSpace(pathHeader) || !lstPvfFile.FileName.Contains(basePath)) return;

            if (pvf.ListFileTable.CodeDic.ContainsKey(pathHeader))
            {
                pvf.ListFileTable.CodeDic[pathHeader].Clear();
            }
            else
            {
                pvf.ListFileTable.CodeDic.Add(pathHeader, new Dictionary<int, LstItem>());
            }

            if (!pvf.ListFileTable.LstFilePaths.ContainsKey(pathHeader))
            {
                pvf.ListFileTable.LstFilePaths.Add(pathHeader, lstPvfFile.FileName);
            }
            if (pvf.ListFileTable.LstCountCode.ContainsKey(lstPvfFile.FileName))
            {
                pvf.ListFileTable.LstCountCode.Remove(lstPvfFile.FileName);
            }

            var dic = pvf.ListFileTable.CodeDic[pathHeader];
            var length = lstPvfFile.DataLen;

            if (!lstPvfFile.IsScriptFile || length < 12)
                return;
            string basePathCon = Utools.PathsHelper.PathFix(basePath);//避免每次都去计算

            for (var i = AppSetting.Instance.PvfConfig.DefaultcodeOffset; i < length - 5; i += 10)
            {
                var code = BitConverter.ToInt32(lstPvfFile.Data, i + 1);
                string itemPath = stringtable.GetStringItem(BitConverter.ToInt32(lstPvfFile.Data, i + 1 + 5));

                if (itemPath == null)
                {
                    continue;
                }
                if (!dic.ContainsKey(code))
                {
                    dic.Add(code, new LstItem(basePath, itemPath, code));
                }
                var filePath = (basePathCon + itemPath.Replace('\\', '/').ToLower());
                if (AppSetting.Instance.PvfConfig.DefaultVersionType == PvfVersionType.V110_NOW && basePathCon != "skill/")
                {
                    filePath = (itemPath.Replace('\\', '/').ToLower());
                }
                   
                if (pvf.FileList != null)
                {
                    pvf.FileList.TryGetValue(filePath, out PvfFile? file);
                    if (file != null)
                    {
                        file.ItemCode = code;
                        if (isSkill)
                        {
                            file.SkillLstItemPath = itemPath;
                        }
                    }
                }
            }
            if (pvf.ListFileTable.LstCountCode.ContainsKey(lstPvfFile.FileName))
            {
                pvf.ListFileTable.LstCountCode.Remove(lstPvfFile.FileName);
            }
            pvf.ListFileTable.LstCountCode.Add(lstPvfFile.FileName, dic.Keys.ToList().Max());
        }

        internal static string GetLstFileBasePath(PvfFile lstPvfFile, PvfGroup pvf)
        {
            string basePath = lstPvfFile.DirectoryName;
            string pathHeader = basePath;
            bool isSkill = lstPvfFile.IsSkillLst();
            if (isSkill)
            {
                //basePath = "skill";
                pathHeader = GetSkillLstPathHeader(pvf, lstPvfFile);
            }
            return pathHeader;
        }

        private static string SkillLstFile {
            get {
                if (AppSetting.Instance.PvfConfig.DefaultVersionType == PvfVersionType.V110_NOW)
                {
                    return "skill/skilllist.lst";
                }
                else { 
                    return "skill/skilllist.lst";
                }
            }
        }


        private static List<PvfFile> GetSkillListFile(PvfGroup pvf)
        {
            List<PvfFile> files = new List<PvfFile>();

            var file = pvf.GetFile(SkillLstFile);
            if (file == null)
            {
                return files;
            }

            var length = file.DataLen;

            if (!file.IsScriptFile || length < 12)
                return files;
          
            
            for (var i = AppSetting.Instance.PvfConfig.DefaultcodeOffset; i < length - 5; i += 10)
            {
                var fileName = ("skill/" + pvf.Strtable.GetStringItem(BitConverter.ToInt32(file.Data, i + 1 + 5))).Replace('\\', '/').ToLower();

                pvf.FileList.TryGetValue(fileName, out PvfFile? skillLstFile);
                if (skillLstFile != null)
                {
                    files.Add(skillLstFile);
                }
            }
            return files;
        }

        /// <summary>
        /// 获取技能头部路径
        /// </summary>
        /// <returns></returns>
        private static string GetSkillLstPathHeader(PvfGroup pvf, PvfFile lstFile)
        {
            var length = lstFile.DataLen;
            if (!lstFile.IsScriptFile || length < 12)
                return null;
            
            for (var i = AppSetting.Instance.PvfConfig.DefaultcodeOffset; i < length - 5; i += 10)
            {
                var itemPath = pvf.Strtable.GetStringItem(BitConverter.ToInt32(lstFile.Data, i + 1 + 5));
                int index = itemPath.IndexOf('/');
                if (index != -1)
                {
                    return ("skill/" + itemPath.Substring(0, index)).ToLower();
                }
            }
            return null;
        }

        #region 文件列表转 .lst Item

        //public static Dictionary<int, string> FilesToLstItems(PvfGroup pvf, IEnumerable<string> files)
        //{
        //    if (files == null) return null;
        //    return FilesToLstItems(pvf, pvf.GetFiles(files));
        //}

        public static Dictionary<int, string> FilesToLstItems(PvfGroup pvf, IEnumerable<string> fileList)
        {
            var files = pvf.GetFiles(fileList);
            if (files == null) return null;
            return FilesToLstItems(pvf, files);
        }

        public static Dictionary<int, string> FilesToLstItems(PvfGroup pvf, IEnumerable<PvfFile> fileList)
        {
            if (fileList == null) return null;
            Dictionary<int, string> dic = new Dictionary<int, string>();
            foreach (PvfFile file in fileList)
            {
                if (file.ItemCode != null)
                {
                    pvf.ListFileTable.CodeDic.TryGetValue(file.GetLstPathHeader(), out var codeDic);
                    {
                        if (codeDic != null)
                        {
                            if (codeDic.TryGetValue(file.ItemCode.Value, out var path))
                            {
                                if (!dic.ContainsKey(file.ItemCode.Value))
                                {
                                    dic.Add(file.ItemCode.Value, path.ItemPath);
                                }
                            }
                        }
                    }
                }
            }
            return dic;
        }

        public static string FilesToLstItemsToString(PvfGroup pvf, IEnumerable<string> files, out int count)
        {
            count = 0;
            if (files == null)
            {
                return null;
            }
            var dic = FilesToLstItems(pvf, files);

            return LstItemsDicToLstString(dic, out count);
        }

        public static string FilesToLstItemsToString(PvfGroup pvf, IEnumerable<PvfFile> files, out int count)
        {
            var dic = FilesToLstItems(pvf, files);
            return LstItemsDicToLstString(dic, out count);
        }

        private static string LstItemsDicToLstString(Dictionary<int, string> dic, out int count)
        {
            if (dic == null)
            {
                count = 0;
                return null;
            }
            count = dic.Count;
            StringBuilder bui = new StringBuilder();
            foreach (var item in dic)
            {
                bui.AppendLine(item.Key + "\t`" + item.Value + '`');
            }

            return bui.ToString();
        }

        #endregion 文件列表转 .lst Item
    }
}