using HL.Interfaces;
using ICSharpCode.AvalonEdit.Highlighting;
using PvfCode.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Media;

namespace PvfCode
{
    /// <summary>
    /// Theme切换功能
    /// </summary>
    public class ThemeSwitcher : ModelBase
    {
        private static ThemeSwitcher _Instance;

        public static ThemeSwitcher Instance
        {
            get
            {
                if (_Instance == null) _Instance = new ThemeSwitcher();
                return _Instance;
            }
        }

        private readonly Dictionary<ThemeType, ResourceDictionary> ThemeDic;

        public ThemeType SettingSelectedTheme
        {
            get
            {
                return AppSetting.Instance.NowThemeType;
            }
            set
            {
                AppSetting.Instance.NowThemeType = value;
                this.DoNotify(nameof(SettingSelectedTheme));
                AppCore.ViewModelBase.BarsVm.OnThemeChanged(value);
            }
        }

        public ThemeSwitcher()
        {
            ThemeDic = new Dictionary<ThemeType, ResourceDictionary>();
            ThemeDic.Add(ThemeType.VS2019Blue, GetThemeResourceDictionary(ThemeType.VS2019Blue));
            ThemeDic.Add(ThemeType.VS2019Dark, GetThemeResourceDictionary(ThemeType.VS2019Dark));
            ThemeDic.Add(ThemeType.VS2019Light, GetThemeResourceDictionary(ThemeType.VS2019Light));
        }

        /// <summary>
        /// 切换PvfCode自己定义的主题颜色
        /// </summary>
        /// <param name="theme"></param>
        public void SwitchTheme(ThemeType theme)
        {
            //Application.Current.Resources.MergedDictionaries[0] = ThemeDic[theme];
            Application.Current.Resources.MergedDictionaries[0] = GetThemeResourceDictionary(theme);

            //设定编辑器语法主题
            var hlManager = GetService<IThemedHighlightingManager>();
            switch (theme)
            {
                case ThemeType.VS2019Blue:
                    hlManager.SetCurrentTheme("Light");
                    break;

                case ThemeType.VS2019Dark:
                    hlManager.SetCurrentTheme("VS2019_Dark");
                    break;

                case ThemeType.VS2019Light:
                    hlManager.SetCurrentTheme("Light");
                    break;
            }
            UpdateTextEditorColorOptions();
            PvfCodeThemeChangedEvent?.Invoke();

            //重新定义编辑器语法
        }

        /// <summary>
        /// 为所有已打开的文本编辑器执行主题颜色更改
        /// </summary>
        public void PvfCodeThemeChangedEventInvoke()
        {
            PvfCodeThemeChangedEvent?.Invoke();
        }

        public ResourceDictionary GetThemeResourceDictionary(ThemeType theme)
        {
            Uri uri = null;

            switch (theme)
            {
                case ThemeType.VS2019Blue:
                    uri =
                        new Uri(
                            "/Themes/Vs2019Blue.xaml",
                            UriKind.RelativeOrAbsolute);

                    break;

                case ThemeType.VS2019Dark:
                    uri =
                         new Uri(
                            "/Themes/Vs2019Dark.xaml",
                            UriKind.RelativeOrAbsolute);
                    break;

                case ThemeType.VS2019Light:
                    uri =
                      new Uri(
                            "/Themes/Vs2019Light.xaml",
                            UriKind.RelativeOrAbsolute);
                    break;
            }
            return Application.LoadComponent(uri) as ResourceDictionary;
        }

        /// <summary>
        /// Gets an instance of the service container and retrieves the requested service coponent.
        /// </summary>
        /// <typeparam name="TServiceContract"></typeparam>
        /// <returns></returns>
        public TServiceContract GetService<TServiceContract>() where TServiceContract : class
        {
            return ServiceLocator.ServiceContainer.Instance.GetService<TServiceContract>();
        }

        public delegate void PvfCodeThemeChanged();

        /// <summary>
        /// 通知编辑器主题已改变 重新定义高亮
        /// </summary>
        public event PvfCodeThemeChanged PvfCodeThemeChangedEvent;

        /// <summary>
        /// 获取高亮
        /// </summary>
        /// <returns></returns>
        public ICSharpCode.AvalonEdit.Highlighting.IHighlightingDefinition GetHighlightingDefinition(PvfFileType fileType)
        {
            var hi = this.GetService<IThemedHighlightingManager>();
            ICSharpCode.AvalonEdit.Highlighting.IHighlightingDefinition re = null;
            switch (fileType)
            {
                //case Models.Pvf.Enums.PvfFileType.ani:
                //    break;

                case PvfFileType.nut:
                    re = hi.GetDefinition("Squirrel");
                    break;

                case PvfFileType.str:
                    re = hi.GetDefinition("Kor");
                    break;

                case PvfFileType.lst:
                    re = hi.GetDefinition("Lst");
                    break;

                case PvfFileType.bin:
                    re = hi.GetDefinition("StringTable");

                    break;

                default:
                    re = hi.GetDefinition("Script");

                    break;
            }

            return re;
        }

