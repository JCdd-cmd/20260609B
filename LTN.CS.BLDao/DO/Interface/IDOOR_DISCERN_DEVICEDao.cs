using LTN.CS.Core.BaseDao;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using LTN.CS.BLEntities.DO;

namespace LTN.CS.BLDao.DO.Interface
{
	public interface IDOOR_DISCERN_DEVICEDao : IBaseDao
	{
		IList<DOOR_DISCERN_DEVICE> Execute_QueryForListByPastId(string pastId);
	}
}
