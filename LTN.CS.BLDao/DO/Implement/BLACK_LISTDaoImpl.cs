using LTN.CS.BLDao.DO.Interface;
using LTN.CS.Core.BaseDao;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using LTN.CS.BLEntities.DO;
using System.Collections;

namespace LTN.CS.BLDao.DO.Implement
{
	public class BLACK_LISTDaoImpl : BaseDaoImp, IBLACK_LISTDao
	{
		public BLACK_LIST Execute_QueryByByCarNO(string CarNO)
		{
			return Basedao.dataMapper.QueryForObject<BLACK_LIST>("BLACK_LIST.selectByCarNo", CarNO);
		}
	}
}
