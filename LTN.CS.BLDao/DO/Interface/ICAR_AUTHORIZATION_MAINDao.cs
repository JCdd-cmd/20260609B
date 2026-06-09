using LTN.CS.BLEntities.Common;
using LTN.CS.BLEntities.DO;
using LTN.CS.Core.BaseDao;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LTN.CS.BLDao.DO.Interface
{
	public interface ICAR_AUTHORIZATION_MAINDao : IBaseDao
	{
		CAR_AUTHORIZATION_MAIN Execute_QueryForObjectByCarNo(string recCarNo);
        CAR_AUTHORIZATION_MAIN Execute_QueryForTopObjectByCarNo(string carNo);

        CAR_AUTHORIZATION_MAIN Execute_QueryForTopObjectById(string id);

        CAR_AUTHORIZATION_MAIN Execute_QueryForTopObjectByQueryCarNoAndTime(AuthContition2 con);
    }
}