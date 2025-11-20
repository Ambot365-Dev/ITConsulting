using ITConsulting.Models.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ITConsulting.Models;

namespace ITConsulting.Service.Interfaces
{
    public interface IAuthenticateService
    {
        Task<ResultArgs> AuthenticateUserAPIAsync(UserCredential user);
    }
}
