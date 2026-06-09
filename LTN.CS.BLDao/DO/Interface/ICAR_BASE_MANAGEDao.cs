using LTN.CS.Core.BaseDao;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using LTN.CS.BLEntities.DO;
using LTN.CS.BLEntities.Common;

namespace LTN.CS.BLDao.DO.Interface
{
	public interface ICAR_BASE_MANAGEDao : IBaseDao
	{
		CAR_BASE_MANAGE Execute_QueryByCarNo(string carNo);
        CAR_BASE_MANAGE Execute_QueryByCarNo_S(string carNo);

        CAR_BASE_MANAGE Execute_QueryByQueryCondition(CarBaseQueryCondition condition);
        CAR_BASE_MANAGE Execute_QueryByQueryCondition_S(CarBaseQueryCondition condition);
    }
}
