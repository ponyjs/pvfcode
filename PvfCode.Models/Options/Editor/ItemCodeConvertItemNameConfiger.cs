using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using PvfCode.Models.Options.Editor.ItemCodeHoverConfigModels;
using PvfCode.Models.Options;

namespace PvfCode.Models.Options.Editor
{
    public class ItemCodeConvertItemNameConfiger
    {
        private ConfigFileHotReloadWatcher? _hotReloadWatcher;

        public string SavePath { get; set; } = System.IO.Path.Combine(AppSetting.AppBasePath, "ItemCodeHoverConfig.xml");

        /// <summary>
        /// Dictionary<文件名, Dictionary<标签名, Info>>
        /// *.XXX代表所有此类扩展名文件  xxx/XXX.xxx 代表固定文件
        /// </summary>
        public Dictionary<string, List<KeyValuePair<string, ItemCodeHoverInfoBase>>> DIC { get; set; }

        public ItemCodeConvertItemNameConfiger()
        {
            DIC = new();
        }

        public void StartHotReload()
        {
            if (_hotReloadWatcher != null)
            {
                _hotReloadWatcher.Start();
                return;
            }

            _hotReloadWatcher = new ConfigFileHotReloadWatcher(
                SavePath,
                () => XmlToModel(false),
                ex => AppSetting.Instance.GetIlogger()?.Error("代码智能提示热重载失败：" + ex.Message));
            _hotReloadWatcher.Start();
        }

        public List<KeyValuePair<string, ItemCodeHoverInfoBase>> Get(string fileName, string sectionName, int index, int itemCode)
        {
            return Get(DIC, fileName, sectionName, index, itemCode);
        }

        /// <summary>
        /// 创建当前配置快照，已打开编辑器继续使用打开时的配置，避免热重载影响现有文件。
        /// </summary>
        public Dictionary<string, List<KeyValuePair<string, ItemCodeHoverInfoBase>>> CreateSnapshot()
        {
            var source = DIC;
            if (source == null)
            {
                return new();
            }

            return source.ToDictionary(
                item => item.Key,
                item => item.Value == null
                    ? new List<KeyValuePair<string, ItemCodeHoverInfoBase>>()
                    : new List<KeyValuePair<string, ItemCodeHoverInfoBase>>(item.Value));
        }

        public static List<KeyValuePair<string, ItemCodeHoverInfoBase>> Get(
            Dictionary<string, List<KeyValuePair<string, ItemCodeHoverInfoBase>>> source,
            string fileName,
            string sectionName,
            int index,
            int itemCode)
        {
            List<KeyValuePair<string, ItemCodeHoverInfoBase>> result = new();
            if (source == null)
            {
                return null;
            }
            if (System.IO.Path.GetDirectoryName(fileName)?.Replace("\\", "/") == "etc/independentdrop")
            {
                if (source.TryGetValue("etc/independentdrop", out var val))
                {
                    return val;
                }
                else
                {
                    return null;
                }
            }
            //优先满足完整路径的
            if (source.TryGetValue(fileName,out var val2))
            {
           
                    foreach (var row in val2)
                    {
                        if (row.Key == sectionName)
                        {
                            result.Add(row);
                        }
                    }
                    return result;
           
            }
      
            foreach (var item in source)
            {

                if (LikeOperator.LikeString(fileName, item.Key, CompareMethod.Binary))
                {
                    foreach (var row in item.Value)
                    {
                        if (row.Key == sectionName)
                        {
                            result.Add(row);
                        }
                    }
                    return result;
                    //if (item.Value.TryGetValue(sectionName, out ItemCodeHoverInfoBase? info))
                    //{
                    //    return info.Get(index, itemCode);
                    //}
                }
            }
            return null;
        }

        public string ModelToXml(Dictionary<string, List<KeyValuePair<string, ItemCodeHoverInfoBase>>> source)
        {
            var xmldoc = new XmlDocument();

            var xmldecl = xmldoc.CreateXmlDeclaration("1.0", "UTF-8", null);
            xmldoc.AppendChild(xmldecl);
            //暂不添加注释 有BUG
            //var comment = xmldoc.CreateComment(Resource1.Comment);
            //xmldoc.AppendChild(comment);
            var rootElement = xmldoc.CreateElement("", "root", "");
            xmldoc.AppendChild(rootElement);

            foreach (var item in source)
            {
                var file = xmldoc.CreateElement("File");
                file.SetAttribute("FileName", item.Key);
                foreach (var dt in item.Value)
                {
                    dt.Value.CreateXmlElement(dt, xmldoc, file);
                }

                rootElement.AppendChild(file);
            }
            return Utools.UXMLFormat.ConvertXmlDocumentTostring(xmldoc); ;
        }

