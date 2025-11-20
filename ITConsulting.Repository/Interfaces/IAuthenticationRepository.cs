using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ITConsulting.Models.Input;
using ITConsulting.Models.Output;

namespace ITConsulting.Repository.Interfaces
{
    public interface IAuthenticateRepository
    {
        //Task<LoginResult> AuthenticateUserAsync(UserCredential user);
        Task<UserDetailDTO> AuthenticateUserAPIAsync(UserCredential user);
        //Task<int> SendEmailOTP(string email);
        //Task<int> ChangePassword(ChangePasswordDTO changePasswordDTO);
        //Task<ForgotPasswordReult?> SendForgotPasswordMailAsync(string? customerCode, string userName);
        //Task<int> UpdateLinkSent(int userId);
        //Task<bool> CheckURLValidity(int userId);
        /// <summary>
        /// To save the OTP Aginst the user
        /// </summary>
        /// <param name="userId">User Id</param>
        /// <returns>OTP</returns>
        //Task<string> SaveOTPAsync(long userId);
        /// <summary>
        /// To update the user with OTP After sending the OTP
        /// </summary>
        /// <param name="userId">User Id to Update</param>
        /// <returns>Rows Affected</returns>
        //Task<int> UpdateOTPTimeAsync(long userId);
        /// <summary>
        /// To get the OTP for the user
        /// </summary>
        /// <param name="userId">User Id</param>
        /// <returns>OTP</returns>
        //Task<OTPResult> GetOTPAsync(long userId);

        //Task<int> ResetPassword(int userId, string password);
    }
}
