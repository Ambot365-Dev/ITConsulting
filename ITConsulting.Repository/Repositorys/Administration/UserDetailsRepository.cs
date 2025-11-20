using Dapper;
using ITConsulting.DBEngine;
using ITConsulting.Framework.Helper;
using ITConsulting.Models.Input;
using ITConsulting.Models;
using ITConsulting.Repository.Interfaces.Adminstration;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ITConsulting.Framework.CommonVariable;
using static ITConsulting.Framework.StoredProc;

namespace ITConsulting.Repository.Repositorys.Administration
{
    public class UserDetailsRepository(IDapperHandler dapper, IConfiguration configuration) : IUserDetailsRepository
    {
        private readonly IDapperHandler _dapper = dapper;


        public async Task<ResultArgs> SaveandUpdateUserDetails(UserDetailDTO userDetailDTO)
        {
            var parameters = new DynamicParameters();
            ResultArgs result = new ResultArgs();
            string encryptedPassword = HashEncryption.HashPassword(userDetailDTO.Password);
            try
            {
                // string imagePath = await SaveImage(imageFile);

                parameters.Add(DBParameter.user_id, userDetailDTO.User_id, DbType.Int64, ParameterDirection.Input);
                parameters.Add(DBParameter.CustomerId, userDetailDTO.CustomerId, DbType.Int64, ParameterDirection.Input);
                parameters.Add(DBParameter.user_name, userDetailDTO.User_name, DbType.String, ParameterDirection.Input);
                parameters.Add(DBParameter.first_name, userDetailDTO.First_name, DbType.String, ParameterDirection.Input);
                parameters.Add(DBParameter.last_name, userDetailDTO.Last_name, DbType.String, ParameterDirection.Input);
                parameters.Add(DBParameter.password, encryptedPassword, DbType.String, ParameterDirection.Input);
                parameters.Add(DBParameter.email, userDetailDTO.Email, DbType.String, ParameterDirection.Input);
                parameters.Add(DBParameter.contact_no, userDetailDTO.Contact_no, DbType.String, ParameterDirection.Input);
                parameters.Add(DBParameter.dob, DateTime.ParseExact(userDetailDTO.Dob, format: "dd/MM/yyyy", null), DbType.Date, ParameterDirection.Input);
                parameters.Add(DBParameter.address1, userDetailDTO.Address1, DbType.String, ParameterDirection.Input);
                //parameters.Add(DBParameter.address2, userDetailDTO.Address2, DbType.String, ParameterDirection.Input);
                parameters.Add(DBParameter.city, userDetailDTO.City, DbType.String, ParameterDirection.Input);
                parameters.Add(DBParameter.state, userDetailDTO.State, DbType.Int16, ParameterDirection.Input);
                parameters.Add(DBParameter.country, userDetailDTO.Country, DbType.Int16, ParameterDirection.Input);
                //parameters.Add(DBParameter.user_image, userDetailDTO.User_image, DbType.String, ParameterDirection.Input); // Change this line
                parameters.Add(DBParameter.role_id, userDetailDTO.Role_id, DbType.Int16, ParameterDirection.Input);
                //parameters.Add(DBParameter.created_date, DateTime.Now.ToString("yyyy-MM-dd"), DbType.String, ParameterDirection.Input);
                //parameters.Add(DBParameter.modified_date, DateTime.Now.ToString("yyyy-MM-dd"), DbType.String, ParameterDirection.Input);
                parameters.Add(DBParameter.isdelete, userDetailDTO.Isdelete, DbType.Boolean, ParameterDirection.Input);
                parameters.Add(DBParameter.isactive, userDetailDTO.Isactive, DbType.Boolean, ParameterDirection.Input);
                parameters.Add(DBParameter.token, userDetailDTO.Token, DbType.String, ParameterDirection.Input);
                //parameters.Add(DBParameter.Primary_site, userDetailDTO.Primary_site, DbType.Int16, ParameterDirection.Input);
                //parameters.Add(DBParameter.Secondary_sites, userDetailDTO.Secondary_sites, DbType.String, ParameterDirection.Input);
                parameters.Add(DBParameter.IsAdmin, userDetailDTO.IsAdmin, DbType.Boolean, ParameterDirection.Input);
                parameters.Add(DBParameter.createdby, userDetailDTO.CreatedBy, DbType.Int32, ParameterDirection.Input);
                parameters.Add(DBParameter.modifiedby, userDetailDTO.ModifiedBy, DbType.Int32, ParameterDirection.Input);
                parameters.Add(DBParameter.iscustomer, userDetailDTO.IsCustomer, DbType.Boolean, ParameterDirection.Input);
                parameters.Add(DBParameter.authenticationtype, userDetailDTO.AuthenticationType, DbType.Int16, ParameterDirection.Input);

                string query;
                if (userDetailDTO.CustomerId == 0)
                {
                    if (userDetailDTO.User_id == 0)
                    {
                        // Check if customer code already exists except for the current customer being updated
                        query = $"SELECT COUNT(*) FROM public.user_details WHERE  user_name = '{userDetailDTO.User_name}' and NOT iscustomer and not isdelete;";
                        int count = await _dapper.QuerySingleAsync<int>(query);

                        if (count > 0)
                        {
                            // User name already exists for another customer, return a negative value as a flag
                            result.ResultData = -98;
                        }
                        else
                        {
                            result.ResultData = await _dapper.ExecuteScalarAsync<int>(SQLQueryText.UserDetails.SaveUserDetails, parameters);
                        }
                    }
                    else
                    {
                        query = $"SELECT COUNT(*) FROM public.user_details WHERE User_id <> {userDetailDTO.User_id} AND user_name = '{userDetailDTO.User_name}' and NOT iscustomer  and not isdelete";
                        int count = await _dapper.QuerySingleAsync<int>(query);

                        if (count > 0)
                        {
                            // User name already exists for another customer, return a negative value as a flag
                            result.ResultData = -98;
                        }
                        else
                        {
                            result.ResultData = await _dapper.ExecuteScalarAsync<int>(SQLQueryText.UserDetails.UpdateUserDetails, parameters);
                        }
                    }
                }
                else
                {
                    if (userDetailDTO.User_id == 0)
                    {
                        // Check if customer code already exists except for the current customer being updated
                        query = $"SELECT COUNT(*) FROM public.user_details WHERE  user_name = '{userDetailDTO.User_name}' and not isdelete and customerid = {userDetailDTO.CustomerId};";
                        int count = await _dapper.QuerySingleAsync<int>(query);

                        if (count > 0)
                        {
                            // User name already exists for another customer, return a negative value as a flag
                            result.ResultData = -98;
                        }
                        else
                        {
                            result.ResultData = await _dapper.ExecuteScalarAsync<int>(SQLQueryText.UserDetails.SaveUserDetails, parameters);
                        }
                    }
                    else
                    {
                        query = $"SELECT COUNT(*) FROM public.user_details WHERE User_id <> {userDetailDTO.User_id} AND user_name = '{userDetailDTO.User_name}'  and not isdelete and customerid = {userDetailDTO.CustomerId}";
                        int count = await _dapper.QuerySingleAsync<int>(query);

                        if (count > 0)
                        {
                            // User name already exists for another customer, return a negative value as a flag
                            result.ResultData = -98;
                        }
                        else
                        {
                            result.ResultData = await _dapper.ExecuteScalarAsync<int>(SQLQueryText.UserDetails.UpdateUserDetails, parameters);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                new ErrorLog().WriteLog(ex);

            }
            return result;
        }
    }
}
