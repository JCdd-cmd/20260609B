using LTN.CS.BLDao.DO.Interface;
using LTN.CS.BLEntities.Common;
using LTN.CS.BLEntities.DO;
using LTN.CS.Core.BaseDao;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LTN.CS.BLDao.DO.Implement
{
	public class CAR_DISPATCH_ORIGINALDaoImpl : BaseDaoImp, ICAR_DISPATCH_ORIGINALDao
	{
		public override string DataMaperNameSpace => "CAR_DISPATCH_ORIGINAL";

		public CAR_DISPATCH_ORIGINAL Execute_QueryForObjectByCarNo(string carNo)
		{
			return base.Basedao.dataMapper.QueryForObject<CAR_DISPATCH_ORIGINAL>("SelectCAR_DISPATCH_ORIGINALQueryByCarNo", carNo);
		}

		public IList<CAR_DISPATCH_ORIGINAL> Execute_QueryForObjectByCondition(QueryCondition authContition)
		{
			return base.Basedao.dataMapper.QueryForList<CAR_DISPATCH_ORIGINAL>("SelectCAR_DISPATCH_ORIGINALQueryByCondition", authContition);
		}
	}
}
