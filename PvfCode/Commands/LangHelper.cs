using DevExpress.Utils.About;
using DevExpress.Xpf.Core;
using DevExpress.Xpf.Core.FilteringUI;
using DevExpress.Xpf.Docking.ThemeKeys;
using DevExpress.Xpf.Editors.Helpers;
using PvfCode.Dot;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Markup;
using System.Xml;

namespace PvfCode
{
    internal class LangHelper
    {
        private const string ChXaml = "/Styles/Luanguage-zh-CN.xaml";
        private const string KrUrl = "https://icshare.gitee.io/pvf-utility/Langs/lang-ko-KR.xml";

        private const string LangVersionUrl = "https://icshare.gitee.io/pvf-utility/Langs/langVersion.xaml";

        //切换语言
        public static async Task SwitchLang(LangType lang)
        {
         
            var res = await GetLangResource(lang);

            Application.Current.Resources.MergedDictionaries[1] = res;
        }

        //获取语言资源文件
        public static async Task<ResourceDictionary> GetLangResource(LangType lang)
        {
            ResultData<string> langFile = new ResultData<string>();
            switch (lang)
            {
                case LangType.中文简体:
                    return Application.LoadComponent(new Uri(ChXaml, UriKind.RelativeOrAbsolute)) as ResourceDictionary;

                default:
                    langFile = await GetLangXmlFilePath(lang);
                    break;
            }

            if (langFile.IsError)
            {
                MessageBox.Show(langFile.Msg);
                return Application.LoadComponent(new Uri(ChXaml, UriKind.RelativeOrAbsolute)) as ResourceDictionary;
            }
            else
            {
                try
                {
                    var res = (ResourceDictionary)XamlReader.Load(System.IO.File.Open(langFile.Data, System.IO.FileMode.Open));
                    return res as ResourceDictionary;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("语言包加载出错 已设定为默认的简体中文 Language pack loading error has been set to the default Simplified Chinese \r\nError：" + ex.Message);
                    return Application.LoadComponent(new Uri(ChXaml, UriKind.RelativeOrAbsolute)) as ResourceDictionary;
                }
            }
        }

        private static async Task<ResultData<string>> GetLangXmlFilePath(LangType lang)
        {
            ResultData<string> re = new ResultData<string>();
            Utools.FileHelper.CheckDir(System.IO.Path.Combine(AppSetting.AppBasePath, "Lang"));
            switch (lang)
            {
                case LangType.中文繁体:
                    var src = Application.LoadComponent(new Uri(ChXaml, UriKind.RelativeOrAbsolute)) as ResourceDictionary;
                    re.Data = System.IO.Path.Combine(AppSetting.AppBasePath, "Lang\\lang-zh-TW.xml");
                    //繁体中文直接使用简体中文翻译
                    using (var xml = XmlWriter.Create(re.Data))
                    {
                        var dsm = new XamlDesignerSerializationManager(xml);
                        dsm.XamlWriterMode = XamlWriterMode.Value;
                        System.Windows.Markup.XamlWriter.Save(src, dsm);
                    }
                    //然后再翻译一次
                    System.IO.File.WriteAllText(re.Data, Utools.ChineseHelper.ToTraditional(System.IO.File.ReadAllText(re.Data)));
                    break;

                case LangType.Korean:
                    re.Data = System.IO.Path.Combine(AppSetting.AppBasePath, "Lang\\lang-ko-KR.xml");
                    try
                    {
                        //由于链接失效 不下载
                        //using (HttpClient http = new HttpClient())
                        //{
                        //    System.IO.File.WriteAllText(re.Data, await http.GetStringAsync(KrUrl));
                        //}
                    }
                    catch (Exception ex)
                    {
                        re.Msg = "한국어 언어 팩 리소스 파일 다운로드 실패 Error:\r\n" + ex.Message;
                    }

                    break;
            }
            if (!System.IO.File.Exists(re.Data))
            {
                //如果文件不存在则从服务器下载
                re.Msg = $"区域语言设置失败 找不到文件：{re.Data}\r\n\r\nRegional language setting failed File not found:{re.Data}";
            }

            return re;
        }

        /// <summary>
        /// 更新当前使用的语言包
        /// </summary>
        /// <returns></returns>
        public static async Task<bool> UpdateLang()
        {
            if (AppSetting.Instance.CurrentLang == LangType.中文简体) return false;

            string version = await GetLangVerstion();
            if (string.IsNullOrEmpty(version))
            {
                return false;
            }
            if (version == AppSetting.Instance.LangVersion) return false;
            AppSetting.Instance.LangVersion = version;
          await  SwitchLang(AppSetting.Instance.CurrentLang);

            return true;
        }

        private static async Task<string> GetLangVerstion()
        {
            using (HttpClient http = new HttpClient())
            {
                return await http.GetStringAsync(LangVersionUrl);
            }
        }
    }
}