        public ICSharpCode.AvalonEdit.Highlighting.IHighlightingDefinition GetHighlightingDefinition(string name)
        {
            var hi = this.GetService<IThemedHighlightingManager>();
            return hi.GetDefinition(name);
        }

        /// <summary>
        /// 更新文本编辑器 颜色选项
        /// </summary>
        public void UpdateTextEditorColorOptions()
        {
            Action<IHighlightingDefinition> act = hig =>
            {
                foreach (var item in hig.NamedHighlightingColors)
                {
                    switch (item.Name)
                    {
                        case "Header":
                            item.Foreground = new SimpleHighlightingBrush(AppSetting.Instance.EditConfig.NowEditorHighlightingColorOption.Header);
                            break;

                        case "Section":
                            item.Foreground = new SimpleHighlightingBrush(AppSetting.Instance.EditConfig.NowEditorHighlightingColorOption.Section);
                            break;

                        case "SectionEnd":
                            item.Foreground = new SimpleHighlightingBrush(AppSetting.Instance.EditConfig.NowEditorHighlightingColorOption.Section);
                            break;

                        case "Comment":
                            item.Foreground = new SimpleHighlightingBrush(AppSetting.Instance.EditConfig.NowEditorHighlightingColorOption.Comment);
                            break;

                        case "Keywords":
                            item.Foreground = new SimpleHighlightingBrush(AppSetting.Instance.EditConfig.NowEditorHighlightingColorOption.Keywords);
                            break;

                        case "Curlybraces":
                            item.Foreground = new SimpleHighlightingBrush(AppSetting.Instance.EditConfig.NowEditorHighlightingColorOption.Curlybraces);
                            break;

                        case "Digits":
                            item.Foreground = new SimpleHighlightingBrush(AppSetting.Instance.EditConfig.NowEditorHighlightingColorOption.Digits);
                            break;

                        case "FilePath":
                            item.Foreground = new SimpleHighlightingBrush(AppSetting.Instance.EditConfig.NowEditorHighlightingColorOption.FilePath);
                            break;

                        case "GGenObject":
                            item.Foreground = new SimpleHighlightingBrush(AppSetting.Instance.EditConfig.NowEditorHighlightingColorOption.GGenObject);
                            break;

                        case "Keywords2":
                            item.Foreground = new SimpleHighlightingBrush(AppSetting.Instance.EditConfig.NowEditorHighlightingColorOption.Keywords2);
                            break;

                        case "MethodCall":
                            item.Foreground = new SimpleHighlightingBrush(AppSetting.Instance.EditConfig.NowEditorHighlightingColorOption.MethodCall);
                            break;

                        case "String":
                            item.Foreground = new SimpleHighlightingBrush(AppSetting.Instance.EditConfig.NowEditorHighlightingColorOption.String);
                            break;

                        case "Punctuation":
                            item.Foreground = new SimpleHighlightingBrush(AppSetting.Instance.EditConfig.NowEditorHighlightingColorOption.Punctuation);
                            break;

                        case "KorStringMarkSymbol":
                            item.Foreground = new SimpleHighlightingBrush(AppSetting.Instance.EditConfig.NowEditorHighlightingColorOption.KorStringMarkSymbol);
                            break;

                        case "KorName":
                            item.Foreground = new SimpleHighlightingBrush(AppSetting.Instance.EditConfig.NowEditorHighlightingColorOption.KorName);
                            break;

                        case "KorColon":
                            item.Foreground = new SimpleHighlightingBrush(AppSetting.Instance.EditConfig.NowEditorHighlightingColorOption.KorColon);

                            break;

                        case "KorStrIndex":
                            item.Foreground = new SimpleHighlightingBrush(AppSetting.Instance.EditConfig.NowEditorHighlightingColorOption.KorStrIndex);

                            break;

                        case "KorStrValue":
                            item.Foreground = new SimpleHighlightingBrush(AppSetting.Instance.EditConfig.NowEditorHighlightingColorOption.KorStrValue);

                            break;

                        case "KorStrAngleBrackets":
                            item.Foreground = new SimpleHighlightingBrush(AppSetting.Instance.EditConfig.NowEditorHighlightingColorOption.KorStrAngleBrackets);

                            break;

                        default:
                            break;
                    }
                }
            };

            var hi = this.GetService<IThemedHighlightingManager>();

            var re = hi.GetDefinition("Script");
            act.Invoke(re);
            re = hi.GetDefinition("Squirrel");
            act.Invoke(re);
            re = hi.GetDefinition("Kor");
            act.Invoke(re);

            re = hi.GetDefinition("Lst");
            act.Invoke(re);
        }
    }
}