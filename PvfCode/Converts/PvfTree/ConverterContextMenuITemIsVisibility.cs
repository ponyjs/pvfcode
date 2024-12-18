using PvfCode.ViewModels.TreeFolder;
using System;
using System.Globalization;
using System.Windows.Data;

namespace PvfCode.Converts.PvfTree
{
    public class ConverterContextMenuITemIsVisibility : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null) return false;
            var type = (TreeViewType)value;
            var re = false;
            switch (parameter.ToString())
            {
                case "删除"://
                    switch (type)
                    {
                        case TreeViewType.FileList:
                        case TreeViewType.SearchResult:
                            re = true;
                            break;
                    }
                    break;

                case "转到文件...":
                    switch (type)
                    {
                        case TreeViewType.FileList:
                            re = true;
                            break;
                    }
                    break;
                case "提取main":
                    switch (type)
                    {
                        case TreeViewType.FileList:
                        case TreeViewType.SearchResult:
                        case TreeViewType.PvfDiffLeft:
                        case TreeViewType.PvfDiffRight:
                            re = true;
                            break;
                    }
                    break;
                case "提取":
                    switch (type)
                    {
                        case TreeViewType.FileList:
                        case TreeViewType.SearchResult:
                            re = true;
                            break;
                    }
                    break;

                case "提取为lst":
                    switch (type)
                    {
                        case TreeViewType.FileList:
                        case TreeViewType.SearchResult:
                        case TreeViewType.ExtractFiles:
                        //case TreeViewType.PvfDiffLeft:
                        //case TreeViewType.PvfDiffRight:
                            re = true;
                            break;
                    }
                    break;

                case "导入":
                    switch (type)
                    {
                        case TreeViewType.FileList:
                            //case TreeViewType.SearchResult:
                            re = true;
                            break;
                    }
                    break;

                case "重命名":
                    switch (type)
                    {
                        case TreeViewType.FileList:
                            //case TreeViewType.SearchResult:
                            re = true;
                            break;
                    }
                    break;

                case "移除选中":
                    switch (type)
                    {
                        case TreeViewType.SearchResult:
                        case TreeViewType.ImportFiles:
                        case TreeViewType.ExtractFiles:
                        case TreeViewType.BatchOperation:
                            //case TreeViewType.FileListDescription:
                            re = true;
                            break;
                    }
                    break;

                case "编辑注释":
                    switch (type)
                    {
                        case TreeViewType.FileList:

                            re = true;
                            break;
                    }
                    break;

                case "展开所有节点":
                    re = type != TreeViewType.FileList;
                    break;

                case "转到文件资源管理器":
                    re = type == TreeViewType.SearchResult;
                    break;

                case "使用差异比较器打开":
                    switch (type)
                    {
                        case TreeViewType.FileList:
                        case TreeViewType.SearchResult:
                        case TreeViewType.ExtractFiles:
                        case TreeViewType.ImportFiles:
                        case TreeViewType.BatchOperation:
                            re = true;
                            break;
                    }
                    break;

                case "获取代码":
                    switch (type)
                    {
                        case TreeViewType.FileList:
                        case TreeViewType.SearchResult:
                        case TreeViewType.ExtractFiles:
                        case TreeViewType.BatchOperation:
                            re = true;
                            break;
                    }

                    break;

                case "添加到书签":
                    switch (type)
                    {
                        case TreeViewType.FileList:
                        case TreeViewType.SearchResult:
                            re = true;
                            break;
                    }
                    break;

                case "批处理":
                    switch (type)
                    {
                        case TreeViewType.FileList:
                        case TreeViewType.SearchResult:
                            re = true;
                            break;
                    }
                    break;

                case "新建空白文件":
                    re = type == TreeViewType.FileList ? true : false;
                    break;

                case "复制剪切":
                    switch (type)
                    {
                        case TreeViewType.FileList:
                        case TreeViewType.SearchResult:
                            re = true;
                            break;
                    }
                    break;

                case "粘贴":
                    re = type == TreeViewType.FileList ? true : false;

                    break;

                case "添加到查找视图":
                    re = type == TreeViewType.FileList ? true : false;
                    break;

                case "lst管理器":
                    re = type == TreeViewType.FileList ? true : false;
                    break;

                case "属性":
                    switch (type)
                    {
                        case TreeViewType.FileList:
                        case TreeViewType.SearchResult:
                            re = true;
                            break;
                    }
                    break;
                case "发送邮件":
                    switch (type)
                    {
                        case TreeViewType.FileList:
                  
                        case TreeViewType.SearchResult:
                 
              
                        case TreeViewType.ExtractFiles:
                    
                        case TreeViewType.SelectFiles:
                
                
                        case TreeViewType.BatchOperation:
                    
                        case TreeViewType.BatchOperationLog:

                            re = true;
                            break;

                    }
                    break;
            }

            return re;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return null;
        }
    }
}