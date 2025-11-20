using ITConsulting.DBEngine;
using ITConsulting.Framework.Helper;
using ITConsulting.Models.Input;
using ITConsulting.Repository.Interfaces;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITConsulting.Repository.Repositorys
{
    public class AuthenticateRepository(IDapperHandler dapperHandler) : IAuthenticateRepository
    {
        private readonly IDapperHandler _DapperHandler = dapperHandler;
        private string query;


        public async Task<UserDetailDTO> AuthenticateUserAPIAsync(UserCredential user)
        {
            UserDetailDTO? objResult = new UserDetailDTO();
            try
            {
                int result = 0;

                query = @$"
    SELECT 
        ud.user_id,
        ud.first_name,
        ud.last_name,
        ud.user_name,
        ud.password,
        ud.role_id
    FROM user_details ud
    WHERE ud.user_name = '{user.UserName}';
";

                string existquery = $"SELECT COUNT(*) FROM user_details WHERE user_name  = '{user.UserName}';";
                result = await _DapperHandler.ExecuteScalarAsync<int>(existquery, CommandType.Text);
                if (result > 0)
                {
                    objResult = (await _DapperHandler.QuerySingleAsync<UserDetailDTO>(query));
                    objResult.StatusCode = 200;
                }
                else
                {
                    objResult.Password = user.Password;
                    objResult.StatusCode = -91;
                }
            }
            catch (Exception ex)
            {
                objResult.StatusCode = 204;
                new ErrorLog().WriteLog(ex);
            }
            return objResult;
        }


    }
}
