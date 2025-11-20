using ITConsulting.Framework.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITConsulting.Models.Input
{
    public class DeviceDTO
    {
        public long? Id { get; private set; }
        public string? EncryptedDeviceId { set => Id = ConversionHelper.ToInt64(EncryptionHelper.DecryptValue(value)); }
        public string DeviceName { get; set; }
        public long UserId { get; private set; }
        public string? EncryptedUserId { set => UserId = ConversionHelper.ToInt64(EncryptionHelper.DecryptValue(value)); }
        public long CreatedBy { get; private set; }
        public string? EncryptedCreatedBy { set => CreatedBy = ConversionHelper.ToInt64(EncryptionHelper.DecryptValue(value)); }
    }
}
