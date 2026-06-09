using LTN.CS.BLEntities.Common;
using LTN.CS.BLEntities.DO;
using LTN.CS.Core.BaseService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LTN.CS.BLService.DO.Interface
{
	public interface ICAR_DISPATCH_ORIGINAL_Service : IBaseService
	{
		IList<CAR_DISPATCH_ORIGINAL> Affairs_QueryForObjectByContiton(QueryCondition authContition);

		CAR_DISPATCH_ORIGINAL Affairs_QueryForObjectByCarNo(string CarNo);
	}

}
