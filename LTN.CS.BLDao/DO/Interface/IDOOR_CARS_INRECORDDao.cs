using LTN.CS.BLEntities.Common;
using LTN.CS.BLEntities.DO;
using LTN.CS.Core.BaseDao;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LTN.CS.BLDao.DO.Interface
{
	public interface IDOOR_CARS_INRECORDDao : IBaseDao
	{
		DOOR_CARS_INRECORD Execute_QueryTopByCarNo(string aUTHORIZATIONCARNO);

		DOOR_CARS_INRECORD Execute_QueryInRecordByCarNo(CarQueryCondition condition);

		DOOR_CARS_INRECORD Execute_QueryTopBycarNo(string carNo);

		DOOR_CARS_INRECORD Execute_QueryById(QueryParamsCondition condition);

		DOOR_CARS_INRECORD Execute_QueryByIdAndData(QueryParamsCondition condition);

    }
}