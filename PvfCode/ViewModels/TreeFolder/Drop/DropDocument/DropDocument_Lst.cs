using Collections.Pooled;

using PvfCode;
using PvfCode.Controls.TextEditorFolder;

using PvfCode.ViewModels.DocumentFolder;

using PvfCode.ViewModels.TreeFolder.Drop;
using System;

using System.Text;

namespace ViewModels.TreeFolder.Drop.DropDocument
{
    /// <summary>
    /// 文件资源管理器 投放文本编辑器 lst
    /// </summary>
    internal class DropDocument_Lst : DropDocumentModelBase
    {
        public override async void Drop(PooledSet<string> fileList, TextEditorBase editor, PvfFileDocument vm)
        {
            if (fileList == null || fileList.Count == 0)
            {
                AppCore.Logger.Warning(AppSetting.Instance.GetIlogger()?.GetStr("mess_DeliverFail_NoFile"));
                return;
            }

            var files = AppCore.ViewModelBase.PVF.GetFiles(fileList);
            if (files == null && files.Count == 0)
            {
                AppCore.Logger.Warning(AppSetting.Instance.GetIlogger()?.GetStr("mess_DeliverFail_NoFile"));
                return;
            }
            var pvf = AppCore.ViewModelBase.PVF;
            //拿到被投放的lst文件
            var lstFile = vm.File;
            string lstFullPath = lstFile.FileName;
            //生成一个代码表 用于判断被投放的文件是否被注册
            PooledDictionary<int, string> itemPathdic = new();
            PooledDictionary<string, int> pathItemdic = new();

            string pathHeader = lstFile.GetLstPathHeader();

            var documentText = vm.Document.Text;

            if (!string.IsNullOrEmpty(documentText))
            {
                var textArr = documentText.Split("\r\n", options: StringSplitOptions.RemoveEmptyEntries);
                foreach (var row in textArr)
                {
                    var rowArr = row.Split("\t", options: StringSplitOptions.RemoveEmptyEntries);
                    if (rowArr != null && rowArr.Length == 2)
                    {
                        if (int.TryParse(rowArr[0], out int itemCode))
                        {
                            string name = pathHeader + "/" + rowArr[1].Replace("`", string.Empty).ToLower();
                            if (!itemPathdic.ContainsKey(itemCode))
                            {
                                itemPathdic.Add(itemCode, name);
                            }
                            if (!pathItemdic.ContainsKey(name))
                            {
                                pathItemdic.Add(name, itemCode);
                            }
                        }
                    }
                }
            }

            if (!AppSetting.Instance.PvfConfig.LstExtensions.ContainsKey(lstFile.FileName))
            {
                AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_DeliverFail_NotSupport"));
                return;
            }
            PvfFileType fileType = AppSetting.Instance.PvfConfig.LstExtensions[lstFile.FileName];
            var haveAlreadyRegistered = new PooledList<string>();
            StringBuilder bui = new StringBuilder();
            int maxNumValue = pvf.ListFileTable.GetLstNumMax(lstFullPath);
            var pathHeaderLength = pathHeader.Length + 1;
            PooledList<string> notFiles = new PooledList<string>();
            int successNum = 0;
            foreach (var item in files)
            {
                string fullPath = item.FileName;

                //确认要被添加的文件扩展名=lst文件的扩展名
                if (item.FileType == fileType)
                {
                    //检查代码是否该lst注册
                    if (pathItemdic.ContainsKey(fullPath))
                    {
                        haveAlreadyRegistered.Add(fullPath);//记录已被注册的项目
                    }
                    else
                    {
                        //注册lst
                        //判断文件名是否为纯数字 如果是使用这个数字作为编号！
                        string fileName = System.IO.Path.GetFileNameWithoutExtension(fullPath);
                        int index;
                        if (int.TryParse(fileName, out int numValue))
                        {
                            if (!itemPathdic.ContainsKey(numValue))
                            {
                                index = numValue;
                            }
                            else
                            {
                                maxNumValue++;
                                index = maxNumValue;
                            }
                        }
                        else
                        {
                            //递增
                            maxNumValue++;
                            index = maxNumValue;
                        }
                        bui.AppendLine($"{index}\t`{fullPath.Substring(pathHeaderLength, fullPath.Length - pathHeaderLength)}`");
                        successNum++;
                    }
                }
                else
                {
                    notFiles.Add(fullPath);
                }
            }

            pvf.ListFileTable.SaveLstNumMax(lstFullPath, maxNumValue);

            //然后在光标所在行开始插入
            if (bui.Length > 0)
            {
                DocumentAppend(bui, editor);
            }
            StringBuilder errMsg = new StringBuilder(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_SuccessCount"),successNum) );
            //检查文件名是否被注册
            if (haveAlreadyRegistered.Count > 0)
            {
                errMsg.Append(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_DuplicateCount"), haveAlreadyRegistered.Count));
            }
            if (notFiles.Count > 0)
            {
                errMsg.Append(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_NotMatchCount"), notFiles.Count) );
            }
            AppCore.Logger.Success(errMsg.ToString());

            await AppCore.Logger.ShowNotification(new PvfCode.LoggerBase.NotificationViewModel(AppSetting.Instance.GetIlogger()?.GetStr("mess_DeliverResult"), errMsg.ToString(), Res.Instance.VisualStudioBlendLogo2015Pre_16x, AppSetting.Instance.GetIlogger()?.GetStr("mess_Detail"), () => Show(bui, notFiles, haveAlreadyRegistered)));
        }

        public void Show(StringBuilder successList, PooledList<string> notList, PooledList<string> haveAlreadyRegistered)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_RegisterSuccess"),successList) );
            sb.AppendLine(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_FileTypeNotMatch"), string.Join("\r\n", notList)) );
            sb.AppendLine(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_HaveAlreadyRegistered"), string.Join("\r\n", haveAlreadyRegistered)) );

            AppCore.ShowDefaultScriptEditorWindow(new PvfCode.Views.ViewScriptEditorViewModel(AppSetting.Instance.GetIlogger()?.GetStr("mess_DeliverResult"), sb.ToString())
            {
                IsReadOnly = true
            });
        }
    }
}