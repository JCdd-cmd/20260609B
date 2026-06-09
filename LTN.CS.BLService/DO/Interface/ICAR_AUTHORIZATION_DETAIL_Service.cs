using LTN.CS.BLEntities.Common;
using LTN.CS.BLEntities.DO;
using LTN.CS.Core.BaseService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LTN.CS.BLService.DO.Interface
{
	public interface ICAR_AUTHORIZATION_DETAIL_Service : IBaseService
	{
		IList<CAR_AUTHORIZATION_DETAIL> Affairs_QueryForObjectByContiton(AuthContition authContition);
	}
}
