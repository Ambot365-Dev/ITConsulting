using ITConsulting.Framework.Helper;
using ITConsulting.Framework;
using ITConsulting.Models.Input;
using ITConsulting.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ITConsulting.Repository.Interfaces.Adminstration;
using ITConsulting.Service.Interfaces.Administration;

namespace ITConsulting.Service.Services.Administration
{
    public class UserDetailsService(IUserDetailsRepository repository) : IUserDetailsService
    {

        public async Task<ResultArgs> SaveandUpdateUserDetails(UserDetailDTO userDetailDTO)
        {
            var ResultArgs = new ResultArgs();
            try
            {
                ResultArgs = await repository.SaveandUpdateUserDetails(userDetailDTO);
                if (ResultArgs != null && ConversionHelper.ToInt64(ResultArgs.ResultData) > 0)
                {
                    ResultArgs.StatusCode = MessageCatalog.ErrorCodes.Success;
                    ResultArgs.StatusMessage = MessageCatalog.ErrorMessages.Success;
                    ResultArgs.ResultData = ConversionHelper.ToInt64(ResultArgs.ResultData);
                }
                else if (ResultArgs != null && ConversionHelper.ToInt64(ResultArgs.ResultData) == -98)
                {
                    ResultArgs.StatusCode = MessageCatalog.ErrorCodes.KHIDAlreadyExist;
                    ResultArgs.StatusMessage = "User Name Already Exist";
                }
                else
                {
                    ResultArgs.StatusCode = MessageCatalog.ErrorCodes.NoRecordFound;
                    ResultArgs.StatusMessage = MessageCatalog.ErrorMessages.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                new ErrorLog().WriteLog(ex);
            }
            return ResultArgs;
        }
    }
}
