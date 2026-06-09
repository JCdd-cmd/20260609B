using LTN.CS.Core.BaseDao;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using LTN.CS.BLEntities.DO;

namespace LTN.CS.BLDao.DO.Interface
{
	public interface IDOOR_AREA_MSGDao : IBaseDao
	{
		IList<DOOR_AREA_MSG> Execute_QueryByForList();

		DOOR_AREA_MSG Execute_QueryByAreaId(string areaId);
	}
}
