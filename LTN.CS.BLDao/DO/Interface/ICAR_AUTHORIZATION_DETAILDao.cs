using LTN.CS.BLEntities.Common;
using LTN.CS.BLEntities.DO;
using LTN.CS.Core.BaseDao;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LTN.CS.BLDao.DO.Interface
{
	public interface ICAR_AUTHORIZATION_DETAILDao : IBaseDao
	{
		IList<CAR_AUTHORIZATION_DETAIL> Execute_QueryForObjectByCarNo(AuthContition authContition);
	}

}
