using LTN.CS.BLDao.DO.Interface;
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
	public class Door_CarEmsionInfoServiceImpl : BaseServiceImpl<IDoor_CarEmsionInfoDao>, IDoor_CarEmsionInfoService
	{
		[ServicesTransaction(UseTransaction = false)]
		public Door_CarEmsionInfo Affairs_QueryObjectByCarNo(string CarNo)
		{
			Door_CarEmsionInfo rs = null;
			try
			{
				return base.MainDao.Execute_QueryByCarNo(CarNo);
			}
			catch (Exception ex)
			{
				logObj.Error(ex.Message);
				return null;
			}
		}
	}
}
