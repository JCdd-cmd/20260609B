using LTN.CS.Core.BaseService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using LTN.CS.BLEntities.DO;

namespace LTN.CS.BLService.DO.Interface
{
	public interface IDOOR_DISCERN_DEVICE_Service : IBaseService
	{
		IList<DOOR_DISCERN_DEVICE> Affairs_QueryForListByPastId(string pastId);
	}
}
