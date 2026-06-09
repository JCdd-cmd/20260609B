using LTN.CS.BLEntities.DO;
using LTN.CS.Core.BaseDao;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LTN.CS.BLDao.DO.Interface
{
	public interface IDoor_CarEmsionInfoDao : IBaseDao
	{
		Door_CarEmsionInfo Execute_QueryByCarNo(string carNo);
	}
}
