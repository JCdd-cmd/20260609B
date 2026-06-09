using LTN.CS.BLEntities.CM;
using LTN.CS.Core.BaseService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LTN.CS.BLService.CM.Interface
{
   public interface ICM_CarExceptionInfo_Service : IBaseService
    {
        object Affairs_InsertEntity(CM_CarExceptionInfo entity);
    }
}
