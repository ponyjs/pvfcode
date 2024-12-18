using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using PvfCode.Dot.Desktop;
using PvfCodeApi.Models.Options;
using PvfCodeApi.Services.DrivePan;
using System.Configuration;

namespace PvfCodeApi.Controllers
{
    [ApiController]
    public class ApiUploadController : Controller
    {
        private readonly IConfiguration _configuration;

        public ApiUploadController(IConfiguration configuration)
        {
            this._configuration = configuration;
        }

        [Route(nameof(CheckAutoUpdater))]//检查GMGui客户端更新
        public string CheckAutoUpdater()
        {
            var section = _configuration.GetSection("AutoUpdate");
            var gmGuiAutoUpdate = new AutoUpdaterConfig();
            _configuration.GetSection("AutoUpdate").Bind(gmGuiAutoUpdate);
            var str = JsonConvert.SerializeObject(gmGuiAutoUpdate);
            return str;
        }

        [Route("/UpdatepvfUtility")]
        public async Task<IActionResult> GetUrl()
        {
            DrivePanParsingBase drivePanParsingBase = null;
            var setting = _configuration.GetSection("AutoUpdate").Get<AutoUpdateOptions>();
            switch (setting.DriveType)
            {
                case Models.DrivePan.Enums.DriveType._123网盘:
                    return Content("不支持的更新方式");

                case Models.DrivePan.Enums.DriveType.分秒帧:
                    return Content("不支持的更新方式");

                case Models.DrivePan.Enums.DriveType.FlowUs:
                    drivePanParsingBase = new Services.DrivePan.DrivePanParsing_FlowUs();
                    break;
            }

            var result = await drivePanParsingBase.Parsing(setting.UpdateUrl);
            if (result.ErrorId != 0)
            {
                return Content(((int)result.ErrorId).ToString() + "----" + result.Msg);
            }
            return Redirect(result.Data.DownLoadUrl);
        }
    }
}