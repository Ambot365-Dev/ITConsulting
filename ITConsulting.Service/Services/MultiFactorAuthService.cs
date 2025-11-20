using ITConsulting.Repository.Interfaces.Adminstration;
using ITConsulting.Repository.Interfaces;
using ITConsulting.Service.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ITConsulting.Framework.Helper;
using ITConsulting.Framework;
using ITConsulting.Models;
using ITConsulting.Models.Output;
using ITConsulting.Models.Input;

namespace ITConsulting.Service.Services
{
    public class MultiFactorAuthService(IMultiFactorAuthRepository repository, IUserDetailsRepository userRepo) : IMultiFactorAuthService
    {
        #region properties
        private readonly IMultiFactorAuthRepository _repository = repository;
        private readonly IUserDetailsRepository _userRepo = userRepo;
        #endregion properties
        #region methods

        public async Task<ResultArgs> DeleteDeviceDetailsAsync(long deviceId)
        {
            ResultArgs resultArgs = new();
            try
            {
                int rowAffcted = await _repository.DeleteDeviceDetailsAsync(deviceId);
                if (rowAffcted > 0)
                {
                    resultArgs.StatusCode = MessageCatalog.ErrorCodes.Success;
                    resultArgs.StatusMessage = MessageCatalog.ErrorMessages.Success;
                    resultArgs.ResultData = rowAffcted;
                }
                else
                {
                    resultArgs.StatusCode = MessageCatalog.ErrorCodes.NoRecordFound;
                    resultArgs.StatusMessage = MessageCatalog.ErrorMessages.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                new ErrorLog().WriteLog(ex);
                resultArgs.StatusCode = MessageCatalog.ErrorCodes.InternalServerError;
                resultArgs.StatusMessage = MessageCatalog.ErrorMessages.InternalServerError;
            }
            return resultArgs;
        }

        public async Task<ResultArgs> LoadDeviceDetailsAsync(long userId)
        {
            ResultArgs resultArgs = new();
            try
            {
                List<DeviceResult> result = await _repository.LoadDeviceDetailsAsync(userId);
                if (result.Count > 0)
                {
                    resultArgs.StatusCode = MessageCatalog.ErrorCodes.Success;
                    resultArgs.StatusMessage = MessageCatalog.ErrorMessages.Success;
                    resultArgs.ResultData = result;
                }
                else
                {
                    resultArgs.StatusCode = MessageCatalog.ErrorCodes.NoRecordFound;
                    resultArgs.StatusMessage = MessageCatalog.ErrorMessages.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                new ErrorLog().WriteLog(ex);
                resultArgs.StatusCode = MessageCatalog.ErrorCodes.InternalServerError;
                resultArgs.StatusMessage = MessageCatalog.ErrorMessages.InternalServerError;
            }
            return resultArgs;
        }

        public async Task<ResultArgs> SaveDeviceDetailsAsync(DeviceDTO deviceDataDTO)
        {
            ResultArgs resultArgs = new();
            try
            {
                int rowAffcted = await _repository.SaveDeviceDetailsAsync(deviceDataDTO);
                if (rowAffcted > 0)
                {
                    resultArgs.StatusCode = MessageCatalog.ErrorCodes.Success;
                    resultArgs.StatusMessage = MessageCatalog.ErrorMessages.Success;
                    resultArgs.ResultData = rowAffcted;
                }
                else
                {
                    resultArgs.StatusCode = MessageCatalog.ErrorCodes.NoRecordFound;
                    resultArgs.StatusMessage = MessageCatalog.ErrorMessages.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                new ErrorLog().WriteLog(ex);
                resultArgs.StatusCode = MessageCatalog.ErrorCodes.InternalServerError;
                resultArgs.StatusMessage = MessageCatalog.ErrorMessages.InternalServerError;
            }
            return resultArgs;
        }

        public async Task<ResultArgs> ChangeActiveStatusAsync(long deviceId, bool isActive)
        {
            ResultArgs resultArgs = new();
            try
            {
                int rowAffcted = await _repository.ChangeActiveStatusAsync(deviceId, isActive);
                if (rowAffcted > 0)
                {
                    resultArgs.StatusCode = MessageCatalog.ErrorCodes.Success;
                    resultArgs.StatusMessage = MessageCatalog.ErrorMessages.Success;
                    resultArgs.ResultData = rowAffcted;
                }
                else
                {
                    resultArgs.StatusCode = MessageCatalog.ErrorCodes.NoRecordFound;
                    resultArgs.StatusMessage = MessageCatalog.ErrorMessages.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                new ErrorLog().WriteLog(ex);
                resultArgs.StatusCode = MessageCatalog.ErrorCodes.InternalServerError;
                resultArgs.StatusMessage = MessageCatalog.ErrorMessages.InternalServerError;
            }
            return resultArgs;
        }
        #endregion methods
    }
}
