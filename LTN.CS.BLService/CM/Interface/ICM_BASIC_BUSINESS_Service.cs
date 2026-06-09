using LTN.CS.BLEntities.CM;
using LTN.CS.Core.BaseService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LTN.CS.BLService.CM.Interface
{
    public interface ICM_BASIC_BUSINESS_Service : IBaseService
    {
        CM_BASIC_BUSINESS Affairs_QueryById(int Id);
    }
}
