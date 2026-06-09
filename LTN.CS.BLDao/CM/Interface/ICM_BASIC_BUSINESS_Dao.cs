using LTN.CS.BLEntities.CM;
using LTN.CS.Core.BaseDao;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LTN.CS.BLDao.CM.Interface
{
	public interface ICM_BASIC_BUSINESS_Dao : IBaseDao
	{
		CM_BASIC_BUSINESS Execute_QueryObjectById(int Id);


	}

}
