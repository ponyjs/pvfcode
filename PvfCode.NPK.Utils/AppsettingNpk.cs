using DevExpress.Mvvm;
using PvfCode.NPK.Utils.Options;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace PvfCode.NPK.Utils
{
    public class AppsettingNpk : ViewModelBase
    {
        public static string ConfigPwd = "!#$%&*345sd((qsdV2sd1513234621SDFSD";

        /// <summary>
        /// 保存路径
        /// </summary>
        private static string SettingSavePath
        {
            get
            {
                var path = System.IO.Path.Combine(AppBasePath, "AppConfig.bin");
                Utools.FileHelper.CheckDir(System.IO.Path.GetDirectoryName(path));
                return path;
            }
        }

        /// <summary>
        /// 应用程序配置项根目录
        /// </summary>
        public static string AppBasePath
        {
            get
            {
                var appPath = System.IO.Path.Combine(AppContext.BaseDirectory, "Options");
                Utools.FileHelper.CheckDir(appPath);
                return appPath;
            }
        }

        private static AppsettingNpk _Instance;

        public static AppsettingNpk Instance
        {
            get
            {
                if (_Instance == null)
                {
                    _Instance = ReadSetting();
                }

                return _Instance;
            }
            set
            {
                _Instance = value;
            }
        }

        public string AppName { get; set; } = "NpkStudio";
        private CanvasOptions _CanvasOptions;

        /// <summary>
        /// 画布设置
        /// </summary>
        public CanvasOptions CanvasOptions
        {
            get
            {
                if (_CanvasOptions == null)
                {
                    _CanvasOptions = new CanvasOptions();
                }
                return _CanvasOptions;
            }
            set
            {
                _CanvasOptions = value;
                this.RaisePropertyChanged(nameof(CanvasOptions));
            }
        }

        /// <summary>
        /// 读取配置项
        /// </summary>
        private static AppsettingNpk ReadSetting()
        {
            try
            {
                if (File.Exists(SettingSavePath))
                {
                    var text = File.ReadAllText(SettingSavePath);
                    if (string.IsNullOrEmpty(text))
                    {
                        return new AppsettingNpk();
                    }
                    text = Utools.StrHelper.TextDecrypt(text, ConfigPwd);
                    return Utools.ObjectConversion.JsonToObject<AppsettingNpk>(text);
                }
                else
                {
                    return new AppsettingNpk();
                }
            }
            catch (Exception ex)
            {
                if (File.Exists(SettingSavePath))
                {
                    string? dirName = Path.GetDirectoryName(SettingSavePath);
                    int i = 0;
                    string newFileName = Path.Combine(dirName, $"AppConfig({i}).bin");
                    while (File.Exists(newFileName))
                    {
                        i++;
                        newFileName = Path.Combine(dirName, $"AppConfig({i}).bin");
                    }
                    try
                    {
                        System.IO.File.Copy(SettingSavePath, newFileName, true);
                    }
                    catch (Exception)
                    {
                    }
                    string msg = $"配置文件加载时发生错误：{ex.Message}\r\n\r\n已为您将配置文件备份到：{newFileName}\r\n\r\n请发送给作者分析修复";
                    MessageBox.Show(msg, "错误", button: MessageBoxButton.OK, icon: MessageBoxImage.Error);
                }

                return new AppsettingNpk();
            }
        }
    }
}