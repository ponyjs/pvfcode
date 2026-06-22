using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using ICSharpCode.AvalonEdit.Document;
using ICSharpCode.AvalonEdit.Highlighting;
using Microsoft.WindowsAPICodePack.Dialogs;
using PvfCode.Models.Pvf;
using PvfCode.ViewModels.TreeFolder;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using Utools;

namespace PvfCode.ViewModels
{
    public class WindowPublicSettingViewModel : ViewModelBase, System.IDisposable
    {
        private const string ScriptFileFormattingMenuName = "脚本文件格式化";

        public TextDocument ScriptFileContentFormattingDocument { get; set; }
        public IHighlightingDefinition Highlighting { get; set; }

        public bool ShowSaveButton
        {
            get { return GetProperty(() => ShowSaveButton); }
            set { SetProperty(() => ShowSaveButton, value); }
        }

        public PVfTreeChildrenSelector ChildNodesSelector
        {
            get; set;
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        public WindowPublicSettingViewModel()
        {
            TreeMenu = new ObservableConcurrentDictionaryEx<string, SettingMenuItem>();
            //初始化子节点选择器
            ChildNodesSelector = new PVfTreeChildrenSelector(GetChildItems);
            ScriptFileContentFormattingDocument = new TextDocument()
            {
            };
            ItemCodeHoverDocument = new TextDocument();
            ReadScriptFileContentFormatting();
            this.LoadItemCodeHoverXml();
            Highlighting = ThemeSwitcher.Instance.GetHighlightingDefinition("XML");
        }

        /// <summary>
        /// 子节点选择器
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        private IEnumerable GetChildItems(object obj)
        {
            if (obj == null) return null;
            KeyValuePair<string, SettingMenuItem> item = (KeyValuePair<string, SettingMenuItem>)obj;

            if (!item.Value.HaveChildren()) return null;
            //item.Value.Children.Not();

            return item.Value.Children;
        }

        public ObservableConcurrentDictionaryEx<string, SettingMenuItem> TreeMenu { get; set; }

        public KeyValuePair<string, SettingMenuItem> TreeSelectedItem
        {
            get { return GetProperty(() => TreeSelectedItem); }
            set { SetProperty(() => TreeSelectedItem, value, SelectedItemChanged); }
        }

        /// <summary>
        /// 菜单被选择
        /// </summary>
        private void SelectedItemChanged()
        {
            if (this.TreeSelectedItem.Key == AppSetting.Instance.GetIlogger()?.GetStr("ViewGlobalOptions_TreeMenu_Setting_CodeIntelliSense")
                && this.TreeSelectedItem.Value.Parname == AppSetting.Instance.GetIlogger()?.GetStr("ViewGlobalOptions_TreeMenu_Setting_TextEditor"))
            {
                this.ShowSaveButton = false;
                return;
            }
            if (this.TreeSelectedItem.Key == ScriptFileFormattingMenuName
                && this.TreeSelectedItem.Value.Parname == AppSetting.Instance.GetIlogger()?.GetStr("ViewGlobalOptions_TreeMenu_Setting_TextEditor"))
            {
                this.ShowSaveButton = false;
                return;
            }
            ShowSaveButton = true;
        }

        public DataTemplate SelectedItemData
        {
            get { return GetProperty(() => SelectedItemData); }
            set { SetProperty(() => SelectedItemData, value); }
        }

        /// <summary>
        /// 选择PVF备份路径
        /// </summary>
        [Command]
        public void OnSelectPvfBackupPath()
        {
            CommonOpenFileDialog dialog = new CommonOpenFileDialog()
            {
                IsFolderPicker = true,
                Title = AppSetting.Instance.GetIlogger().GetStr("mess_PleaseSelectPvfPath")
            };

            var openResult = dialog.ShowDialog();
            if (openResult == CommonFileDialogResult.Ok)
            {
                AppSetting.Instance.PvfConfig.AutoTheBackupPvfConfig.BackupPath = dialog.FileName;
            }
        }

        #region 文档格式化配置文件

        /// <summary>
        /// 重载PVF文件格式化配置
        /// </summary>
        [Command]
        public void HotReloadScriptFileContentFormatting()
        {
            if (Services.PvfParsingNew.PraserInfoProviderConfiger.Init())
            {
                ReadScriptFileContentFormatting();
                AppCore.Logger.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_ReloadSuccess"));
            }
        }

        /// <summary>
        /// 读取PVF文档格式化配置文件
        /// </summary>
        [Command]
        public void ReadScriptFileContentFormatting()
        {
            if (System.IO.File.Exists(Services.PvfParsingNew.PraserInfoProviderConfiger.ConfigFilePath))
            {
                ScriptFileContentFormattingDocument.Text = System.IO.File.ReadAllText(Services.PvfParsingNew.PraserInfoProviderConfiger.ConfigFilePath);
            }
            else
            {
                ScriptFileContentFormattingDocument.Text = $"<!-- 文件不存在：{Services.PvfParsingNew.PraserInfoProviderConfiger.ConfigFilePath} -->";
            }
        }

        [Command]
        public async void SaveScriptFileContentFormatting()
        {
            if (string.IsNullOrEmpty(this.ScriptFileContentFormattingDocument.Text))
            {
                AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_ConfigFileCannotBeEmpty"));
                return;
            }
            try
            {
                await System.IO.File.WriteAllTextAsync(Services.PvfParsingNew.PraserInfoProviderConfiger.ConfigFilePath, this.ScriptFileContentFormattingDocument.Text);
                AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_SaveSuccess"));
                HotReloadScriptFileContentFormatting();//重载
                if (AppSetting.Instance.UploadScriptFileContentFormatting)
                {
                    if (!ServiceCloud.Instance.IsLogin)
                    {
                        AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_LoginToSubmitToCloud"));
                    }
                    else
                    {
                        var re = await ServiceCloud.Instance.UploadScriptFileContentFormatting(new Dot.Desktop.ScriptFileContentFormattingRes
                        {
                            XML = this.ScriptFileContentFormattingDocument.Text
                        });

                        //提交到云端
                    }
                }
            }
            catch (System.Exception ex)
            {
                AppCore.ShowMsg(ex.Message, true);
            }
        }

        [Command]
        public void OpenScriptFileContentFormatting()
        {
            try
            {
                if (System.IO.File.Exists(Services.PvfParsingNew.PraserInfoProviderConfiger.ConfigFilePath))
                {
                    Utools.FileHelper.OpenFolderAndSelectFile(Services.PvfParsingNew.PraserInfoProviderConfiger.ConfigFilePath);
                }
                else
                {
                    AppCore.ShowMsg(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_FileNotExist"), Services.PvfParsingNew.PraserInfoProviderConfiger.ConfigFilePath), true);
                }
            }
            catch (System.Exception ex)
            {
                AppCore.ShowMsg(ex.Message, true);
            }
        }

        #endregion 文档格式化配置文件

        #region ItemCodeHoverConfig

        public TextDocument ItemCodeHoverDocument { get; set; }

        private void LoadItemCodeHoverXml()
        {
            try
            {
                if (System.IO.File.Exists(AppSetting.Instance.EditConfig.ItemCodeConvertItemNameConfiger.SavePath))
                {
                    this.ItemCodeHoverDocument.Text = System.IO.File.ReadAllText(AppSetting.Instance.EditConfig.ItemCodeConvertItemNameConfiger.SavePath);
                }
                else
                {
                    this.ItemCodeHoverDocument.Text = string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_FileNotExist"), AppSetting.Instance.EditConfig.ItemCodeConvertItemNameConfiger.SavePath);
                }
            }
            catch (System.Exception ex)
            {
                AppCore.ShowMsg(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_ReadCodeIntelliSenseConfigError"), ex.Message), true); ;
            }
        }

        /// <summary>
        /// 保存代码智能提示
        /// </summary>
        [Command]
        public async void OnSaveItemCodeHoverXml()
        {
            if (string.IsNullOrEmpty(this.ItemCodeHoverDocument.Text))
            {
                AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_ConfigFileCannotBeEmpty"));
                return;
            }
            try
            {
                await System.IO.File.WriteAllTextAsync(AppSetting.Instance.EditConfig.ItemCodeConvertItemNameConfiger.SavePath, this.ItemCodeHoverDocument.Text);
                AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_SaveSuccess"));
                HotReloadItemCodeHoverXml();//重载

                _ = Task.Run(ServiceCloud.Instance.UploadStoreListDatas);
            }
            catch (System.Exception ex)
            {
                AppCore.ShowMsg(ex.Message, true);
            }
        }

        /// <summary>
        /// 重载代码智能提示
        /// </summary>
        [Command]
        public void HotReloadItemCodeHoverXml()
        {
            if (AppSetting.Instance.EditConfig.ItemCodeConvertItemNameConfiger.XmlToModel(true))
            {
                LoadItemCodeHoverXml();
                AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_ReloadSuccess"));
            }
        }

        [Command]
        public void OpenItemCodeHoverXml()
        {
            try
            {
                if (System.IO.File.Exists(AppSetting.Instance.EditConfig.ItemCodeConvertItemNameConfiger.SavePath))
                {
                    Utools.FileHelper.OpenFolderAndSelectFile(AppSetting.Instance.EditConfig.ItemCodeConvertItemNameConfiger.SavePath);
                }
                else
                {
                    AppCore.ShowMsg(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_FileNotExist"), AppSetting.Instance.EditConfig.ItemCodeConvertItemNameConfiger.SavePath), true);
                }
            }
            catch (System.Exception ex)
            {
                AppCore.ShowMsg(ex.Message, true);
            }
        }

        #endregion ItemCodeHoverConfig

        #region Game

        /// <summary>
        /// 浏览游戏客户端目录
        /// </summary>
        [Command]
        public void OnSelectGameClientPath()
        {
            var dialog = new CommonOpenFileDialog
            {
                IsFolderPicker = true,
                Title = AppSetting.Instance.GetIlogger().GetStr("Title_SelectFolder")
            };
            CommonFileDialogResult result = dialog.ShowDialog(App.Current.MainWindow);
            if (result == CommonFileDialogResult.Ok)
            {
                if (!System.IO.File.Exists(System.IO.Path.Combine(dialog.FileName, "dnf.exe")))
                {
                    AppCore.ShowMsg(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_DnfExeNotExist"), dialog.FileName), true);
                    AppSetting.Instance.GameOptions.GameClientPath = string.Empty;
                    return;
                }
                AppSetting.Instance.GameOptions.GameClientPath = dialog.FileName;
            }
        }

        /// <summary>
        /// 生成配套的公钥
        /// </summary>
        [Command]
        public async void OnOnWritePublicPem()
        {
            try
            {
                AppSetting.Instance.GameOptions.GameServerOptions.PemPrivateKey = lang.privatekey_pem;
                string savePath = System.IO.Path.Combine(AppSetting.AppBasePath, "pemKey\\publickey.pem");
                Utools.FileHelper.CheckDir(System.IO.Path.GetDirectoryName(savePath));
                await System.IO.File.WriteAllTextAsync(savePath, lang.publickey_pem);
                AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_ServicePublicKeyGenerateSuccess"));
                Utools.FileHelper.OpenFolderAndSelectFile(savePath);
            }
            catch (System.Exception)
            {
                throw;
            }
        }

        #endregion Game

        internal bool AllowShowLuaMess = true;

        //切换语言
        [Command]
        public async void OnLangTypeChanged()
        {
            if (TreeSelectedItem.Key == null || TreeSelectedItem.Key != AppSetting.Instance.GetIlogger()?.GetStr("ViewGlobalOptions_TreeMenu_Common")) return;
            await LangHelper.SwitchLang(AppSetting.Instance.CurrentLang);
            if (System.IO.File.Exists(AppSetting.LayoutSavePath))
            {
                try
                {
                    System.IO.File.Delete(AppSetting.LayoutSavePath);
                }
                catch (Exception)
                {
                }
            }
            if (AllowShowLuaMess)
            {
                MessageBox.Show(App.Current.MainWindow, "切换语言后建议重新启动：pvfUtility\r\n언어 전환 후 재시작 권장: pvfUtility\r\nA restart is recommended after switching languages: pvfUtility");
            }
        }

        public void Dispose()
        {
            TreeMenu = null;
            SelectedItemData = null;
            ScriptFileContentFormattingDocument = null;
        }
    }

    public class SettingMenuItem
    {
        private ObservableConcurrentDictionaryEx<string, SettingMenuItem> _Children;

        public ObservableConcurrentDictionaryEx<string, SettingMenuItem> Children
        {
            get
            {
                if (_Children == null)
                {
                    _Children = new ObservableConcurrentDictionaryEx<string, SettingMenuItem>();
                }
                return _Children;
            }
            set
            {
                _Children = value;
            }
        }

        public DataTemplate? Data { get; set; }

        /// <summary>
        /// 有子节点
        /// </summary>
        /// <returns></returns>
        public bool HaveChildren()
        {
            if (_Children == null) return false;
            return _Children.Any();
        }

        /// <summary>
        /// 父节点名称
        /// </summary>
        public string Parname { get; set; }
    }
}
