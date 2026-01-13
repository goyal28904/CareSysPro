using ModelLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterfaceLayer
{
    public interface IUserContext
    {
        #region User
        List<UserEntity> GetUserList(DataPagingModel Details);
        DBExecutionEntity AddEditUser(UserEntity userEntity);
        #endregion
    }
}
