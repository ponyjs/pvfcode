using AutoMapper;
using Microsoft.AspNetCore.Mvc;

using PvfCodeApi.Services;

namespace PvfCodeApi.Controllers
{
    /// <summary>
    /// 桌面程序调用
    /// </summary>
    public class DesktopPvfUtilityController : ControllerViewBase
    {
        private readonly IConfiguration _configuration;
        private readonly ServiceDesktop Service;
        private readonly IMapper Mapper;

        public DesktopPvfUtilityController(IConfiguration configuration, ServiceDesktop serviceDesktop, IMapper mapper)
        {
            this.Mapper = mapper;
            this.Service = serviceDesktop;
            this._configuration = configuration;
        }

        /// <summary>
        /// 首页
        /// </summary>
        /// <returns></returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// 更新日志
        /// </summary>
        /// <returns></returns>
        [Route("/Updates")]
        public IActionResult Updates()
        {
            ViewData["downUrl"] = _configuration["AutoUpdate:NewDownLoadUrl"];
            ViewData["Version"] = _configuration["AutoUpdate:NewVersion"];
            return View();
        }

        /// <summary>
        /// 客户端首页
        /// </summary>
        /// <returns></returns>
        [Route("/DesktopIndex")]
        public async Task<IActionResult> DesktopIndex(string? defaultTheme = null, string? mac = null)
        {
            ViewData["defaultTheme"] = defaultTheme;
            //获取广告位信息

            var adInfo = await new ServiceDesktop(this.Mapper).GetAdvertList();

            var sear2 = new ServiceDesktop(this.Mapper);
            var ser2 = await sear2.GetTodayAccessCount(DateTime.Now.Date);
            if (!ser2.IsError)
            {
                ViewData["todayAccessCount"] = ser2.Data;
            }
            else
            {
                ViewData["todayAccessCount"] = -1;
            }
            var ser3 = await sear2.GetTodayAccessCount(DateTime.Now.Date.AddDays(-1));
            if (!ser3.IsError)
            {
                ViewData["yesterdayAccessCount"] = ser3.Data;
            }
            else
            {
                ViewData["yesterdayAccessCount"] = -1;
            }
            ViewData["DownUrl"] = _configuration["AutoUpdate:DownloadUrl"];
            ViewData["UpdateTitle"] =  _configuration["AutoUpdate:UpdateTitle"];
            await new ServiceDesktop(this.Mapper).AddPvfUtilityDeskTopAccessRecord(this.HttpContext.ToIP(), mac, this.UserId);

            return View(adInfo.Data);
        }
    }
}