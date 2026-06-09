using LTN.CS.BLEntities.CM;
using LTN.CS.Core.BaseDao;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LTN.CS.BLDao.CM.Interface
{
	public interface ICM_WZCarsInfo_Dao : IBaseDao
	{
		CM_WZCarsInfo Execute_QueryObjectByCarNo(string carNo);

		CM_WZCarsInfo Execute_QueryObjectByCarNoNew(string aUTHORIZATIONCARNO);
	}

}
