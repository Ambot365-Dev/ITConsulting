using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITConsulting.Framework
{
    public class StoredProc
    {
        public class Login
        {
            public const string UserAuthenticate = "[Users].[UserAuthentication]";
            public const string ChangePassword = "[dbo].[ChangePassword]";
        }
        public class UserDetails
        {
            public const string GetUserDetails = "get_user_details";
            public const string SaveUserDetails = "save_user_details1";
            public const string DeleteUserDetails = "delete_user_details1";
        }

        public class SQLQueryText
        {
            public class UserDetails
            {
                public const string GetUserDetails = "SELECT u.user_id,u.authenticationtype, u.first_name, u.last_name, u.dob, u.contact_no, u.address1, u.address2, u.city, s.statename, c.countryname, u.user_name, u.password, u.user_image, r.role_name, u.created_date, u.modified_date, u.isdelete, u.isactive, u.email, u.customerid, u.isadmin FROM public.user_details u LEFT JOIN public.countries c ON c.id = u.country LEFT JOIN public.states s ON s.id = u.state LEFT JOIN public.user_role r ON r.role_id = u.role_id WHERE NOT u.isdelete AND NOT iscustomer;";
                public const string GetUserDetailById = @"SELECT u.user_id,u.authenticationtype,u.first_name,u.last_name,u.dob,u.contact_no,u.address1,u.address2,u.city,u.State,u.country,u.user_name,u.password,u.user_image,u.role_id,u.created_date, u.modified_date,u.isdelete,u.isactive,u.email,u.Primary_site,u.Secondary_sites,customerid,isadmin,iscustomer  FROM  public.user_details u WHERE u.user_id = @userId;";
                public const string SaveUserDetails = @"INSERT INTO public.user_details (first_name, last_name, dob, contact_no, address1, city, state, country, user_name, ""password"",  role_id, created_date, modified_date, isdelete, isactive, email,isadmin,createdby,modifiedby,iscustomer,authenticationtype) VALUES (@first_name, @last_name, @dob, @contact_no, @address1, @city, @state, @country, @user_name, @password,@role_id, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, @isdelete, @isactive, @email,@IsAdmin,@createdby,@modifiedby,@iscustomer,@authenticationtype) RETURNING user_id;";
                public const string UpdateUserDetails = @"UPDATE public.user_details SET  first_name = @first_name, last_name = @last_name,dob = @dob, contact_no = @contact_no,address1 = @address1,address2 = @address2,city = @city,state = @state,country = @country, user_name = @user_name,user_image = @user_image,role_id = @role_id,modified_date = CURRENT_TIMESTAMP,isdelete = @isdelete,isactive = @isactive,email = @email,primary_site=@Primary_site,secondary_sites=@Secondary_sites,customerid=@CustomerId,isadmin=@IsAdmin,createdby=@createdby,modifiedby=@modifiedby,iscustomer=@iscustomer,authenticationtype=@authenticationtype WHERE user_id = @user_id RETURNING user_id;";
                public const string DeleteUserDetailById = @"UPDATE public.user_details SET isdelete = True WHERE user_id = @userId ;";

            }

            public class MultiFactorAuth
            {
                public const string DeleteDevice = @"UPDATE public.user_mfadevices SET isdeleted = true where id = @Id";
                public const string ChangeActiveStatus = @"UPDATE public.user_mfadevices SET isactive = @IsActive,modifieddate = current_timestamp WHERE id = @Id";
                public const string InsertDevice = @"INSERT INTO public.user_mfadevices (user_id, devicename, createdby) VALUES (@UserId, @DeviceName, @Createdby)";
                public const string updateDevice = @"UPDATE public.user_mfadevices SET devicename = @DeviceName, modifieddate = current_timestamp WHERE id = @Id";
                public const string GetDeviceDetails = @"SELECT um.id, um.devicename, ud.first_name as FirstName, ud.last_name as LastName,um.isactive FROM public.user_mfadevices um
                                                    LEFT JOIN public.user_details ud ON ud.user_id = um.user_id
                                                    WHERE NOT isdeleted;";
                public const string GetDeviceByUser = @"SELECT um.id, um.devicename, ud.first_name as FirstName, ud.last_name as LastName,um.isactive FROM public.user_mfadevices um
                                                    LEFT JOIN public.user_details ud ON ud.user_id = um.user_id
                                                    WHERE ud.user_id = @UserId AND NOT isdeleted;";
                public const string SaveSecretKey = @"UPDATE public.user_details SET secretkey = @SecretKey WHERE user_id = @Id;";
                public const string GetSecretKey = @"SELECT secretkey FROM public.user_details WHERE user_id = @Id;";
            }
        }
       
    }
}
