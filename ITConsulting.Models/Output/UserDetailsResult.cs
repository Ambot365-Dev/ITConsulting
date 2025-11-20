    using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ITConsulting.Models.Input;

namespace ITConsulting.Models.Output
{
    public class UserDetailsResult
    {
        public List<UserDetailDTO>? UserDetailsList { get; set; }
        public UserDetailDTO? UserDetail { get; set; }
    }
    public class UserRoleResult
    {
        public List<UserRoleDTO>? UserRoleList { get; set; }
        public UserRoleDTO? UserRole { get; set; }
        //public UserRoleLandingURLDTO? UserRoleLandingURL { get; set; }
    }
    //public class UserRightsResult
    //{
    //    public List<UserRightsDTO>? UserRightsList { get; set; }
    //    public UserRightsDTO? UserRights { get; set; }
    //}
    public class OTPResult
    {
        public string? OTP { get; set; }
        public DateTime CreatedAt { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
    }
}
