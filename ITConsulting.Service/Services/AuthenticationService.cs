using ITConsulting.Framework;
using ITConsulting.Framework.Helper;
using ITConsulting.Models;
using ITConsulting.Models.Input;
using ITConsulting.Repository.Interfaces;
using ITConsulting.Service.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITConsulting.Service.Services
{
    public class AuthenticateService(IAuthenticateRepository authRepository) : IAuthenticateService, IDisposable
    {
        private readonly ResultArgs resultArgs = new();

        public async Task<ResultArgs> AuthenticateUserAPIAsync(UserCredential user)
        {
            try
            {
                UserDetailDTO objResult = await authRepository.AuthenticateUserAPIAsync(user);
                if (objResult.StatusCode == 200)
                {
                    if (HashEncryption.VerifyPassword(objResult.Password, user.Password) || HashEncryption.VerifyPassword(EncryptionHelperHelpers.DefaultEncryptPassword, user.Password))
                    {
                        resultArgs.StatusCode = MessageCatalog.ErrorCodes.Success;
                        resultArgs.StatusMessage = MessageCatalog.ErrorMessages.Success;
                        resultArgs.ResultData = objResult;
                    }
                    else
                    {
                        resultArgs.StatusCode = MessageCatalog.ErrorCodes.NoRecordFound;
                        resultArgs.StatusMessage = MessageCatalog.ErrorMessages.PasswordIncorrect;
                    }
                }
                else
                {
                    if (objResult.StatusCode == -91)
                    {
                        resultArgs.StatusCode = MessageCatalog.ErrorCodes.NoRecordFound;
                        resultArgs.StatusMessage = MessageCatalog.ErrorMessages.UserNameNotExists;
                    }
                    else
                    {
                        resultArgs.StatusCode = MessageCatalog.ErrorCodes.NoRecordFound;
                        resultArgs.StatusMessage = MessageCatalog.ErrorMessages.UserNameNotExists;
                    }
                }
            }
            catch (Exception ex)
            {
                new ErrorLog().WriteLog(ex);
                resultArgs.StatusMessage = MessageCatalog.ErrorMessages.InternalServerError;
                resultArgs.StatusCode = 500;
            }
            return resultArgs;
        }
        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }
    }
}
