using ITConsulting.Framework.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITConsulting.Models.Input
{
    public class LoginDTO
    {
        public long? StatusCode { get; set; } = 0;
        public string? User_name { get; set; } = string.Empty;
        public short Role_id { get; set; }
        public long User_id { get; set; }
        public string Token { get; set; } = string.Empty;
        public string? Fullname { get; set; } = string.Empty;
        public string? Password { get; set; } = string.Empty;
        public short? Primary_site { get; set; }
    }
    public class LoginResult
    {
        public int StatusCode { get; set; }
        //public List<ProductAccess>? ObjProductAccess { get; set; }
        public UserDetailDTO? ObjUserDetails { get; set; }
        //public List<ModuleRightsAcciessDTO>? ObjUserRights { get; set; }
    }
    public class UserDetailDTO
    {
        public long? StatusCode { get; set; } = 0;
        public string? User_name { get; set; } = string.Empty;
        public int User_id { get; set; }
        public long? CustomerId { get; set; }
        //public string? EncryptedCustomerId
        //{
        //    get => EncryptionHelper.EncryptValue(CustomerId.ToString());
        //    set => CustomerId = ConversionHelper.ToInt64(EncryptionHelper.DecryptValue(value));
        //}
        public string First_name { get; set; } = string.Empty;
        public string Last_name { get; set; } = string.Empty;
        public string? Password { get; set; }
        public string Email { get; set; } = string.Empty;
        public string? Contact_no { get; set; }
        public string? Dob { get; set; }
        public string? Address1 { get; set; }
        //public string? Address2 { get; set; }
        public string? City { get; set; }
        public short? State { get; set; }
        public string StateName { get; set; } = string.Empty;
        public short? Country { get; set; }
        public string CountryName { get; set; } = string.Empty;
        //public string User_image { get; set; } = string.Empty;
        public string Role_name { get; set; } = string.Empty;
        public short Role_id { get; set; }
        public string? Created_date { get; set; } = string.Empty;
        public string? Modified_date { get; set; } = string.Empty;
        public bool Isdelete { get; set; }
        public bool Isactive { get; set; } = true;
        public string Token { get; set; } = string.Empty;
        public string? Fullname { get; set; } = string.Empty;
        //public short? Primary_site { get; set; } = 1;
        //public string? Primary_site_Name { get; set; } = string.Empty;
        //public string? Secondary_sites { get; set; } = string.Empty;
        public bool? IsAdmin { get; set; } = false;
        public DateTime? LastPasswordChanged { get; set; }
        public string LandingURL { get; set; } = string.Empty;
        public int CreatedBy { get; set; }
        public bool CanSeeAll { get; set; }
        public int ModifiedBy { get; set; }
        public bool IsCustomer { get; set; }
        public DateTime OTPCreatedat { get; set; } = DateTime.Now;
        public bool IsEnabledOTPMail { get; set; }
        public AuthType AuthenticationType { get; set; }
        public string? SecretKey { get; set; } = string.Empty;
        public int ActiveDeviceCount { get; set; }
    }
    public class UserCredential
    {
        public string? UserName { get; set; } = "admin";
        public string? Password { get; set; } = "admin";
        public string? CustomerCode { get; set; } = "";
    }
    public class ChangePasswordDTO
    {
        public object userid;

        public string? Username { get; set; }
        public string? Newpassword { get; set; }
        public string? Oldpassword { get; set; }
        public int Userid { get; set; }
    }
    public class UserRoleDTO
    {
        public string? RoleName { get; set; }
        public string? Landingurl { get; set; }
        public bool IsCustomerRole { get; set; }
        public bool IsRefered { get; set; }
        //public int Roletype { get; set; }
        public string? Description { get; set; }
        public int RoleId { get; set; }
    }
}
