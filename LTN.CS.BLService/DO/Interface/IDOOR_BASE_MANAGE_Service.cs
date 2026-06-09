using LTN.CS.BLEntities.DO;
using LTN.CS.Core.BaseService;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LTN.CS.BLService.DO.Interface
{
	public interface IDOOR_BASE_MANAGE_Service : IBaseService
	{
		DOOR_BASE_MANAGE Affairs_QueryByPcIp(string PcIp);

		string Execute_ProcFortest(Hashtable param);
	}

}
