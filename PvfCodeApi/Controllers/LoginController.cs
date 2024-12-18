using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PvfCode.Dot;
using PvfCode.Dot.Desktop;
using PvfCodeApi.JWTAuthManagement;
using PvfCodeApi.Services;

namespace PvfCodeApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly ServiceAccount Service;

        public LoginController(ServiceAccount serviceAccount)
        {
            Service = serviceAccount;
        }

        [HttpPost(nameof(Login))]
        public async Task<ResultData<LoginResultDto>> Login(LoginAccountRes dto)
        {
            var status = Service.CreateTables();
            if (true)
            {
            }
            var re = await Service.Login(dto, this.Request.GetBaseUri());
            if (re.IsError)
            {
                return re;
            }

            //re.Data.TokenData = jwt.CreateToken(re.Data.UserId, re.Data.UserName, "user");
            return re;
        }

        [HttpPost(nameof(Registered))]
        public async Task<ResultData> Registered(RegIsteredAccountRes res)
        {
            return await Service.Registered(res);
        }

        [HttpPost("Delete")]
        [Authorize]
        public async Task<IActionResult> Delete(string s)
        {
            return Content(s);
        }
    }
}