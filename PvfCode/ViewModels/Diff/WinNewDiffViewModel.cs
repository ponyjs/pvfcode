using DevExpress.Mvvm.DataAnnotations;
using PvfCode.Controls.VisualCodeEditors;
using System;
using System.Linq;
using System.Text;

namespace PvfCode.ViewModels.Diff
{
    public class WinNewDiffViewModel : VsCodeEditorModelBase, IDisposable
    {
        public DiffSource LeftSource
        { get { return GetProperty(() => LeftSource); } set { SetProperty(() => LeftSource, value); } }

        public DiffSource RightSource
        { get { return GetProperty(() => RightSource); } set { SetProperty(() => RightSource, value); } }

        //编辑器加载完毕
        public override void Loaded(object sender)
        {
            EditorBase = (VsCodeEditor)sender;
            IsLoaded = true;
            RefEditor();
        }

        /// <summary>
        /// 刷新
        /// </summary>
        public async void RefEditor()
        {
            if (!this.IsLoaded)
            {
                return;
            }
            if (LeftSource != null)
            {
                var status = this.LeftSource.GetFileText(AppSetting.Instance.PvfConfig.DefaultEncoding);
                if (status.IsError)
                {
                    AppCore.ShowMsg(status.Msg, true);
                }
                else
                {
                    await this.EditorBase.SetDiffLeftText(status.Data, LeftSource.GetLanguageType());
                }
            }
            if (RightSource != null)
            {
                var status = this.RightSource.GetFileText(AppSetting.Instance.PvfConfig.DefaultEncoding);
                if (status.IsError)
                {
                    AppCore.ShowMsg(status.Msg, true);
                }
                else
                {
                    await this.EditorBase.SetDiffRightText(status.Data, RightSource.GetLanguageType());
                }
            }
        }

        /// <summary>
        /// 选择要对比的差异文件
        /// </summary>
        [Command]
        public void LeftDocuemntSelectDiffFile(bool fromSelectDisk)
        {
            SelectDiffFileOpenDocument(fromSelectDisk, true);
        }

        [Command]
        public void RightDocumentSelectDiffFile(bool fromSelectDisk)
        {
            SelectDiffFileOpenDocument(fromSelectDisk, false);
        }

        [Command]
        public async void SaveDocument(bool isLeft)
        {
            var source = isLeft ? LeftSource : RightSource;
            if (source == null)
            {
                return;
            }

            var text = isLeft ? await this.EditorBase.GetLeftDocumentText() : await this.EditorBase.GetRightDocumentText();
            var status = source.SaveFileText(text);
            if (status.IsError)
            {
                AppCore.ShowMsg(status.Msg, true);
                return;
            }
            AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_SaveSuccess"));
        }

        //转到下一个差异
        [Command]
        public async void OnGoToNextDiffFile()
        {
            await EditorBase?.GoToNextDiffLine();
        }

        private void SelectDiffFileOpenDocument(bool fromSelectDisk, bool isLeftDocument)
        {
            var encoding = Encoding.GetEncoding((int)AppSetting.Instance.PvfConfig.DefaultEncoding);
            string text;
            string filePath;
            DiffSource diffSource;
            if (fromSelectDisk)
            {
                var dialog = new Microsoft.WindowsAPICodePack.Dialogs.CommonOpenFileDialog
                {
                    Title = AppSetting.Instance.GetIlogger().GetStr("DocumentDiffEditor_SelectFileToCompare"),//请选择要对比的文件
                    IsFolderPicker = false,
                    Multiselect = false,
                    AllowPropertyEditing = true,
                    EnsurePathExists = true,
                    EnsureValidNames = true,
                };
                if (dialog.ShowDialog() == Microsoft.WindowsAPICodePack.Dialogs.CommonFileDialogResult.Ok)
                {
                    filePath = dialog.FileName;
                    diffSource = new DiffSource(filePath);
                }
                else
                {
                    return;
                }
            }
            else
            {
                //从PVF选择
                if (!AppCore.ViewModelBase.PVF.PvfIsOpen)
                {
                    //请先载入PVF封包
                    AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_PleaseLoadPvfPackFirst")); return;
                }
                var fileList = AppCore.SelectPvfFileList(TreeFolder.TreeViewType.FileList);
                if (fileList == null || fileList.Count() == 0)
                {
                    return;
                }
                filePath = fileList.ToList()[0];
                if (!AppCore.ViewModelBase.PVF.FileAny(filePath))
                {
                    //文件不存在
                    AppCore.ShowMsg(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_FileNotExist"), filePath), true); return;
                }
                diffSource = new DiffSource(AppCore.ViewModelBase.PVF, filePath);
            }

            if (isLeftDocument)
            {
                this.LeftSource = diffSource;
            }
            else
            {
                this.RightSource = diffSource;
            }
            this.RefEditor();
        }

        public void Dispose()
        {
            LeftSource = null;
            RightSource = null;
            EditorBase?.Clear();
            EditorBase?.Dispose();
        }
    }
}