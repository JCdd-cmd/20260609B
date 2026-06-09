using LTN.CS.BLEntities.Common;
using LTN.CS.BLEntities.DO;
using LTN.CS.Core.BaseDao;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LTN.CS.BLDao.DO.Interface
{
	public interface IDOOR_CARS_OUTRECORDDao : IBaseDao
	{
		DOOR_CARS_OUTRECORD Execute_QueryOutRecordByCarNo(CarQueryCondition condition);
	}
}
