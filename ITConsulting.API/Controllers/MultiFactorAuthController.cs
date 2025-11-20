using ITConsulting.Framework.Helper;
using ITConsulting.Framework;
using ITConsulting.Service.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static ITConsulting.Framework.AuthAPIController;
using ITConsulting.Models.Input;

namespace ITConsulting.API.Controllers
{
    [Produces(InputType.ApplicationJson)]
    [ApiController]
    [Route(Property.APIController)]
    [AllowAnonymous]
    //[ApiExplorerSettings(GroupName = SwaggerModuleDoc.OfficeAIBotAuth)]
    public class MultiFactorAuthController(IMultiFactorAuthService service) : BaseController
    {
        #region Private Fields

        private readonly IMultiFactorAuthService _service = service;
        #endregion Private Fields
        #region Endpoints

        /// <summary>
        /// To get the devices by the user Id
        /// </summary>
        /// <param name="userId">User Id to get</param>
        /// <returns>List of devices</returns>
        [HttpGet]
        [ActionName(APIActionName.MultiFactorAuth.getDeveiveDetailsByUser)]
        public async Task<IActionResult> GetDeveiveDetailsByUser([FromQuery] string userId)
        {
            long id = ConversionHelper.ToInt64(EncryptionHelper.DecryptValue(userId));
            return ApiResultArgs(await _service.LoadDeviceDetailsAsync(id));
        }
        /// <summary>
        /// To save the device details
        /// </summary>
        /// <param name="deviceDataDTO">Device to save</param>
        /// <returns>Rows Affected</returns>
        [HttpPost]
        [ActionName(APIActionName.MultiFactorAuth.saveDeviceDetails)]
        public async Task<IActionResult> SaveDeviceDetails([FromBody] DeviceDTO deviceDataDTO)
        {
            return ApiResultArgs(await _service.SaveDeviceDetailsAsync(deviceDataDTO));
        }
        /// <summary>
        /// To delete the device
        /// </summary>
        /// <param name="deviceId">Device Id to delete</param>
        /// <returns>rows Affected</returns>
        [HttpDelete]
        [ActionName(APIActionName.MultiFactorAuth.deleteDeviceDetails)]
        public async Task<IActionResult> DeleteDeviceDetails([FromQuery] string deviceId)
        {
            long id = ConversionHelper.ToInt64(EncryptionHelper.DecryptValue(deviceId));
            return ApiResultArgs(await _service.DeleteDeviceDetailsAsync(id));
        }
        /// <summary>
        /// To Change the Active Status of the device
        /// </summary>
        /// <param name="deviceId">Device Id</param>
        /// <param name="isActive">Active Status</param>
        /// <returns>Rows Affedted</returns>
        [HttpPut]
        [ActionName(APIActionName.MultiFactorAuth.changeActiveStatus)]
        public async Task<IActionResult> ChangeActiveStatus([FromQuery] string deviceId, bool isActive)
        {
            long id = ConversionHelper.ToInt64(EncryptionHelper.DecryptValue(deviceId));
            return ApiResultArgs(await _service.ChangeActiveStatusAsync(id, isActive));
        }
        #endregion Endpoints
    }
}
