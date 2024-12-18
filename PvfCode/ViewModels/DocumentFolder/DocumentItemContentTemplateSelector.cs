using Microsoft.WindowsAPICodePack;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace PvfCode.ViewModels.DocumentFolder
{
    public class DocumentItemContentTemplateSelector : DataTemplateSelector
    {
        /// <summary>
        /// PVF文档
        /// </summary>
        public DataTemplate PvfFileDocumentDataTemplate { get; set; }

        /// <summary>
        /// 宏商店
        /// </summary>
        public DataTemplate ViewMacroStoreDataTemplate { get; set; }

        /// <summary>
        /// PVF差异比较器
        /// </summary>
        public DataTemplate PvfDiffToolDataTemplate { get; set; }

        /// <summary>
        /// 书签商店
        /// </summary>
        public DataTemplate BookMarkStoreTemplate { get; set; }

        /// <summary>
        /// 首页
        /// </summary>
        public DataTemplate DocumentIndex { get; set; }

        /// <summary>
        /// 商店
        /// </summary>

        public DataTemplate ViewStoreList { get; set; }

        public DataTemplate PvfRelease { get; set; }

        public DataTemplate Import { get; set; }

        public DataTemplate ChatGPT { get; set; }

        /// <summary>
        ///
        /// </summary>
        /// <param name="item"></param>
        /// <param name="container"></param>
        /// <returns></returns>
        public override DataTemplate SelectTemplate(object item, DependencyObject container)
        {
            DocumentBase row = (DocumentBase)item;
            switch (row.DocumentType)
            {
                case Enums.PvfFileDocumentType.PVF文档:
                    return PvfFileDocumentDataTemplate;

                case Enums.PvfFileDocumentType.宏商店:
                    return ViewMacroStoreDataTemplate;
                    break;

                case Enums.PvfFileDocumentType.书签商店:
                    return BookMarkStoreTemplate;

                case Enums.PvfFileDocumentType.起始页:
                    return this.DocumentIndex;

                case Enums.PvfFileDocumentType.PVF差异比较器:
                    return this.PvfDiffToolDataTemplate;

                case Enums.PvfFileDocumentType.商店:
                    return this.ViewStoreList;

                case Enums.PvfFileDocumentType.发布:

                    return this.PvfRelease;

                case Enums.PvfFileDocumentType.导入文件:

                    return this.Import;

                case Enums.PvfFileDocumentType.chatGPT:
                    return this.ChatGPT;
            }

            return base.SelectTemplate(item, container);
        }

        private DataTemplate GetTemplate(DependencyObject container, object key)
        {
            if (container is FrameworkContentElement)
                return ((FrameworkContentElement)container).TryFindResource(key) as DataTemplate;
            if (container is FrameworkElement)
                return ((FrameworkElement)container).TryFindResource(key) as DataTemplate;
            return null;
        }
    }
}