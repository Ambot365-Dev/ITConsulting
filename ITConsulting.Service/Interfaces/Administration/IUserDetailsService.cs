using ITConsulting.Models.Input;
using ITConsulting.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITConsulting.Service.Interfaces.Administration
{
    public interface IUserDetailsService
    {
        Task<ResultArgs> SaveandUpdateUserDetails(UserDetailDTO userDetailDTO);
    }
}
