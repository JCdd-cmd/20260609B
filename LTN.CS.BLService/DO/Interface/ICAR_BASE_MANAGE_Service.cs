using LTN.CS.BLEntities.Common;
using LTN.CS.BLEntities.DO;
using LTN.CS.Core.BaseService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LTN.CS.BLService.DO.Interface
{
	public interface ICAR_BASE_MANAGE_Service : IBaseService
	{
		CAR_BASE_MANAGE Affairs_QueryByCarNo(string CarNo);
        CAR_BASE_MANAGE Affairs_QueryByCarNo_S(string CarNo);

        CAR_BASE_MANAGE Affairs_QueryByCondition(CarBaseQueryCondition condition);
        CAR_BASE_MANAGE Affairs_QueryByCondition_S(CarBaseQueryCondition condition);
    }
}
