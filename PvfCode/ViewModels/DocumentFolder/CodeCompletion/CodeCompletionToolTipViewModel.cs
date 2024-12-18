using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using ICSharpCode.AvalonEdit.Document;
using ICSharpCode.AvalonEdit.Highlighting;
using PvfCode.Dot.Desktop;
using PvfCode.Dot.Desktop.Enums;
using PvfCode.Models.CodeCompletionModels;
using System;
using System.Threading.Tasks;

namespace PvfCode.ViewModels.DocumentFolder.CodeCompletion
{
    public class CodeCompletionToolTipViewModel : ViewModelBase
    {
        public bool CompletionDataIsShare
        {
            get { return GetProperty(() => CompletionDataIsShare); }
            set { SetProperty(() => CompletionDataIsShare, value); }
        }

        public bool IsShare
        {
            get { return GetProperty(() => IsShare); }
            set { SetProperty(() => IsShare, value); }
        }

        public string NickName
        {
            get { return GetProperty(() => NickName); }

            set { SetProperty(() => NickName, value); }
        }

        public bool IsLoading
        {
            get { return GetProperty(() => IsLoading); }
            set { SetProperty(() => IsLoading, value); }
        }

        public CodeCompletionData CompletionData { get; set; }

        public TextDocument Document { get; set; }

        public TextDocument DocumentAutoText { get; set; }

        private readonly PvfFileType? FileType;

        public int TabControlSelectedIndex
        {
            get { return GetProperty(() => TabControlSelectedIndex); }
            set { SetProperty(() => TabControlSelectedIndex, value, SelectedIndexChanged); }
        }

        private void SelectedIndexChanged()
        {
            if (TabControlSelectedIndex == 1)
            {
                //获取自动完成文本
                this.DocumentAutoText.Text = this.CompletionData.CompleteText;
            }
        }

        public PvfCommentDto Comment
        {
            get { return GetProperty(() => Comment); }

            set { SetProperty(() => Comment, value); }
        }

        private readonly PvfCommentDtoRes CommentRes;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="completionData"></param>
        /// <param name="fileType"></param>
        public CodeCompletionToolTipViewModel(CodeCompletionData completionData, PvfFileType? fileType)
        {
            try
            {
                DocumentAutoText = new TextDocument();
                CompletionDataIsShare = true;
                this.IsShare = true;
                Dot.Desktop.Enums.PvfCommentType sectionType = Dot.Desktop.Enums.PvfCommentType.Section;
                switch (completionData.HighlightingType)
                {
                    //case HighlightingType.Header:
                    //    sectionType = Dot.Desktop.Enums.PvfCommentType.Header;
                    //    break;

                    case HighlightingType.String:
                        sectionType = Dot.Desktop.Enums.PvfCommentType.String;
                        break;

                    case HighlightingType.Section:
                        sectionType = Dot.Desktop.Enums.PvfCommentType.Section;
                        break;

                    case HighlightingType.SectionEnd:
                        sectionType = Dot.Desktop.Enums.PvfCommentType.Section;
                        break;
                }

                this.CommentRes = new PvfCommentDtoRes
                {
                    FileType = fileType,
                    PvfCommentType = sectionType,
                    Section = completionData.Text,
                };
                this.FileType = fileType;
                Highlighting = ThemeSwitcher.Instance.GetHighlightingDefinition(PvfFileType.equ);
                Document = new TextDocument();
                CompletionData = completionData;
                if (string.IsNullOrEmpty(AppCore.NickNameTemp))
                {
                    if (ServiceCloud.Instance.IsLogin && ServiceCloud.Instance.User != null)
                    {
                        AppCore.NickNameTemp = ServiceCloud.Instance.User.NickName;
                    }
                }
                this.NickName = AppCore.NickNameTemp;
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "CodeCompletionToolTipViewModel.CodeCompletionToolTipViewModel");
            }
        }

        /// <summary>
        /// 编辑器高亮语法
        /// </summary>
        public IHighlightingDefinition Highlighting
        {
            get { return GetProperty(() => Highlighting); }
            set { SetProperty(() => Highlighting, value); }
        }

        public async void Loaded(object sender)
        {
            await LoadPvfComment();
        }

