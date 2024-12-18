using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using DevExpress.Mvvm.Xpf;

using ICSharpCode.AvalonEdit.Document;
using PvfCode.Models.Pvf;
using PvfCode.ViewModels.DocumentFolder;
using PvfCode.ViewModels.LstTools.AddarrayLstModels;

using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using WinCopies.Collections;

namespace PvfCode.ViewModels.LstTools
{
    public class WinLstToolsViewModel : ViewModelBase
    {
        public KeyValuePair<string, string>? SelectedItem
        {
            get { return GetProperty(() => SelectedItem); }
            set { SetProperty(() => SelectedItem, value); }
        }

        public bool IsLoading
        {
            get
            {
                return GetProperty(() => IsLoading);
            }
            set
            {
                SetProperty(() => IsLoading, value);
            }
        }

        public TextDocument Document { get; set; }
        public TextDocument DeleteDocument { get; set; }
        public ICSharpCode.AvalonEdit.Highlighting.IHighlightingDefinition Highlighting { get; set; }

        /// <summary>
        /// 启动后要选中的
        /// </summary>
        private readonly KeyValuePair<string, string>? PrepareSelectedItem;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="selectedItem"></param>
        public WinLstToolsViewModel(KeyValuePair<string, string>? selectedItem = null)
        {
            AddArrayLstModel = new AddArrayLstModel();
            DeleteDocument = new TextDocument()
            {
                Text = "//代码格式：可以用换行符分割:\r\n1\r\n2\r\n3\r\n//也可以用制表符分割：1\t2\t3\t\r\n" + "\r\n//lst行格式：\r\n10018	`character/common/jacket/cloth/vest_owool.equ`\r\n10019	`character/common/jacket/cloth/vest_wool.equ`\r\n10020	`character/common/jacket/cloth/robe_cfiber.equ`\r\n" +
                "\r\n//文件完整路径格式：\r\nstackable/10000418_10000586.stk\r\nstackable/10000418_10000587.stk\r\nstackable//10000418_10000590.stk"
            };

            PrepareSelectedItem = selectedItem;
            this.Document = new TextDocument();
            Highlighting = ThemeSwitcher.Instance.GetHighlightingDefinition(PvfFileType.lst);
        }

        public void Loaded()
        {
            this.SelectedItem = PrepareSelectedItem;
        }

        private PvfGroup Pvf
        {
            get
            {
                return AppCore.ViewModelBase.PVF;
            }
        }

        /// <summary>
        /// 节点被双击 打开此lst文档
        /// </summary>
        [Command]
        public void RowDoubleClick(RowClickArgs rowClickArgs)
        {
            if (this.SelectedItem != null)
            {
                var filePath = this.SelectedItem.Value.Value;
                if (AppCore.ViewModelBase.PVF.FileAny(filePath))
                {
                    AppCore.ViewModelBase.RootDocument.AddDocument(filePath, true);
                }
            }
        }

