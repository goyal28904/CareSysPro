using ModelLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterfaceLayer
{
    public interface IAuthContext
    {
        #region User Authentication
        List<UserEntity> CheckUserLogin(AuthEntity authEntity);
        #endregion
    }
}
