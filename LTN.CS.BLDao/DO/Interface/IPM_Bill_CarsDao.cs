using LTN.CS.Core.BaseDao;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using LTN.CS.BLEntities.DO;

namespace LTN.CS.BLDao.DO.Interface
{
	public interface IPM_Bill_CarsDao : IBaseDao
	{
		PM_Bill_Cars Execute_QueryObjectByCarNo(string recCarNo);

		PM_Bill_Cars Execute_QueryObjectByCarNoForBusinessType(string carNo);
		 PM_Bill_Cars Execute_QueryObjectByCarById(string billId);

    }
}
