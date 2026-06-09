using LTN.CS.BLEntities.Common;
using LTN.CS.BLEntities.DO;
using LTN.CS.Core.BaseService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LTN.CS.BLService.DO.Interface
{
	public interface IDOOR_CARS_OUTRECORD_Service : IBaseService
	{
		DOOR_CARS_OUTRECORD Affairs_QueryTopByCondition(CarQueryCondition condition);
	}
}
