using ModelLayer;
using System;
using System.Collections.Generic;
using System.Text;

namespace InterfaceLayer
{
    public interface IErrorLogContext
    {
        #region ErrorHandle       
        DBExecutionEntity ErrorHandle(ErrorLogEntity errorLogEntity);
        #endregion
    }
}
