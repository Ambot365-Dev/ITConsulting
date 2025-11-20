using ITConsulting.Models;
using ITConsulting.Models.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITConsulting.Service.Interfaces
{
    public interface IMultiFactorAuthService
    {
        /// <summary>
        /// To get the devices by the user Id
        /// </summary>
        /// <param name="userId">User Id to get</param>
        /// <returns>List of devices</returns>
        Task<ResultArgs> LoadDeviceDetailsAsync(long userId);
        /// <summary>
        /// To save the device details
        /// </summary>
        /// <param name="deviceDataDTO">Device to save</param>
        /// <returns>Rows Affected</returns>
        Task<ResultArgs> SaveDeviceDetailsAsync(DeviceDTO deviceDataDTO);
        /// <summary>
        /// To delete the device
        /// </summary>
        /// <param name="deviceId">Device Id to delete</param>
        /// <returns>rows Affected</returns>
        Task<ResultArgs> DeleteDeviceDetailsAsync(long deviceId);
        /// <summary>
        /// To change the active status
        /// </summary>
        /// <param name="deviceId">Device Id</param>
        /// <param name="isActive">Active Status</param>
        /// <returns>Rows Affected</returns>
        Task<ResultArgs> ChangeActiveStatusAsync(long deviceId, bool isActive);
    }
}
