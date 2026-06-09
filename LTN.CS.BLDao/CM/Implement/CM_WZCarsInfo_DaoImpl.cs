using LTN.CS.BLDao.CM.Interface;
using LTN.CS.BLEntities.CM;
using LTN.CS.Core.BaseDao;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LTN.CS.BLDao.CM.Implement
{
	public class CM_WZCarsInfo_DaoImpl : BaseDaoImp, ICM_WZCarsInfo_Dao, IBaseDao
	{
		public override string DataMaperNameSpace => "CM_WZCarsInfo";

		public CM_WZCarsInfo Execute_QueryObjectByCarNo(string carNo)
		{
			return base.Basedao.dataMapper.QueryForObject<CM_WZCarsInfo>("CM_WZCarsInfo.selectByCarNoNew", carNo);
		}

		public CM_WZCarsInfo Execute_QueryObjectByCarNoNew(string aUTHORIZATIONCARNO)
		{
			return base.Basedao.dataMapper.QueryForObject<CM_WZCarsInfo>("CM_WZCarsInfo.selectByCarNoNewInfo", aUTHORIZATIONCARNO);
		}
	}

}