        //检查错误
        [Command]
        public async void OnCheckRepeatAndInexistence(string filePath)
        {
            this.Document.Text = "";
            if (filePath == null)
            {
                if (this.SelectedItem == null)
                {
                    return;
                }
                filePath = SelectedItem.Value.Value;
            }
            var pvf = this.Pvf;
            if (!pvf.PvfIsOpen)
            {
                return;
            }
            var file = pvf.GetFile(filePath);

            if (file == null)
            {
                AppCore.ShowMsg(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_FileNotExist"), filePath)); return;
            }

            var tabls = await pvf.LstFileToLstTab(file);
            if (tabls == null || tabls.Count == 0)
            {
                return;
            }
            HashSet<int> codes = new HashSet<int>();
            StringBuilder RepeatBui = new StringBuilder(AppSetting.Instance.GetIlogger()?.GetStr("mess_DuplicationOfCode_1"));
            StringBuilder filePathbui = new StringBuilder(AppSetting.Instance.GetIlogger()?.GetStr("mess_FilePathNotExist_2"));

            foreach (var item in tabls)
            {
                if (codes.Contains(item.Key))
                {
                    RepeatBui.AppendLine(item.Value.ToLstRow());
                }
                else
                {
                    codes.Add(item.Key);
                }
                if (!pvf.FileAny(item.Value.FullPath))
                {
                    filePathbui.AppendLine(item.Value.ToLstRow());
                }
            }
            StringBuilder bui = new StringBuilder();
            bui.Append(RepeatBui);
            bui.Append(filePathbui);
            this.Document.Text = bui.ToString();
        }

        /// <summary>
        /// 删除重复和代码不存在
        /// </summary>
        [Command]
        public async void OnDeleteRepeatAndInexistence(string filePath)
        {
            this.Document.Text = "";
            if (filePath == null)
            {
                if (this.SelectedItem == null)
                {
                    return;
                }
                filePath = SelectedItem.Value.Value;
            }
            var pvf = this.Pvf;
            if (!pvf.PvfIsOpen)
            {
                return;
            }
            var file = pvf.GetFile(filePath);

            if (file == null)
            {
                AppCore.ShowMsg(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_FileNotExist"), filePath)); return;
            }

            var tabls = await pvf.LstFileToLstTab(file);
            if (tabls == null || tabls.Count == 0)
            {
                return;
            }
            HashSet<int> codes = new HashSet<int>();
            StringBuilder RepeatBui = new StringBuilder(AppSetting.Instance.GetIlogger()?.GetStr("mess_LstDeleteSuccess"));
            StringBuilder filePathbui = new StringBuilder(AppSetting.Instance.GetIlogger()?.GetStr("mess_FilePathNotExist_2"));

            foreach (var item in tabls.ToArray())
            {
                if (codes.Contains(item.Key))
                {
                    RepeatBui.AppendLine(item.Value.ToLstRow());
                    tabls.Remove(item);
                }
                else
                {
                    codes.Add(item.Key);
                }

                if (!pvf.FileAny(item.Value.FullPath))
                {
                    filePathbui.AppendLine(item.Value.ToLstRow());
                    tabls.Remove(item);
                }
            }
            StringBuilder text = new StringBuilder("#PVF_File\r\n");
            foreach (var item in tabls)
            {
                text.AppendLine(item.Value.ToLstRow());
            }
            AppCore.ViewModelBase.PVF.SaveFileText(file, text.ToString());
            StringBuilder bui = new StringBuilder();
            bui.Append(RepeatBui);
            bui.Append(filePathbui);
            this.Document.Text = bui.ToString();
        }

        /// <summary>
        /// 检查路径重复
        /// </summary>
        [Command]
        public async void OnPathRepeat(string filePath)
        {
            this.Document.Text = "";
            if (filePath == null)
            {
                if (this.SelectedItem == null)
                {
                    return;
                }
                filePath = SelectedItem.Value.Value;
            }
            var pvf = this.Pvf;
            if (!pvf.PvfIsOpen)
            {
                return;
            }
            var file = pvf.GetFile(filePath);

            if (file == null)
            {
                AppCore.ShowMsg(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_FileNotExist"), filePath)); return;
            }

            var tabls = await pvf.LstFileToLstTab(file);
            if (tabls == null || tabls.Count == 0)
            {
                return;
            }
            Dictionary<string, int> lst = new Dictionary<string, int>();
            StringBuilder bui = new StringBuilder(AppSetting.Instance.GetIlogger()?.GetStr("mess_DuplicationOfPath_1"));
            foreach (var item in tabls)
            {
                if (lst.ContainsKey(item.Value.ItemPath))
                {
                    bui.AppendLine(item.Value.ToLstRow());
                }
                else
                {
                    lst.Add(item.Value.ItemPath, item.Key);
                }
            }

            this.Document.Text = bui.ToString();
        }

        /// <summary>
        /// 删除路径重复
        /// </summary>
        [Command]
        public async void OnDeletePathRepeat(string filePath)
        {
            this.Document.Text = "";
            if (filePath == null)
            {
                if (this.SelectedItem == null)
                {
                    return;
                }
                filePath = SelectedItem.Value.Value;
            }
            var pvf = this.Pvf;
            if (!pvf.PvfIsOpen)
            {
                return;
            }
            var file = pvf.GetFile(filePath);

            if (file == null)
            {
                AppCore.ShowMsg(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_FileNotExist"), filePath)); return;
            }

            var tabls = await pvf.LstFileToLstTab(file);
            if (tabls == null || tabls.Count == 0)
            {
                return;
            }
            Dictionary<string, int> lst = new Dictionary<string, int>();
            StringBuilder bui = new StringBuilder(AppSetting.Instance.GetIlogger()?.GetStr("mess_LstDeleteSuccess"));
            foreach (var item in tabls)
            {
                if (lst.ContainsKey(item.Value.ItemPath))
                {
                    bui.AppendLine(item.Value.ToLstRow());
                }
                else
                {
                    lst.Add(item.Value.ItemPath, item.Key);
                }
            }

            StringBuilder text = new StringBuilder("#PVF_File\r\n");
            foreach (var item in lst)
            {
                text.AppendLine($"{item.Value}\t`{item.Key}`");
            }
            AppCore.ViewModelBase.PVF.SaveFileText(filePath, text.ToString());
            this.Document.Text = bui.ToString();
        }

        //导出代码 名称
        [Command]
        public void OnExtractItemCodeOrItemName()
        {
            this.Document.Text = "";
            if (!AppCore.ViewModelBase.PVF.PvfIsOpen)
            {
                return;
            }
            if (this.SelectedItem == null)
            {
                return;
            }
            if (!AppCore.ViewModelBase.PVF.ListFileTable.CodeDic.ContainsKey(this.SelectedItem.Value.Key))
            {
                return;
            }
            var source = AppCore.ViewModelBase.PVF.ListFileTable.CodeDic[this.SelectedItem.Value.Key];
            var pvf = this.Pvf;
            StringBuilder sb = new StringBuilder();
            foreach (var item in source.Values)
            {
                var file = pvf.GetFile(item.FullPath);
                if (file != null)
                {
                    sb.AppendLine($"{item.ItemCode}\t{pvf.GetItemName(file)}");
                }
            }
            this.Document.Text = sb.ToString();
        }

        //排序
        [Command]
        public async void OnSortLst(bool sortCode)
        {
            this.Document.Text = "";
            if (this.SelectedItem == null)
            {
                AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_PleaseSelectLst"));
                return;
            }
            var filePath = this.SelectedItem.Value.Value;
            var file = Pvf.GetFile(filePath);
            var tabls = await Pvf.LstFileToLstTab(file);

            if (tabls == null || tabls.Count == 0)
            {
                this.Document.Text = AppSetting.Instance.GetIlogger()?.GetStr("mess_CurrentLstNoSortContent");
                return;
            }

            if (sortCode)
            {
                Dictionary<int, LstItem> dic = new Dictionary<int, LstItem>();
                StringBuilder bui = new StringBuilder();
                foreach (var item in tabls)
                {
                    if (dic.ContainsKey(item.Key))
                    {
                        bui.AppendLine(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_DuplicationOfCode_2"), item.Key));
                    }
                    else
                    {
                        dic.Add(item.Key, item.Value);
                    }
                }
                if (bui.Length > 0)
                {
                    this.Document.Text = string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_SortFailed"), bui.ToString());
                }
                else
                {
                    StringBuilder sb = new StringBuilder();
                    sb.AppendLine("#PVF_File\r\n");
                    dic = dic.OrderBy(p => p.Key).ToDictionary(p => p.Key, o => o.Value);
                    foreach (var item in dic)
                    {
                        sb.AppendLine(item.Value.ToLstRow());
                    }
                    SetSortResult(sb.ToString(), file.FileName);
                }
            }
            else
            {
                StringBuilder bui = new StringBuilder();
                Dictionary<string, LstItem> dic = new Dictionary<string, LstItem>();
                foreach (var item in tabls)
                {
                    if (dic.ContainsKey(item.Value.ItemPath))
                    {
                        bui.AppendLine(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_DuplicationOfPath_2"), item.Value.ItemPath));
                    }
                    else
                    {
                        dic.Add(item.Value.ItemPath, item.Value);
                    }
                }
                if (bui.Length > 0)
                {
                    this.Document.Text = string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_SortFailed"), bui.ToString());
                }
                else
                {
                    StringBuilder sb = new StringBuilder();
                    sb.AppendLine("#PVF_File\r\n");
                    dic = dic.OrderBy(p => p.Key).ToDictionary(p => p.Key, o => o.Value);
                    foreach (var item in dic)
                    {
                        sb.AppendLine(item.Value.ToLstRow());
                    }
                    SetSortResult(sb.ToString(), file.FileName);
                }
            }
        }

        private void SetSortResult(string text, string filePath)
        {
            this.Pvf.SaveFileText(filePath, text, null);
            this.Document.Text = AppSetting.Instance.GetIlogger()?.GetStr("mess_SortSuccessAndSaved") + text;
            if (AppCore.ViewModelBase.RootDocument.CheckIsOpen(filePath, out var doc))
            {
                if (doc != null && doc is PvfFileDocument d2)
                {
                    d2.RefDocumentText();
                }
            }
        }

        private void Logger(string text)
        {
            this.Document.Text = text;
        }

        #region 批量添加lst

        public AddArrayLstModel AddArrayLstModel { get; set; }

        /// <summary>
        /// 批量添加lst
        /// </summary>
        [Command]
        public async void OnAddArrayLst()
        {
            if (this.SelectedItem == null)
            {
                AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_PleaseSelectLst"));
                return;
            }
            if (!Pvf.PvfIsOpen)
            {
                return;
            }
            //格式化 输入的lst
            if (string.IsNullOrEmpty(this.AddArrayLstModel.ArrarLstString))
            {
                AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_PleaseInputLst"));
                return;
            }

            var arr = AddArrayLstModel.ArrarLstString.Split(new string[] { "\r\n", "\t" }, options: System.StringSplitOptions.RemoveEmptyEntries);

            if (arr == null || arr.Length == 1)
            {
                Logger(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_AddFailed"), arr[0]));
                return;
            }

            List<KeyValuePair<int, string>> addDic = new();
            var arrLen = arr.Length;
            for (int i = 0; i < arrLen; i++)
            {
                string str = arr[i];
                if (i + 1 >= arrLen)
                {
                    Logger(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_AddFailedFormatError"), str));
                    return;
                }
                if (!int.TryParse(str, out int code))
                {
                    Logger(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_AddFailedNotNumber"), str));
                    return;
                }
                string path = arr[i + 1];
                if (path[0] != '`' || path[path.Length - 1] != '`')
                {
                    Logger(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_AddFailedNotPath"), path));
                    return;
                }
                addDic.Add(new KeyValuePair<int, string>(code, path));
                i += 1;
            }
            var filePath = SelectedItem.Value.Value;
            var codeDicResult = await this.Pvf.LstFileTabCodeDic(filePath);
            if (codeDicResult.IsError)
            {
                this.Logger(codeDicResult.Msg);
                return;
            }
            var codeDic = codeDicResult.Data;
            var pathDicResult = await this.Pvf.LstFileTabPathDic(filePath);
            if (pathDicResult.IsError)
            {
                this.Logger(pathDicResult.Msg);
                return;
            }
            var pathDic = pathDicResult.Data;
            StringBuilder newText = new StringBuilder();
            StringBuilder log = new StringBuilder();
            var lstFile = Pvf.GetFile(filePath);
            string header = lstFile.FilePathHeader;
            int success = 0;
            HashSet<int> codeLog = new HashSet<int>();
            HashSet<string> pathLog = new HashSet<string>();
            foreach (var item in addDic)
            {
                //验证代码
                int itemCode = item.Key;
                if (codeDic.ContainsKey(itemCode) || codeLog.Contains(itemCode))
                {
                    switch (this.AddArrayLstModel.CodeRepeatManageType)
                    {
                        case CodeRepeatManageType.自动生成编号:
                            itemCode = Pvf.ListFileTable.GetLstNumMax(filePath) + 1;
                            break;

                        case CodeRepeatManageType.跳过:
                            log.AppendLine($"{ToLstLine(item)} {AppSetting.Instance.GetIlogger()?.GetStr("mess_DuplicationOfCode")}");
                            continue;

                        case CodeRepeatManageType.忽略:
                            break;
                    }
                }
                string path = item.Value.Replace("`", string.Empty);

                if (pathDic.Contains(path) || pathLog.Contains(path))
                {
                    switch (this.AddArrayLstModel.PathRepeatManageType)
                    {
                        case PathRepeatManageType.跳过:
                            log.AppendLine($"{ToLstLine(item)} {AppSetting.Instance.GetIlogger()?.GetStr("mess_DuplicationOfCode")}");
                            continue;

                        case PathRepeatManageType.忽略:

                            break;
                    }
                }
                var any = Pvf.GetLstFullPath(lstFile, path, out var fullPath);
                if (!any)
                {
                    switch (this.AddArrayLstModel.PathNotAnyManageType)
                    {
                        case PathRepeatManageType.跳过:
                            log.AppendLine($"{ToLstLine(item)} {AppSetting.Instance.GetIlogger()?.GetStr("mess_FilePathNotExist_3")}");
                            continue;

                        case PathRepeatManageType.忽略:
                            break;
                    }
                }
                codeLog.Add(itemCode);
                pathLog.Add(path);
                newText.AppendLine($"{itemCode}\t`{path}`");
                success++;
            }

            if (success > 0)
            {
                var lstText = Pvf.GetFileText(lstFile);
                Pvf.SaveFileText(lstFile, $"{lstText}\r\n{newText}");
            }
            this.Logger(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_OperationComplete"), success, addDic.Count - success, log, newText));
        }

        private string ToLstLine(KeyValuePair<int, string> keyValuePair)
        {
            return $"{keyValuePair.Key}\t{keyValuePair.Value}";
        }

        #endregion 批量添加lst
    }
}