using LTN.CS.BLDao.DO.Interface;
using LTN.CS.BLEntities.Common;
using LTN.CS.BLEntities.DO;
using LTN.CS.BLService.DO.Interface;
using LTN.CS.Core.BaseDao;
using LTN.CS.Core.BaseService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LTN.CS.BLService.DO.Implement
{
	[Services]
	public class CAR_DISPATCH_ORIGINAL_ServiceImpl : BaseServiceImpl<ICAR_DISPATCH_ORIGINALDao>, ICAR_DISPATCH_ORIGINAL_Service
	{
		[ServicesTransaction(UseTransaction = false)]
		public CAR_DISPATCH_ORIGINAL Affairs_QueryForObjectByCarNo(string CarNo)
		{
			CAR_DISPATCH_ORIGINAL rs = null;
			try
			{
				return base.MainDao.Execute_QueryForObjectByCarNo(CarNo);
			}
			catch (Exception ex)
			{
				logObj.Error(ex.Message.ToString());
				return null;
			}
		}

		[ServicesTransaction(UseTransaction = false)]
		public IList<CAR_DISPATCH_ORIGINAL> Affairs_QueryForObjectByContiton(QueryCondition authContition)
		{
			IList<CAR_DISPATCH_ORIGINAL> rs = null;
			try
			{
				return base.MainDao.Execute_QueryForObjectByCondition(authContition);
			}
			catch (Exception ex)
			{
				logObj.Error(ex.Message.ToString());
				return null;
			}
		}
	}
}
