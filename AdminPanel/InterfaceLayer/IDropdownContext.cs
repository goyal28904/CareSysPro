using ModelLayer;
using System;
using System.Collections.Generic;
using System.Text;

namespace InterfaceLayer
{
    public interface IDropdownContext
    {
        #region GetDropDownList
        List<DropdownEntity> GetDropDownList(string ActionType, string RecordId);
        #endregion
    }
}
