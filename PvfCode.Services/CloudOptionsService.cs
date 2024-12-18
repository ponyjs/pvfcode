using DevExpress.Mvvm.Native;
using Utools;

namespace PvfCode
{
    /// <summary>
    /// 云端配置项
    /// </summary>
    public class CloudOptionsService
    {
        private const string pwd = "sgdf1g1sdf4353466()__(*)";
        private static CloudOptionsService _Instance;

        private const string GiteeCloudOptionsUrl = "https://icshare.gitee.io/pvf-utility/Cloud/CloudOptions.db";

        public static CloudOptionsService Instance
        {
            get
            {
                if (_Instance == null)
                {
                    _Instance = new CloudOptionsService();
                }
                return _Instance;
            }
        }

        private static CloudOptions _Options;

        public static CloudOptions Options
        {
            get
            {
                if (_Options == null)
                {
                    _Options = new CloudOptions();
                    _Options.InitDefault();
                }
                return _Options;
            }
        }

        //GITEE审核尚未通过 暂时先使用域名 后续通过后再使用
        public async Task<bool> Init()
        {
            try
            {
                _Options = new CloudOptions();
                _Options.InitDefault();
                return true;
                using (var httpClient = new HttpClient())
                {
                    var text = await httpClient.GetStringAsync(GiteeCloudOptionsUrl);
                    if (!string.IsNullOrEmpty(text))
                    {
                        var json = Utools.StrHelper.TextDecrypt(text, pwd);
                        var opt = Utools.ObjectConversion.JsonToObject<CloudOptions>(json);
                        if (opt != null && string.IsNullOrEmpty(opt.ApiUrl))
                        {
                            _Options = opt;
                            return true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //Options = new CloudOptions();
                //Options.InitDefault();
                AppSetting.Instance.GetIlogger()?.ErrorUploadDialog(ex, "获取云端配置项失败 该异常不影响程序正常使用 可忽略");
            }
            return false;
        }

        public string GetNewTxt()
        {
            var options = new CloudOptions();
            options.InitDefault();
            return Utools.StrHelper.TextEncrypt(options.ToJson(), pwd);
        }
    }

    /// <summary>
    /// 云端配置项 JSON
    /// </summary>
    public class CloudOptions
    {
        /// <summary>
        /// 首页地址
        /// </summary>
        public string DocumentIndexUrl { get; set; }

        public string LogServerUrl { get; set; }

        public string ApiUrl { get; set; }
        public string Log_API_KEY_HERE { get; set; }

        public void InitDefault()
        {
            DocumentIndexUrl = "http://api.pvfcode.cn/DesktopIndex";
            LogServerUrl = "http://log.pvfcode.cn";
            ApiUrl = "http://api.pvfcode.cn/Api/Desktop/";
            Log_API_KEY_HERE = "7h7JLbKGJr8nfviTOirpFz9EjpPuYIBUs1a3HBoU";
        }
    }
}