using LTN.CS.BLEntities.DO;
using LTN.CS.Core.BaseDao;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LTN.CS.BLDao.DO.Interface
{
	public interface IDOOR_CARRESULTDao : IBaseDao
	{
		IList<DOOR_CARRESULT> Execute_QueryByCarNo(string carNo);
	}
}
