using LTN.CS.Core.BaseService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LTN.CS.BLService.DO.Interface
{
	public interface IDOOR_CARS_RECORD_UNFINISHED_Service : IBaseService
	{
		int Affairs_DeleteByAuthorizationId(string v);
	}
}
