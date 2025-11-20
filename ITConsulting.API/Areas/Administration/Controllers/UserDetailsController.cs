using ITConsulting.API.Controllers;
using ITConsulting.API.Data;
using ITConsulting.Framework;
using ITConsulting.Models.Input;
using ITConsulting.Service.Interfaces.Administration;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Newtonsoft.Json.Linq;
using static ITConsulting.Framework.AuthAPIController;

namespace ITConsulting.API.Areas.Administration.Controllers
{
    [Produces(AuthAPIController.InputType.ApplicationJson)]
    [ApiController]
    [Route(Property.APIController)]
    //[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    //[ApiExplorerSettings(GroupName = SwaggerModuleDoc.OfficeAIBotAdministration)]

    public class UserDetailsController(IUserDetailsService service) : BaseController
    {
        #region Properties  
        private readonly MyBaseController myBase = new();
        #endregion Properties


        [HttpPost]
        [ActionName(APIActionName.UserDetails.SaveandUpdateUserdetailsAsync)]
        public async Task<IActionResult> SaveandUpdateUserdetailsAsync([FromForm]UserDetailDTO userDetailDTO)
        {
            return ApiResultArgs(await service.SaveandUpdateUserDetails(userDetailDTO));
        }
    }
}
