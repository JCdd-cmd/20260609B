using LTN.CS.BLDao.CM.Interface;
using LTN.CS.BLEntities.CM;
using LTN.CS.Core.BaseDao;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LTN.CS.BLDao.CM.Implement
{
	public class CM_BASIC_BUSINESS_DaoImpl : BaseDaoImp, ICM_BASIC_BUSINESS_Dao, IBaseDao
	{
		public override string DataMaperNameSpace => "CM_BASIC_BUSINESS";

		public CM_BASIC_BUSINESS Execute_QueryObjectById(int Id)
		{
			return base.Basedao.dataMapper.QueryForObject<CM_BASIC_BUSINESS>("CM_BUSINESS.selectByID", Id);
		}

		
	}

}
