using DevExpress.Xpf.Core;

using PvfCode.Dot;
using PvfCode.Dot.Desktop;
using PvfCode.ViewModels;
using PvfCode.ViewModels.DocumentFolder;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using TextEditLib;
using Utools;

namespace PvfCode.Views
{
    /// <summary>
    /// Interaction logic for WindowPublicSetting.xaml
    /// </summary>
    public partial class WindowPublicSetting : ThemedWindow
    {
        private readonly string? DefaultMenuKey;

        public WindowPublicSetting(string? menuKey = null)
        {
            var vm = new WindowPublicSettingViewModel();
            this.DataContext = vm;
            InitializeComponent();
            double h = SystemParameters.PrimaryScreenHeight;
            double w = SystemParameters.PrimaryScreenWidth;
            this.Height = h * 0.5;
            this.Width = w * 0.5;
            //this.MaxWidth = w * 0.8;
            //this.MaxHeight = h * 0.8;

            DefaultMenuKey = menuKey;
        }

        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);
            var vm = (this.DataContext as WindowPublicSettingViewModel);
            vm.Dispose();
            vm.AllowShowLuaMess = false;
            contentPanel.Content = null;
            this.DataContext = null;
            App.Current.MainWindow.Activate();
        }

        private async void WindowPublicSetting_Loaded(object sender, RoutedEventArgs e)
        {
            CreateTreeMenus();
            var vm = (WindowPublicSettingViewModel)this.DataContext;

            vm.TreeMenu.NotifyObserversOfChange();
            await Task.Delay(100);
            await this.Dispatcher.BeginInvoke(() =>
              {
                  foreach (var item in vm.TreeMenu)
                  {
                      if (item.Key == "通用")
                      {
                          vm.TreeSelectedItem = item;
                          this.tree.SelectedItems = new List<KeyValuePair<string, SettingMenuItem>> { item };
                      }
                  }
                  this.tree.View.ExpandAllNodes();
                  if (!string.IsNullOrEmpty(DefaultMenuKey))
                  {
                      SetMenuSelected(DefaultMenuKey);
                  }
              });
        }

        /// <summary>
        /// 创建左侧菜单
        /// </summary>
        private void CreateTreeMenus()
        {
            var vm = (WindowPublicSettingViewModel)this.DataContext;
            //vm.TreeMenu = new ObservableConcurrentDictionaryEx<string, SettingMenuItem>();
            var tree = vm.TreeMenu;

            tree.Add(AppSetting.Instance.GetIlogger()?.GetStr("ViewGlobalOptions_TreeMenu_Common"), new SettingMenuItem//通用
            {
                Data = (DataTemplate)this.FindResource("defaultSetting")
            });

            var editor = new ObservableConcurrentDictionaryEx<string, SettingMenuItem>();
            editor.Add(AppSetting.Instance.GetIlogger()?.GetStr("ViewGlobalOptions_TreeMenu_Setting"), new SettingMenuItem//通用设置
            {
                Data = (DataTemplate)this.FindResource("EditorSetting")
            });

            editor.Add(AppSetting.Instance.GetIlogger()?.GetStr("ViewGlobalOptions_TreeMenu_Setting_EditorHighlightColor"), new SettingMenuItem//编辑器高亮配色
            {
                Data = (DataTemplate)this.FindResource("EditorhighlightedSetting")
            });
            editor.Add(AppSetting.Instance.GetIlogger()?.GetStr("ViewGlobalOptions_TreeMenu_Setting_CodeIntelliSense"), new SettingMenuItem//代码智能提示
            {
                Data = (DataTemplate)this.FindResource("ItemCodeHoverConfig"),
                Parname = AppSetting.Instance.GetIlogger().GetStr("ViewGlobalOptions_TreeMenu_Setting_TextEditor")//文本编辑器
            });
            editor.Add("脚本文件格式化", new SettingMenuItem
            {
                Data = (DataTemplate)this.FindResource("ScriptFileContentFormatting"),
                Parname = AppSetting.Instance.GetIlogger().GetStr("ViewGlobalOptions_TreeMenu_Setting_TextEditor")
            });
            tree.Add(AppSetting.Instance.GetIlogger()?.GetStr("ViewGlobalOptions_TreeMenu_Setting_TextEditor"), new SettingMenuItem//文本编辑器
            {
                Children = editor,
                Data = (DataTemplate)this.FindResource("EditorSetting")
            });

            tree.Add(AppSetting.Instance.GetIlogger()?.GetStr("ViewGlobalOptions_TreeMenu_Setting_FileExplorer"), new SettingMenuItem//文件资源管理器
            {
                Data = (DataTemplate)this.FindResource("TreeListSettings")
            });
            tree.Add(AppSetting.Instance.GetIlogger()?.GetStr("ViewGlobalOptions_TreeMenu_Setting_AutoBackup"), new SettingMenuItem//自动备份
            {
                Data = (DataTemplate)this.FindResource("AutoBackupPvfSettings")
            });
            tree.Add(AppSetting.Instance.GetIlogger()?.GetStr("ViewGlobalOptions_TreeMenu_Setting_GlobalSearch"), new SettingMenuItem//全局搜索
            {
                Data = (DataTemplate)this.FindResource("PublicSearchServiceOptions")
            });

            var storeListOptions = new ObservableConcurrentDictionaryEx<string, SettingMenuItem>();
            storeListOptions.Add(AppSetting.Instance.GetIlogger()?.GetStr("ViewGlobalOptions_TreeMenu_Setting_Bookmark"), new SettingMenuItem//书签
            {
                Data = (DataTemplate)this.FindResource("StoreOptionsBookMark")
            });

            storeListOptions.Add(AppSetting.Instance.GetIlogger()?.GetStr("ViewGlobalOptions_TreeMenu_Setting_FileExplorerComment"), new SettingMenuItem//文件资源管理器注释
            {
                Data = (DataTemplate)this.FindResource("StoreOptionsFileListComment")
            });
            storeListOptions.Add(AppSetting.Instance.GetIlogger()?.GetStr("ViewGlobalOptions_TreeMenu_Setting_TagTranslation"), new SettingMenuItem//标签翻译
            {
                Data = (DataTemplate)this.FindResource("StoreOptionsTabComment")
            });
            storeListOptions.Add(AppSetting.Instance.GetIlogger()?.GetStr("ViewGlobalOptions_TreeMenu_Setting_CodeIntelliSense"), new SettingMenuItem//代码智能提示
            {
                Data = (DataTemplate)this.FindResource("StoreOptionsItemCodeHoverTooltip")
            });

            tree.Add(AppSetting.Instance.GetIlogger()?.GetStr("ViewGlobalOptions_TreeMenu_Setting_ShareSetting"), new SettingMenuItem//商店共享设定
            {
                Data = (DataTemplate)this.FindResource("StoreOptionsBookMark"),
                Children = storeListOptions
            });

            tree.Add(AppSetting.Instance.GetIlogger()?.GetStr("ViewGlobalOptions_TreeMenu_Setting_PvfDocumentGroup"), new SettingMenuItem//Pvf文档组选项
            {
                Data = (DataTemplate)this.FindResource("PvfDcoumentOptions"),
            });

            var gameOptions = new ObservableConcurrentDictionaryEx<string, SettingMenuItem>();
            gameOptions.Add(AppSetting.Instance.GetIlogger()?.GetStr("ViewGlobalOptions_TreeMenu_ServerConfig"), new SettingMenuItem()//服务器配置
            {
                Data = (DataTemplate)this.FindResource("GameServerOptions")
            });
            gameOptions.Add(AppSetting.Instance.GetIlogger()?.GetStr("ViewGlobalOptions_TreeMenu_ClientConfig"), new SettingMenuItem()//客户端配置
            {
                Data = (DataTemplate)this.FindResource("GameLoginClientOptions")
            });
            gameOptions.Add(AppSetting.Instance.GetIlogger()?.GetStr("ViewGlobalOptions_TreeMenu_LoginAccountConfig"), new SettingMenuItem()//登录账户配置
            {
                Data = (DataTemplate)this.FindResource("GameLoginAccountOptions")
            });
            tree.Add(AppSetting.Instance.GetIlogger()?.GetStr("ViewGlobalOptions_TreeMenu_StartGameConfig"), new SettingMenuItem//启动游戏配置
            {
                Data = (DataTemplate)this.FindResource("GameServerOptions"),
                Children = gameOptions
            });
            tree.Add("文件预览", new SettingMenuItem//启动游戏配置
            {
                Data = (DataTemplate)this.FindResource("PvfFilePreviewOptions"),
            });
        }

        private void PopupColorEdit_EditValueChanged(object sender, DevExpress.Xpf.Editors.EditValueChangedEventArgs e)
        {
            ThemeSwitcher.Instance.UpdateTextEditorColorOptions();

            foreach (var item in AppCore.ViewModelBase.RootDocument.Documents)
            {
                if (item is PvfFileDocument docu)
                {
                    docu.GetEditor()?.TextArea.TextView.Redraw();
                }
            }
            //ThemeSwitcher.Instance.PvfCodeThemeChangedEventInvoke();
        }

        //取消
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        //保存
        private async void Button_Click_1(object sender, RoutedEventArgs e)
        {
            if (!CheckStoreListData())
            {
                return;
            }
            _ = Task.Run(ServiceCloud.Instance.UploadStoreListDatas);
            await AppSetting.Instance.SaveSetting();
            this.Close();
        }

        /// <summary>
        /// 检查 商店共享信息
        /// </summary>
        private bool CheckStoreListData()
        {
            var vm = (WindowPublicSettingViewModel)this.DataContext;

            //检查书签
            if (AppSetting.Instance.BookMarkGroup.IsShare)
            {
                if (string.IsNullOrEmpty(AppSetting.Instance.BookMarkGroup.Title))
                {
                    SetMenuSelected(AppSetting.Instance.LuanguageOptions.GoToStoreShareOption_BookMark);//商店共享设定\\书签
                    AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_PleaseInputBookmarkName"));
                    return false;
                }
                if (string.IsNullOrEmpty(AppSetting.Instance.BookMarkGroup.Instructions))
                {
                    SetMenuSelected(AppSetting.Instance.LuanguageOptions.GoToStoreShareOption_BookMark);//"商店共享设定\\书签"
                    AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_PleaseInputBookmarkDescription"));
                    return false;
                }
                if (string.IsNullOrEmpty(AppSetting.Instance.BookMarkGroup.DetailedInstructions))
                {
                    SetMenuSelected(AppSetting.Instance.LuanguageOptions.GoToStoreShareOption_BookMark);//商店共享设定\\书签
                    AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_PleaseInputBookmarkDetail"));
                    return false;
                }
            }
            //检查文件资源管理器注释
            if (AppSetting.Instance.StoreOptions.UploadFileListComment)
            {
                if (string.IsNullOrEmpty(AppSetting.Instance.StoreOptions.FileListComment.Title))
                {
                    SetMenuSelected(AppSetting.Instance.LuanguageOptions.GoToStoreShareOption_FileExplorerComment);//商店共享设定\\文件资源管理器注释
                    AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_PleaseInputExplorerAnnotationName"));
                    return false;
                }
                if (string.IsNullOrEmpty(AppSetting.Instance.StoreOptions.FileListComment.Description))
                {
                    SetMenuSelected(AppSetting.Instance.LuanguageOptions.GoToStoreShareOption_FileExplorerComment);//\"商店共享设定\\\\文件资源管理器注释
                    AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_PleaseInputExplorerAnnotationDescription"));
                    return false;
                }
                if (string.IsNullOrEmpty(AppSetting.Instance.StoreOptions.FileListComment.DetailedInstructions))
                {
                    SetMenuSelected(AppSetting.Instance.LuanguageOptions.GoToStoreShareOption_FileExplorerComment);//商店共享设定\\文件资源管理器注释
                    AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_PleaseInputExplorerAnnotationDetail"));
                    return false;
                }
            }
            //检查标签翻译
            if (AppSetting.Instance.StoreOptions.UploadTabComment)
            {
                if (string.IsNullOrEmpty(AppSetting.Instance.StoreOptions.TabComment.Title))
                {
                    SetMenuSelected(AppSetting.Instance.LuanguageOptions.GoToStoreShareOption_TagTranslation);//商店共享设定\\标签翻译
                    AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_PleaseInputTagTranslationName"));
                    return false;
                }
                if (string.IsNullOrEmpty(AppSetting.Instance.StoreOptions.TabComment.Description))
                {
                    SetMenuSelected(AppSetting.Instance.LuanguageOptions.GoToStoreShareOption_TagTranslation);//商店共享设定\\标签翻译
                    AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_PleaseInputTagTranslationDescription"));
                    return false;
                }
                if (string.IsNullOrEmpty(AppSetting.Instance.StoreOptions.TabComment.DetailedInstructions))
                {
                    SetMenuSelected(AppSetting.Instance.LuanguageOptions.GoToStoreShareOption_TagTranslation);//商店共享设定\\标签翻译
                    AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_PleaseInputTagTranslationDetail"));
                    return false;
                }
            }
            //检查代码智能提示
            if (AppSetting.Instance.StoreOptions.UploadItemCodeHoverConfig)
            {
                if (string.IsNullOrEmpty(AppSetting.Instance.StoreOptions.ItemCodeHoverConfig.Title))
                {
                    SetMenuSelected(AppSetting.Instance.LuanguageOptions.GoToStoreShareOption_CodeIntelliSense);//商店共享设定\\代码智能提示
                    AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_PleaseInputCodeIntelliSenseName"));
                    return false;
                }
                if (string.IsNullOrEmpty(AppSetting.Instance.StoreOptions.ItemCodeHoverConfig.Description))
                {
                    SetMenuSelected(AppSetting.Instance.LuanguageOptions.GoToStoreShareOption_CodeIntelliSense);//商店共享设定\\代码智能提示
                    AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_PleaseInputCodeIntelliSenseDescription"));
                    return false;
                }
                if (string.IsNullOrEmpty(AppSetting.Instance.StoreOptions.ItemCodeHoverConfig.DetailedInstructions))
                {
                    SetMenuSelected(AppSetting.Instance.LuanguageOptions.GoToStoreShareOption_CodeIntelliSense);//商店共享设定\\代码智能提示
                    AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_PleaseInputCodeIntelliSenseDetail"));
                    return false;
                }
            }
            return true;
        }

        private bool SetMenuSelected(string path)
        {
            var vm = (WindowPublicSettingViewModel)this.DataContext;
            this.tree.View.ExpandAllNodes();
            var arr = path.Split("\\", options: System.StringSplitOptions.RemoveEmptyEntries);
            path = arr[0];
            if (arr.Length == 1)
            {
                foreach (var item in vm.TreeMenu)
                {
                    if (item.Key == path)
                    {
                        vm.TreeSelectedItem = item;
                        this.tree.SelectedItems = new List<KeyValuePair<string, SettingMenuItem>> { item };

                        return true;
                    }
                }
            }
            else
            {
                if (vm.TreeMenu.TryGetValue(arr[0], out var val))
                {
                    foreach (var item in val.Children)
                    {
                        if (item.Key == arr[1])
                        {
                            vm.TreeSelectedItem = item;
                            this.tree.SelectedItems = new List<KeyValuePair<string, SettingMenuItem>> { item };
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        /// <summary>
        /// 客户端路径拖拽
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void GameClientDir_Drop(object sender, DragEventArgs e)
        {
            var vm = (WindowPublicSettingViewModel)this.DataContext;
            var arr = ((string[])e.Data.GetData(DataFormats.FileDrop));
            if (arr == null || arr.Length == 0)
            {
                return;
            }
            string path = arr[0];

            string fileName = System.IO.Path.GetFileName(path).ToLower();
            string ex = System.IO.Path.GetExtension(path).ToLower();
            if (!string.IsNullOrEmpty(ex))
            {
                if (fileName != "dnf.exe")
                {
                    AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_PathNotExistDNF"), true);
                    return;
                }
                if (!System.IO.File.Exists(path))
                {
                    AppCore.ShowMsg("路径不存在 dnf.exe", true);
                    return;
                }
                AppSetting.Instance.GameOptions.GameClientPath = System.IO.Path.GetDirectoryName(path);
            }
            else
            {
                string dnfexePath = System.IO.Path.Combine(path, "dnf.exe");
                if (!System.IO.File.Exists(dnfexePath))
                {
                    AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_PathNotExistDNF"), true);
                    return;
                }
                else
                {
                    AppSetting.Instance.GameOptions.GameClientPath = path;
                }
            }
        }
    }
}
