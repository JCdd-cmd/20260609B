using LTN.CS.Core.BaseService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using LTN.CS.BLEntities.DO;

namespace LTN.CS.BLService.DO.Interface
{
	public interface IPM_Bill_Cars_Service : IBaseService
	{
		PM_Bill_Cars Affairs_QueryObjectByCarNo(string recCarNo);

		PM_Bill_Cars Affairs_QueryObjectByCarNoForBusinessType(string carNo);
		PM_Bill_Cars Affairs_QueryObjectByCarById(string billId);

    }
}
