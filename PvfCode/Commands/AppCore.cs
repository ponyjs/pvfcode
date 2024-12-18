using DevExpress.Mvvm;
using PvfCode.LoggerBase;
using PvfCode.Models.Macro;
using PvfCode.ViewModels;
using PvfCode.Views.BatchOperation;
using PvfCode.Views.Dialogs;
using PvfCode.Views.Macro;
using PvfCode.Views.SearchPvf.SearchName;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows;

namespace PvfCode
{
    public class AppCore
    {
        public static string Version
        {
            get { return Application.ResourceAssembly?.GetName()?.Version?.ToString(); }
        }

        /// <summary>
        /// 应用程序根目录
        /// </summary>
        public static string Root
        {
            get
            {
                return AppDomain.CurrentDomain.BaseDirectory;
            }
        }

        /// <summary>
        /// 是否为保存所有文档
        /// </summary>
        public static bool IsSaveAllDocument { get; set; }

        public static LoggerViewModel Logger { get; set; }

        public static MainWindowViewModel ViewModelBase;

        public static MainWindow MainWin
        {
            get
            {
                return (MainWindow)Application.Current.MainWindow;
            }
        }

        public static string NickNameTemp { get; set; }

        /// <summary>
        /// 编辑器查找面板搜索记录
        /// </summary>
        public static ObservableCollection<string> EditorSearchKeywordLog { get; set; } = new ObservableCollection<string>();

        /// <summary>
        /// 编辑器替换关键字记录
        /// </summary>
        public static ObservableCollection<string> EditorReplaceKeywordLog { get; set; } = new ObservableCollection<string>();

        public static void ShowMsg(string msg, bool isError = false, string? caption = null)
        {
            Logger.ShowMsg(msg, isError, caption);
        }

        public static void ShowMsg(IMessageBoxService messageBoxService, string msg, bool isError = false, string? caption = null)
        {
            caption = caption ?? ViewModelBase.AppName;
            App.Current.Dispatcher.Invoke(() =>
            {
                messageBoxService.ShowMessage(msg, caption, MessageButton.OK, isError ? MessageIcon.Error : MessageIcon.Asterisk);
            });
        }

        public static void CopyString(string obj)
        {
            try
            {
                Clipboard.SetText(obj);
            }
            catch (Exception)
            {
                //AppCore.ShowMsg(ex.Message, true);
            }
        }

        /// <summary>
        /// 打开PVF文件选择器并返回选中的文件 集合
        /// </summary>
        /// <param name="sourceType"></param>
        /// <returns></returns>
        public static IEnumerable<string> SelectPvfFileList(ViewModels.TreeFolder.TreeViewType sourceType, string? title = null)
        {
            var win = new Views.PvfTreeFolder.ViewSelectTreeFiles(sourceType)
            {
                WindowStartupLocation = WindowStartupLocation.CenterScreen
            };
            if (!string.IsNullOrEmpty(title))
            {
                win.Title = title;
            }
            win.ShowDialog();
            var vm = win.VM;
            if (vm.IsOk && vm.TreeViewModel.IsSelectedNodes)
            {
                return vm.TreeViewModel.GetSelectedFilePaths(ViewModels.TreeFolder.GetTreeType.File);
            }
            return null;
        }

        /// <summary>
        /// 用默认编辑器显示文本
        /// </summary>
        public static void ShowDefaultScriptEditorWindow(Views.ViewScriptEditorViewModel vm, Window? owner = null)
        {
            if (owner == null)
            {
                owner = App.Current.MainWindow;
            }
            new Views.ViewScriptEditor(vm)
            {
                Owner = owner,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            }.Show();
        }

        /// <summary>
        /// 选择PVF目录
        /// </summary>
        public static string SelectPvfFolderPath(Window? owner = null)
        {
            if (owner == null)
            {
                owner = App.Current.MainWindow;
            }
            var win = new Views.PvfTreeFolder.ViewSelectFolder() { Owner = owner };

            win.ShowDialog();
            var vm = (Views.PvfTreeFolder.ViewSelectFolderViewModel)win.DataContext;
            if (vm.SelectedItem != null)
            {
                return vm.SelectedItem.Value.Value.FullPath;
            }
            return null;
        }

        public static void Collect()
        {
            GC.Collect();

            GC.WaitForPendingFinalizers();

            GC.Collect();
            //Task.Run(Collect2);
        }

        private static void Collect2()
        {
            App.Current.Dispatcher.BeginInvoke(() =>
            {
                GC.Collect();

                GC.WaitForPendingFinalizers();

                GC.Collect();
            });
        }

        public static IntPtr GetWindowHandle(Window win)
        {
            System.Windows.Interop.WindowInteropHelper helper = new System.Windows.Interop.WindowInteropHelper(win);
            return helper.Handle;
        }

        #region 批处理详情信息