        private async Task LoadPvfComment()
        {
            this.Document.Text = "";
            IsLoading = true;
            try
            {
                if (string.IsNullOrEmpty(this.CompletionData.Description))
                {
                    var data = await ServiceCloud.Instance.GetPvfComment(this.CommentRes);
                    if (data.IsError)
                    {
                        this.Document.Text = data.Msg;
                    }
                    else
                    {
                        this.Document.Text = data.Data.Comment;
                        this.Comment = data.Data;
                    }
                }
                else
                {
                    this.Document.Text = this.CompletionData.Description;
                }
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "CodeCompletionToolTipViewModel.LoadPvfComment");
            }
            IsLoading = false;
        }

        public bool IsEditorComment
        {
            get { return GetProperty(() => IsEditorComment); }

            set { SetProperty(() => IsEditorComment, value); }
        }

        /// <summary>
        /// 设置进入注释编辑模式
        /// </summary>
        [Command]
        public void OnEditorSetIsEditorComment()
        {
            IsEditorComment = true;
        }

        [Command]
        public async void SavePvfComment()
        {
            try
            {
                if (Comment == null)
                {
                    Comment = new PvfCommentDto();
                }
                this.IsLoading = true;
                if (string.IsNullOrEmpty(this.CompletionData.Description))
                {
                    if (Comment.Comment == this.Document.Text)
                    {
                        //AppCore.ShowMsg("没有更新任何内容，无需保存");
                        await AppCore.Logger.ShowNotification(new LoggerBase.NotificationViewModel(AppSetting.Instance.AppName, "保存成功", Res.Instance.VisualStudioBlendLogo2015Pre_16x));
                        IsLoading = false;
                        IsEditorComment = false;
                        _ = Task.Run(ServiceCloud.Instance.UploadStoreListDatas);
                        return;
                    }
                    Comment.Comment = this.Document.Text;
                    Comment.Authors = this.NickName;
                    Comment.FileType = this.FileType;
                    Comment.PvfCommentType = CommentRes.PvfCommentType;
                    Comment.Create = DateTime.Now;
                    Comment.UpdateTime = DateTime.Now;
                    AppCore.NickNameTemp = this.NickName;
                    ServicePvfTabComment.Instance.AddComment(this.Comment);
                    //AppSetting.Instance.PvfConfig.SavePvfComment(this.Comment);
                    _ = Task.Run(ServiceCloud.Instance.UploadStoreListDatas);
                    //保存到云端
                    //if (this.IsShare)
                    //{
                    //    await Task.Run(async () =>
                    //    {
                    //        var status = await ServiceCloud.Instance.AddPvfComment(this.Comment);
                    //        if (status.IsError)
                    //        {
                    //            AppCore.ShowMsg(status.Msg);
                    //        }
                    //    });
                    //}
                }
                else
                {
                    CompletionData.NickNames = CompletionData.NickNames + "|" + this.NickName;
                    this.CompletionData.Description = this.Document.Text;
                    await ServiceCloud.Instance.AddCodeCompletionData(this.CompletionData, this.IsShare); ;
                    await AppSetting.Instance.SaveSetting();
                }

                IsEditorComment = false;
                this.IsLoading = false;
                await AppCore.Logger.ShowNotification(new LoggerBase.NotificationViewModel(AppSetting.Instance.AppName, "保存成功", Res.Instance.VisualStudioBlendLogo2015Pre_16x));
            }
            catch (Exception ex)
            {
                this.IsLoading = false;
                IsEditorComment = false;
                AppCore.Logger.ErrorUploadDialog(ex, "CodeCompletionToolTipViewModel.SavePvfComment");
            }
        }

        [Command]
        public async void SaveCodeCompleData()
        {
            try
            {
                this.IsLoading = true;
                this.CompletionData.CompleteText = this.DocumentAutoText.Text;
                CompletionData.NickNames = CompletionData.NickNames + "|" + this.NickName;
                var re = await ServiceCloud.Instance.AddCodeCompletionData(this.CompletionData, this.CompletionDataIsShare);
                if (re.IsError)
                {
                    AppCore.ShowMsg(re.Msg, true);
                }
                await AppCore.Logger.ShowNotification(new LoggerBase.NotificationViewModel(AppSetting.Instance.AppName, "保存成功", Res.Instance.VisualStudioBlendLogo2015Pre_16x));
                this.IsLoading = false;
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "CodeCompletionToolTipViewModel.SaveCodeCompleData");
            }
        }
    }
}