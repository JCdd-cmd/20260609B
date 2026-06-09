using LTN.CS.BLEntities.DO;
using LTN.CS.Core.BaseService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LTN.CS.BLService.DO.Interface
{
	public interface IDOOR_AREA_MSG_Service : IBaseService
	{
		IList<DOOR_AREA_MSG> Affairs_QueryByForList();

		DOOR_AREA_MSG Affairs_QueryByForAreaId(string AreaId);
	}
}
