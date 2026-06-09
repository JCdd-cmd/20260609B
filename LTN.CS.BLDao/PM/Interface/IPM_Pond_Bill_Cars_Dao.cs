using LTN.CS.BLEntities.Common;
using LTN.CS.BLEntities.PM;
using LTN.CS.BLEntities.SM;
using LTN.CS.Core.BaseDao;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LTN.CS.BLDao.PM.Interface
{
	public interface IPM_Pond_Bill_Cars_Dao : IBaseDao
	{
        PM_Pond_Bill_Cars Execute_QueryObjectByCarNo(string carNo);

        IList<PM_Pond_Bill_Cars> Execute_QueryObjectByCarNoAndDate(string carNo, DateTime startDate);

        IList<PM_Pond_Bill_Cars> Execute_QueryObjectByNetDateTime(PmPondBillContition condition);

    }
}