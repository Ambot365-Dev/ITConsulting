using ITConsulting.API.Data;
using ITConsulting.Framework.Helper;
using ITConsulting.Models;
using ITConsulting.Models.Input;
using ITConsulting.Service.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ITConsulting.Framework;

namespace ITConsulting.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserAuthenticationController(IAuthenticateService userAuthenticate, IOptions<JWTSetting> options) : BaseController
    {
        private readonly JWTSetting? authentication = options?.Value;
        private readonly MyBaseController myBase = new();
        private ResultArgs resultArgs = new();

        [HttpPost]
        [ActionName(APIActionName.Login.userAuthenticateAPIAsync)]
        public async Task<IActionResult> UserAuthenticateAPIAsync([FromBody] UserCredential user)
        {
            try
            {
                // Ensure JWT settings are available before using
                if (authentication == null || string.IsNullOrWhiteSpace(authentication.SecurityKey))
                {
                    return StatusCode(500, new { message = "JWT configuration is missing or invalid." });
                }

                resultArgs = await userAuthenticate.AuthenticateUserAPIAsync(user);

                if (resultArgs.ResultData == null || resultArgs.StatusCode != 200)
                {
                    return Unauthorized(resultArgs);
                }

                var tokenhandler = new JwtSecurityTokenHandler();
                var tokenkey = Encoding.UTF8.GetBytes(authentication.SecurityKey);

                UserDetailDTO objLoginResult = new();
                objLoginResult = (UserDetailDTO)resultArgs.ResultData;

                var tokenDescriptor = new SecurityTokenDescriptor
                {
                    Subject = new ClaimsIdentity(new List<Claim>
                    {
                        new(ClaimTypes.Name, CommonMethods.EncryptValue(objLoginResult?.User_name)),
                        new(ClaimTypes.Role, CommonMethods.EncryptValue(objLoginResult?.User_id.ToString()))
                    }),
                    Expires = DateTime.Now.AddDays(1),
                    SigningCredentials = new SigningCredentials(
                        new SymmetricSecurityKey(tokenkey),
                        SecurityAlgorithms.HmacSha256)
                };

                var token = tokenhandler.CreateToken(tokenDescriptor);
                string finaltoken = tokenhandler.WriteToken(token);
                objLoginResult.Token = finaltoken;
                resultArgs.ResultData = objLoginResult;
            }
            catch (Exception ex)
            {
                new ErrorLog().WriteLog(ex);
                return StatusCode(500, new { message = "An error occurred.", details = ex.Message });
            }

            //return myBase.ApiResultArgs(resultArgs);
            return ApiResultArgs(resultArgs);
        }
    }
}