        /// <summary>
        /// 显示批处理详情信息
        /// </summary>
        /// <returns></returns>
        public static ICommand<(IEnumerable<string>, IEnumerable<string>)> ShowBatchOperationDetailsCommand
        {
            get
            {
                return new DelegateCommand<(IEnumerable<string>, IEnumerable<string>)>(ShowBatchOperationDetails);
            }
        }

        private static void ShowBatchOperationDetails((IEnumerable<string>, IEnumerable<string>) data)
        {
            var win = new WindowBatchOperationDetails(data.Item1, data.Item2)
            {
                Owner = App.Current.MainWindow,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };
            win.Show();
        }

        #endregion 批处理详情信息

        /// <summary>
        /// 选择宏保存路径
        /// </summary>
        /// <returns></returns>
        public static WindowMacroToolViewModel SelectMacroSavePath(Dot.Desktop.Enums.MacroType macroType, string Name, MacroData data)
        {
            WindowMacroTool win = new WindowMacroTool(true, macroType)
            {
                Owner = App.Current.MainWindow,
                WindowStartupLocation = WindowStartupLocation.CenterScreen
            };
            win.ShowDialog();
            var vm = win.VM;
            if (vm.IsSelect)
            {
                return vm;
            }
            return null;
        }

        /// <summary>
        /// 保存宏
        /// </summary>
        /// <param name="newData"></param>
        /// <param name="type"></param>
        /// <param name="owner"></param>
        /// <returns></returns>
        public static async Task<bool> SaveMacroData(MacroData newData, string title, Window owner, bool showShareCheckBox = true, bool isShare = false)
        {
            WIndowSaveMacroData win = new WIndowSaveMacroData(newData, title, showShareCheckBox, isShare)
            {
                Owner = owner,
                WindowStartupLocation = WindowStartupLocation.CenterScreen
            };
            var re = win.ShowDialog().Value;
            if (re)
            {
                AppSetting.Instance.MacroGroup.DoNotifyTrees();
                await AppCore.Logger.ShowNotification(new NotificationViewModel(AppSetting.Instance.AppName, "宏保存成功", Res.Instance.VisualStudioBlendLogo2015Pre_16x));
            }
            return re;
        }

        /// <summary>
        /// 创建Loading窗体
        /// </summary>
        /// <param name="title"></param>
        /// <param name="owner"></param>
        /// <returns></returns>
        public static WindowLoading CreateLoading(string title, Window owner)
        {
            WindowLoading win = null;
            App.Current.Dispatcher.Invoke(() =>
            {
                win = new WindowLoading(title)
                {
                    Owner = owner,
                    WindowStartupLocation = WindowStartupLocation.CenterOwner
                };
            });
            return win;
        }

        /// <summary>
        /// 提取为lst 提取成功后查看详情
        /// </summary>
        public static void ShowExtractLstWindow(string codes)
        {
            AppCore.ShowDefaultScriptEditorWindow(new Views.ViewScriptEditorViewModel(AppSetting.Instance.GetIlogger()?.GetStr("mess_LstExtractResult"), codes)
            {
                IsReadOnly = false
            });
        }

        public static DialogStringListViewModelResult ShowDialogStringListViewModelResult(DialogStringListViewModel vm)
        {
            var win = new DialogStringList(vm)
            {
                Owner = App.Current.MainWindow,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };
            win.ShowDialog();
            return win.Result;
        }

        /// <summary>
        /// 显示代码选择器
        /// </summary>
        public static int? ShowItemCodeSelectView(string title, Window? owner = null, IEnumerable<string>? pathNames = null, bool initItems = false)
        {
            if (owner == null) owner = App.Current.MainWindow;
            WindowSearchItemName windowSearchItemName = new WindowSearchItemName(title, false, pathNames, initItems)
            {
                Owner = owner,
                WindowStartupLocation = WindowStartupLocation.CenterScreen
            };
            if (!windowSearchItemName.ShowDialog().Value)
            {
                return null;
            }
            return windowSearchItemName.ItemCode;
        }

        /// <summary>
        /// 显示代码选择器 批量
        /// </summary>
        public static IEnumerable<int> ShowItemCodeListSelectView(string title, Window? owner = null, IEnumerable<string>? pathNames = null, bool initItems = false)
        {
            if (owner == null) owner = App.Current.MainWindow;
            WindowSearchItemName windowSearchItemName = new WindowSearchItemName(title, true, pathNames, initItems)
            {
                Owner = owner,
                WindowStartupLocation = WindowStartupLocation.CenterScreen
            };
            if (!windowSearchItemName.ShowDialog().Value)
            {
                return null;
            }
            return windowSearchItemName.ItemCodes();
        }

        /// <summary>
        /// 释放内存
        /// </summary>
        /// <returns></returns>

        public static async Task ClearMemory()
        {
            await Task.Run(() =>
            {
                Utools.WindowsEx.ClearMemorySilent(Process.GetCurrentProcess());
                GC.Collect();
                GC.Collect();
            });
        }
    }
}