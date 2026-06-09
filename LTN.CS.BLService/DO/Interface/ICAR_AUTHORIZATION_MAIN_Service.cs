using LTN.CS.BLEntities.Common;
using LTN.CS.BLEntities.DO;
using LTN.CS.Core.BaseService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LTN.CS.BLService.DO.Interface
{
	public interface ICAR_AUTHORIZATION_MAIN_Service : IBaseService
	{
		CAR_AUTHORIZATION_MAIN Affairs_QueryForObjectByCarNo(string recCarNo);
        CAR_AUTHORIZATION_MAIN Affairs_QueryTopForObjectByCarNo(string carNo);
        CAR_AUTHORIZATION_MAIN Affairs_QueryTopForObjectById(string Id);

        CAR_AUTHORIZATION_MAIN Affairs_QueryForTopObjectByQueryCarNoAndTime(AuthContition2 con);
    }

}