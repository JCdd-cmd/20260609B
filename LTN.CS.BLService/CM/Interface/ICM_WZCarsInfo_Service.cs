using LTN.CS.BLEntities.CM;
using LTN.CS.Core.BaseService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LTN.CS.BLService.CM.Interface
{
    public interface ICM_WZCarsInfo_Service : IBaseService
    {
        CM_WZCarsInfo Affairs_QueryByCarNo(string aUTHORIZATIONCARNO);
        CM_WZCarsInfo Affairs_QueryByCarNoNew(string aUTHORIZATIONCARNO);
    }
}
