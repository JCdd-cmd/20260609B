using LTN.CS.BLEntities.DO;
using LTN.CS.Core.BaseService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LTN.CS.BLService.DO.Interface
{
	public interface IDOOR_CARRESULT_Service : IBaseService
	{
		IList<DOOR_CARRESULT> Affairs_QueryObjectByCarNo(string v);
	}

}
