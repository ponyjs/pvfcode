using DevExpress.Mvvm.DataAnnotations;
using ICSharpCode.AvalonEdit.Document;
using ICSharpCode.AvalonEdit.Highlighting;
using PvfCode.Dot.Desktop;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace PvfCode.ViewModels.DocumentFolder.EditorHoverTooltip
{
    public class ToolTipViewModel_SectionComment : ToolTipViewModelBase
    {
        private readonly PvfFileType? FileType;

        public PvfCommentDto Comment
        {
            get { return GetProperty(() => Comment); }

            set { SetProperty(() => Comment, value); }
        }

        private readonly PvfCommentDtoRes CommentRes;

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

        public TextDocument Document { get; set; }

        /// <summary>
        /// 编辑器高亮语法
        /// </summary>
        public IHighlightingDefinition Highlighting
        {
            get { return GetProperty(() => Highlighting); }
            set { SetProperty(() => Highlighting, value); }
        }

        public ToolTipViewModel_SectionComment(PvfCommentDtoRes res, EditorTooltipDataTemplateSelector editorTooltipDataTemplateSelector) : base(editorTooltipDataTemplateSelector)
        {
            Document = new TextDocument();

            IsShare = true;
            CommentRes = res;
            FileType = res.FileType;
            Highlighting = ThemeSwitcher.Instance.GetHighlightingDefinition(FileType == null ? PvfFileType.equ : FileType.Value);

            if (string.IsNullOrEmpty(AppCore.NickNameTemp))
            {
                if (ServiceCloud.Instance.IsLogin && ServiceCloud.Instance.User != null)
                {
                    AppCore.NickNameTemp = ServiceCloud.Instance.User.NickName;
                }
            }
            NickName = AppCore.NickNameTemp;
        }

        public override async void Loaded()
        {
            IsLoading = true;
            //获取PVF注释

            //var data = await ServiceCloud.Instance.GetPvfComment(this.CommentRes);
            //var data = AppSetting.Instance.PvfConfig.GetPvfComment(CommentRes);
            var data = await ServicePvfTabComment.Instance.GetPvfComment(CommentRes);
            if (data.IsError)
            {
                Document.Text = data.Msg;
                Comment = new PvfCommentDto()
                {
                    Id = -1,
                    PvfCommentType = CommentRes.PvfCommentType
                };
            }
            else
            {
                Document.Text = data.Data.Comment;
                Comment = data.Data;
            }

            IsLoading = false;
        }

        [Command]
        public async void Save()
        {
            if (Comment == null)
            {
                Comment = new PvfCommentDto()
                {
                    Id = -1,
                    PvfCommentType = CommentRes.PvfCommentType
                };
            }
            IsLoading = true;
            if (Comment.Comment == Document.Text)
            {
                //AppCore.ShowMsg("没有更新任何内容，无需保存");
                await AppCore.Logger.ShowNotification(new LoggerBase.NotificationViewModel(AppSetting.Instance.AppName, "保存成功", Res.Instance.VisualStudioBlendLogo2015Pre_16x));
                IsLoading = false;
                _ = Task.Run(ServiceCloud.Instance.UploadStoreListDatas);
                return;
            }
            Comment.Comment = Document.Text;
            if (!string.IsNullOrEmpty(NickName))
            {
                if (Comment.Authors != null && !Comment.Authors.Contains(NickName))
                {
                    Comment.Authors += "|" + NickName;
                }
                else
                {
                    Comment.Authors = NickName;
                }
            }

            Comment.FileType = FileType;
            Comment.Section = CommentRes.Section;
            Comment.PvfCommentType = CommentRes.PvfCommentType;
            Comment.Create = DateTime.Now;
            Comment.UpdateTime = DateTime.Now;
            AppCore.NickNameTemp = NickName;
            await ServicePvfTabComment.Instance.AddComment(Comment);
            //AppSetting.Instance.PvfConfig.SavePvfComment(this.Comment);
            _ = Task.Run(ServiceCloud.Instance.UploadStoreListDatas);
            ////保存到云端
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
            IsLoading = false;
            await AppCore.Logger.ShowNotification(new LoggerBase.NotificationViewModel(AppSetting.Instance.AppName, "保存成功", Res.Instance.VisualStudioBlendLogo2015Pre_16x));
        }
    }
}