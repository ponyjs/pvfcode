using Microsoft.IdentityModel.Tokens;
using PvfCode.Dot.Desktop;
using PvfCodeApi.Models;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Reflection;
using System.Security.Claims;
using System.Text;

namespace PvfCodeApi.JWTAuthManagement
{
    /// <summary>
    /// https://blog.csdn.net/qq_44965678/article/details/122240128
    /// </summary>
    public class TokenHelper
    {
        private readonly IConfiguration _configuration;
        private readonly JwtSecurityTokenHandler _jwtSecurityTokenHandler;

        public TokenHelper(IConfiguration configuration, JwtSecurityTokenHandler jwtSecurityTokenHandler)
        {
            _configuration = configuration;
            _jwtSecurityTokenHandler = jwtSecurityTokenHandler;
        }

        /// <summary>
        /// 创建加密JwtToken
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        public string CreateJwtToken(LoginResultDto user)
        {
            var claimList = this.CreateClaimList(user);
            //  从 appsettings.json 中读取SecretKey
            var secretKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JWT:SecretKey"]));
            // 从 appsettings.json 中读取Expires

            //  选择加密算法
            var algorithm = SecurityAlgorithms.HmacSha256;
            // 生成Credentials
            var signingCredentials = new SigningCredentials(secretKey, algorithm);
            JwtSecurityToken jwtSecurityToken = new JwtSecurityToken(
              _configuration["JWT:Issuer"],     //Issuer
               _configuration["JWT:Audience"],   //Audience
               claims: claimList,
               DateTime.Now,                    //notBefore
               DateTime.Now.AddHours(Convert.ToInt32(_configuration["JWT:Expires"])),   //expires
               signingCredentials               //Credentials
               );
            string jwtToken = _jwtSecurityTokenHandler.WriteToken(jwtSecurityToken);
            return jwtToken;
        }

        public LoginResultDto GetToken(string Token)
        {
            var b = _jwtSecurityTokenHandler.ReadJwtToken(Token);

            return Utools.ObjectConversion.JsonToObject<LoginResultDto>(b.Claims.ToArray()[0].Value);
        }

        /// <summary>
        /// 创建包含用户信息的CalimList
        /// </summary>
        /// <param name="authUser"></param>
        /// <returns></returns>
        private List<Claim> CreateClaimList(LoginResultDto authUser)
        {
            List<Claim> claimList = new List<Claim>();
            claimList.Add(new Claim("MasterModel", Utools.ObjectConversion.ToJson(authUser)));

            if (authUser.IsAdmin)
            {
                claimList.Add(new Claim(ClaimTypes.Role, "Admin"));
            }
            return claimList;
        }
    }
}