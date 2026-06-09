using LTN.CS.BLDao.DO.Interface;
using LTN.CS.BLEntities.DO;
using LTN.CS.Core.BaseDao;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LTN.CS.BLDao.DO.Implement
{
	public class Door_CarEmsionInfoDaoImpl : BaseDaoImp, IDoor_CarEmsionInfoDao
	{
		public Door_CarEmsionInfo Execute_QueryByCarNo(string carNo)
		{
			return base.Basedao.dataMapper.QueryForObject<Door_CarEmsionInfo>("Door_CarEmsionInfo.selectByCarNo", carNo);
		}
	}
}
