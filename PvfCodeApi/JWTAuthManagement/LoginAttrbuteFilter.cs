using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Filters;
using PvfCodeApi.Models;
using System.IdentityModel.Tokens.Jwt;

namespace PvfCodeApi.JWTAuthManagement
{
    public class LoginAttrbuteFilter : IAuthorizationFilter
    {
        public JwtSecurityTokenHandler _jwtSecurityTokenHandler;
        private readonly TokenHelper _tokenHelper;

        public LoginAttrbuteFilter(JwtSecurityTokenHandler jwtSecurityTokenHandler, TokenHelper tokenHelper)
        {
            _jwtSecurityTokenHandler = jwtSecurityTokenHandler;
            _tokenHelper = tokenHelper;
        }

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var heads = context.HttpContext.Request.Headers["Authorization"];

            var a = _tokenHelper.GetToken(heads);

            throw new NotImplementedException();
        }
    }
}