        public bool XmlToModel(bool showErrDialog = false)
        {
            try
            {
                if (!System.IO.File.Exists(this.SavePath))
                {
                    System.IO.File.WriteAllText(this.SavePath, Resource1.ItemCodeHoverConfig);
                }
                if (!System.IO.File.Exists(this.SavePath))
                {
                    var logger = AppSetting.Instance.GetIlogger();
                    logger.Error(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_LoadCodeIntelliSenseErrorFileNotExist"), this.SavePath));
                    return false;
                }
                Dictionary<string, List<KeyValuePair<string, ItemCodeHoverInfoBase>>> result = new();
                XmlReaderSettings settings = new XmlReaderSettings();
                settings.IgnoreComments = true;
                XmlDocument xmlDocument = new XmlDocument();
                XmlReader reader = XmlReader.Create(SavePath, settings);
                xmlDocument.Load(reader);

                if (xmlDocument.DocumentElement == null) return false;

                var list = xmlDocument.DocumentElement.SelectSingleNode("/root")?.ChildNodes;

                if (list == null)
                {
                    return false;
                }

                foreach (XmlNode item in list)
                {
                    var xe = (XmlElement)item;

                    var fileName = xe.GetAttribute("FileName");

                    if (string.IsNullOrEmpty(fileName)) continue;

                    if (!result.TryGetValue(fileName, out var sectionDic))
                    {
                        result.Add(fileName, new List<KeyValuePair<string, ItemCodeHoverInfoBase>>());
                        sectionDic = result[fileName];
                    }

                    foreach (XmlElement x2 in xe.ChildNodes)
                    {
                        string SectionName = x2.GetAttribute("SectionName");
                        string LstFileName = x2.GetAttribute("LstFileName");
                        string Description = x2.GetAttribute("Description");
                        string ParentSectionName = x2.GetAttribute("ParentSectionName");
                        ItemCodeHoverInfoBase info = null;
                        if (x2.Name == "Section")
                        {
                            string index = x2.GetAttribute("Index");
                            var IgnoreItemCode = x2.GetAttribute("IgnoreItemCode");
                            info = new ItemCodeHoverInfoDefault
                            {
                                Description = Description,
                                IgnoreItemCodeList = ToIndexList(IgnoreItemCode),
                                ParentSectionName = ParentSectionName,
                                IndexList = ToIndexList(index),
                                LstFileNames = ToLstFileNames(LstFileName),
                            };
                        }
                        else if (x2.Name == "SectionGroup")
                        {
                            var info2 = new ItemCodeHoverInfoGroup
                            {
                                ChildNodes = new Dictionary<int, ItemCodeHoverInfoBase>(),
                                ParentSectionName = ParentSectionName,
                            };

                            var groupChildNodes = x2.ChildNodes;

                            foreach (XmlNode groupChildNode in groupChildNodes)
                            {
                                var x3 = (XmlElement)groupChildNode;
                                if (x3.Name == "Index")
                                {
                                    LstFileName = x3.GetAttribute("LstFileName");
                                    Description = x3.GetAttribute("Description");
                                    var IgnoreItemCode = x3.GetAttribute("IgnoreItemCode");
                                    var index = x3.GetAttribute("Value");
                                    if (int.TryParse(index, out int val))
                                    {
                                        info2.ChildNodes.Add(val, new ItemCodeHoverInfoDefault()
                                        {
                                            Description = Description,
                                            IndexList = ToIndexList(index),
                                            LstFileNames = ToLstFileNames(LstFileName),
                                            IgnoreItemCodeList = ToIndexList(IgnoreItemCode),
                                        });
                                    }
                                }
                            }
                            info = info2;
                        }
                        else if (x2.Name == "SectionRange")
                        {
                            var IgnoreItemCode = x2.GetAttribute("IgnoreItemCode");
                            var startIndex = int.TryParse(x2.GetAttribute("StartIndex"), out int val) ? val : -1;

                            info = new ItemCodeHoverInfoRange
                            {
                                Description = Description,
                                IgnoreItemCodeList = ToIndexList(IgnoreItemCode),
                                ParentSectionName = ParentSectionName,
                                StartIndex = startIndex,
                                LstFileNames = ToLstFileNames(LstFileName),
                            };
                        }
                        if (info != null)
                        {
                            CreateValidationSection(info, x2.ChildNodes);
                            sectionDic.Add(new KeyValuePair<string, ItemCodeHoverInfoBase>(SectionName, info));
                        }
                    }
                }
                this.DIC = result;
                return true;
            }
            catch (Exception ex)
            {
                string err = string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_LoadCodeIntelliSenseError"), ex.Message);
                if (showErrDialog)
                {
                    AppSetting.Instance.GetIlogger().ShowMsg(err, true);
                }
                AppSetting.Instance.GetIlogger().Error(err);
                return false;
            }
        }

        /// <summary>
        /// 创建验证部分
        /// </summary>
        private void CreateValidationSection(ItemCodeHoverInfoBase info, XmlNodeList xmlNodeList)
        {
            if (xmlNodeList != null)
            {
                foreach (XmlElement item in xmlNodeList)
                {
                    if (item.Name == "ValidationSection")
                    {
                        if (info.ValidationSectionList == null)
                        {
                            info.ValidationSectionList = new List<KeyValuePair<string, ValidationSectionData>>();
                        }

                        var indexStr = item.GetAttribute("Index");
                        int? index = null;
                        if (!string.IsNullOrEmpty(indexStr))
                        {
                            index = int.TryParse(indexStr, out int val) ? val : null;
                        }
                        var currentLineStr = item.GetAttribute("CurrentLine");
                        bool? currentLine = null;
                        if (bool.TryParse(currentLineStr, out bool currentLineValue))
                        {
                            currentLine = currentLineValue;
                        }
                        KeyValuePair<string, ValidationSectionData> addData = new KeyValuePair<string, ValidationSectionData>(item.GetAttribute("Name"), new ValidationSectionData
                        {
                            Value = item.GetAttribute("Value"),
                            Index = index,
                            CurrentLine = currentLine,
                        });
                        info.ValidationSectionList.Add(addData);
                    }
                }
            }
        }

        private List<string> ToLstFileNames(string str)
        {
            var arr = str.Split(",", options: StringSplitOptions.RemoveEmptyEntries);
            return arr.ToList();
        }

        private List<int>? ToIndexList(string str)
        {
            if (string.IsNullOrEmpty(str)) return null;
            HashSet<int> result = new();
            var arr = str.Split(",", options: StringSplitOptions.RemoveEmptyEntries);
            foreach (var item in arr)
            {
                if (int.TryParse(item, out int val))
                {
                    result.Add(val);
                }
            }

            return result.Count == 0 ? null : result.ToList();
        }
    }
}
