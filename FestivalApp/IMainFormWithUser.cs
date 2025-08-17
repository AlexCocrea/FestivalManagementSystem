using FestivalApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FestivalApp
{
    public interface IMainFormWithUser
    {
        void SetCurrentUser(User user);
    }

}
