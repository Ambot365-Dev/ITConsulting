using ITConsulting.DBEngine;
using ITConsulting.Models.Input;
using ITConsulting.Models.Output;
using ITConsulting.Repository.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ITConsulting.Framework.StoredProc;

namespace ITConsulting.Repository.Repositorys
{
    public class MultiFactorAuthRepository(IDapperHandler dapper) : IMultiFactorAuthRepository
    {
        #region properties
        private readonly IDapperHandler _dapper = dapper;
        #endregion properties
        #region methods


        public async Task<List<DeviceResult>> LoadDeviceDetailsAsync(long userId)
        {
            return (await _dapper.QueryAsync<DeviceResult>(SQLQueryText.MultiFactorAuth.GetDeviceByUser, new { UserId = userId })).ToList();
        }
        public async Task<int> SaveDeviceDetailsAsync(DeviceDTO deviceDataDTO)
        {
            int rowsAffected = 0;
            if (deviceDataDTO.Id != null && deviceDataDTO.Id > 0)
            {
                rowsAffected = await _dapper.ExecuteAsync(SQLQueryText.MultiFactorAuth.updateDevice, deviceDataDTO);
            }
            else
            {
                rowsAffected = await _dapper.ExecuteAsync(SQLQueryText.MultiFactorAuth.InsertDevice, deviceDataDTO);
            }
            return rowsAffected;
        }
        public async Task<int> DeleteDeviceDetailsAsync(long deviceId)
        {
            return await _dapper.ExecuteAsync(SQLQueryText.MultiFactorAuth.DeleteDevice, new { Id = deviceId });
        }
        public Task<int> ChangeActiveStatusAsync(long deviceId, bool isActive)
        {
            return _dapper.ExecuteAsync(SQLQueryText.MultiFactorAuth.ChangeActiveStatus, new { Id = deviceId, IsActive = isActive });
        }
        #endregion methods
    }
}
