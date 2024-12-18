using DevExpress.Mvvm.Native;
using PvfCode.LoggerBase;
using System.Collections.Concurrent;
using System.Windows.Input;

namespace PvfCode.Models.Pvf
{
    public class ListFileTable
    {
        private Ilogger _Logger;

        private Ilogger Logger
        {
            get
            {
                if (_Logger == null)
                {
                    _Logger = AppSetting.Instance.GetService<Ilogger>();
                }
                return _Logger;
            }
        }

        public string[] EquAndStkLstNames;

        /// <summary>
        /// lst代码表
        /// Dictionary<文件路径头部,Dictionary<代码,LstItem>>
        /// </summary>
        public Dictionary<string, Dictionary<int, LstItem>> CodeDic { get; set; }

        /// <summary>
        /// Lst文件 对应的 ItemCode最大值 最大值为当前最大值 使用时要+1
        /// </summary>
        public Dictionary<string, int> LstCountCode { get; set; }

        private Dictionary<string, string> _LstFilePaths;

        /// <summary>
        /// LST文件路径源 <lst代码表左侧KEY，lst文件完整路径>
        /// </summary>
        public Dictionary<string, string> LstFilePaths
        {
            get
            {
                if (_LstFilePaths == null)
                {
                    _LstFilePaths = new Dictionary<string, string>();
                }
                return _LstFilePaths;
            }
        }

        public ListFileTable()
        {
            CodeDic = new Dictionary<string, Dictionary<int, LstItem>>();
            LstCountCode = new Dictionary<string, int>();
            this.EquAndStkLstNames = new string[] { "equipment", "stackable" };
        }

        /// <summary>
        /// 获取lst文件代码 使用时+1
        /// </summary>
        /// <param name="filePath"></param>
        /// <returns></returns>
        public int GetLstNumMax(string filePath)
        {
            if (this.LstCountCode.TryGetValue(filePath, out var num))
            {
                this.LstCountCode.Remove(filePath);
                this.LstCountCode.Add(filePath, num + 1);
                return num;
            }
            else
            {
                this.LstCountCode.Add(filePath, 100000);
            }
            return 100000;
        }

        /// <summary>
        /// 获取指定lst中的 文件集合
        /// </summary>
        /// <param name="lstNames"></param>
        /// <returns></returns>
        public IEnumerable<string> GetLstFileList(IEnumerable<string> lstNames)
        {
            List<string> fileList = new List<string>();
            foreach (var lstName in lstNames)
            {
                if (this.CodeDic.TryGetValue(lstName, out var dic))
                {
                    foreach (var item in dic)
                    {
                        fileList.Add(item.Value.FullPath);
                    }
                }
            }
            return fileList;
        }

        public void SaveLstNumMax(string filePath, int value)
        {
            if (this.LstCountCode.TryGetValue(filePath, out var num))
            {
                this.LstCountCode.Remove(filePath);
                this.LstCountCode.Add(filePath, value);
            }
        }

        /// <summary>
        /// 使用代码搜索对应路径
        /// </summary>
        /// <returns></returns>
        public IEnumerable<string> ItemCodesToFilePathsAsync(IEnumerable<int> itemCodes, string key)
        {
            ConcurrentBag<string> result = new ConcurrentBag<string>();
            if (!this.CodeDic.ContainsKey(key))
            {
                return result;
            }

            var dic = this.CodeDic[key];

            Parallel.ForEach(itemCodes, code =>
            {
                if (dic.TryGetValue(code, out var val))
                {
                    result.Add(val.FullPath);
                }
            });
            return result;
        }

        public IEnumerable<string> ItemCodesToFilePathsAsync(string content, string key)
        {
            ConcurrentBag<string> result = new ConcurrentBag<string>();
            if (string.IsNullOrEmpty(content))
            {
                return result;
            }
            string[] sp = new string[] { "\t", " ", "\r\n" };
            var items = content.Split(sp, StringSplitOptions.RemoveEmptyEntries);
            if (items == null)
            {
                return result;
            }

            ConcurrentBag<int> itemCodes = new ConcurrentBag<int>();

            Parallel.ForEach(items, item =>
            {
                if (int.TryParse(item, out int itemCode))
                {
                    itemCodes.Add(itemCode);
                }
            });
            return ItemCodesToFilePathsAsync(itemCodes, key);
        }

        public void Clear()
        {
            CodeDic = null;
            LstCountCode = null;
            LstFilePaths.Clear();
        }

        /// <summary>
        /// 物品代码转文件路径
        /// </summary>
        /// <param name="lstName">lst名称</param>
        /// <param name="itemCode"></param>
        /// <returns></returns>
        public string? ItemCodeConvertFilePath(string lstName, int itemCode)
        {
            if (this.CodeDic.TryGetValue(lstName, out var dic))
            {
                if (dic.TryGetValue(itemCode, out var item))
                {
                    return item.FullPath;
                }
            }
            return null;
        }

        public string? ItemCodeConvertFilePath(IEnumerable<string> lstNames, int itemCode)
        {
            foreach (var lstName in lstNames)
            {
                if (this.CodeDic.TryGetValue(lstName, out var table))
                {
                    if (table.TryGetValue(itemCode, out var info))
                    {
                        return info.FullPath;
                    }
                }
            }
            return null;
        }

        public LstItem? GetLstItem(IEnumerable<string> lstNames, int itemCode)
        {
            foreach (var lstName in lstNames)
            {
                if (this.CodeDic.TryGetValue(lstName, out var table))
                {
                    if (table.TryGetValue(itemCode, out var info))
                    {
                        return info;
                    }
                }
            }
            return null;
        }

        public List<string>? ItemCodeConvertFilePath(IEnumerable<int> itemCodes, IEnumerable<string>? lstNames = null)
        {
            if (lstNames == null)
            {
                lstNames = this.EquAndStkLstNames;
            }
            List<string> result = new();
            itemCodes.ForEach(itemCode =>
            {
                var path = ItemCodeConvertFilePath(lstNames, itemCode);
                if (!string.IsNullOrEmpty(path))
                {
                    result.Add(path);
                }
            });
            return result.Count > 0 ? result : null;
        }

        public string? ItemCodeConvertFilePath(int itemCode, IEnumerable<string>? lstNames = null)
        {
            if (lstNames == null)
            {
                lstNames = this.EquAndStkLstNames;
            }

            var path = ItemCodeConvertFilePath(lstNames, itemCode);
            return path;
        }

        public PvfFile? ItemCodeConvertPvfFile(PvfPack pvf, int itemCode, IEnumerable<string>? lstNames = null)
        {
            var filePath = ItemCodeConvertFilePath(itemCode, lstNames);
            if (string.IsNullOrEmpty(filePath)) return null;
            pvf.FileList.TryGetValue(filePath, out var file);
            return file;
        }
    }
}