using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using PvfCode.Dot.Desktop;
using System.Security.Claims;

namespace PvfCodeApi.Controllers
{
    [Route("[controller]")]
    public class ApiControllerBase : ControllerBase
    {
        public int UserId
        {
            get
            {
                var value = HttpContext.AuthenticateAsync()?.Result?.Principal?.Claims?.FirstOrDefault(t => t.Type.Equals("MasterModel"))?.Value;
                if (value != null)
                {
                    var model = Utools.ObjectConversion.JsonToObject<LoginResultDto>(value);
                    return model.UserId;
                }

                return -1;
            }
        }

        public bool IsLogin
        {
            get
            {
                return User?.Identity?.IsAuthenticated == true;
            }
        }
    }

    public class ControllerViewBase : Controller
    {
        public int UserId
        {
            get
            {
                var value = HttpContext.AuthenticateAsync()?.Result?.Principal?.Claims?.FirstOrDefault(t => t.Type.Equals("MasterModel"))?.Value;
                if (value != null)
                {
                    var model = Utools.ObjectConversion.JsonToObject<LoginResultDto>(value);
                    return model.UserId;
                }

                return -1;
            }
        }

        public bool IsLogin
        {
            get
            {
                return User?.Identity?.IsAuthenticated == true;
            }
        }
    }
}