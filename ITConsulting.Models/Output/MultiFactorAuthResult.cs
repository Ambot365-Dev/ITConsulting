using ITConsulting.Framework.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITConsulting.Models.Output
{
        public class DeviceResult
        {
            public long Id { private get; set; }
            public string EncryptedDeviceId => EncryptionHelper.EncryptValue(Id.ToString());
            public string DeviceName { get; set; }
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public bool IsActive { get; set; }
        }
}
