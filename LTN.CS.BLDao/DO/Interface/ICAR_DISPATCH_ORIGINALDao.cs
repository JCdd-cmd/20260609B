using LTN.CS.BLEntities.Common;
using LTN.CS.BLEntities.DO;
using LTN.CS.Core.BaseDao;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LTN.CS.BLDao.DO.Interface
{
	public interface ICAR_DISPATCH_ORIGINALDao : IBaseDao
	{
		IList<CAR_DISPATCH_ORIGINAL> Execute_QueryForObjectByCondition(QueryCondition authContition);

		CAR_DISPATCH_ORIGINAL Execute_QueryForObjectByCarNo(string carNo);
	}
}
