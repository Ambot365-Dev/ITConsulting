using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITConsulting.Framework
{
    public class APIActionName
    {
        public static class Login
        {
            public const string userAuthenticateAsync = nameof(userAuthenticateAsync);
            public const string userAuthenticateAPIAsync = nameof(userAuthenticateAPIAsync);
            public const string officeAuthenticationAsync = nameof(officeAuthenticationAsync);
        }

        public static class UserDetails
        {
            public const string getUserDetailsAsync = nameof(getUserDetailsAsync);
            public const string GetUserDetailsAsyncById = nameof(GetUserDetailsAsyncById);
            public const string DeleteUserDetailsAsyncById = nameof(DeleteUserDetailsAsyncById);
            public const string SaveandUpdateUserdetailsAsync = nameof(SaveandUpdateUserdetailsAsync);
            public const string getUserRoleAsync = nameof(getUserRoleAsync);
            public const string saveCustomerDetails = nameof(saveCustomerDetails);
            public const string getCustomerDetailsWithErrorAsync = nameof(getCustomerDetailsWithErrorAsync);
            public const string getCustomerDetailsWithoutErrorAsync = nameof(getCustomerDetailsWithoutErrorAsync);
            public const string InsertValidDataIntoMainTableSync = nameof(InsertValidDataIntoMainTableSync);
            public const string changeUserPasswordAsyncById = nameof(changeUserPasswordAsyncById);
            public const string changeUserActiveStatus = nameof(changeUserActiveStatus);
            public const string changeMFAStatus = nameof(changeMFAStatus);
            public const string validateData = nameof(validateData);
        }
        public static class MultiFactorAuth
        {
            public const string getDeveiveDetails = nameof(getDeveiveDetails);
            public const string getDeveiveDetailsByUser = nameof(getDeveiveDetailsByUser);
            public const string saveDeviceDetails = nameof(saveDeviceDetails);
            public const string deleteDeviceDetails = nameof(deleteDeviceDetails);
            public const string saveSecretKey = nameof(saveSecretKey);
            public const string changeActiveStatus = nameof(changeActiveStatus);
            public const string verifyCode = nameof(verifyCode);
            public const string getQRCode = nameof(getQRCode);
        }
    }
}
