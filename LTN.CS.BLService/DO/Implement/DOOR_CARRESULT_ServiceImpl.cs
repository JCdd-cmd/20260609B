using LTN.CS.BLDao.DO.Interface;
using LTN.CS.BLEntities.DO;
using LTN.CS.BLService.DO.Interface;
using LTN.CS.Core.BaseDao;
using LTN.CS.Core.BaseService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LTN.CS.BLService.DO.Implement
{
    [Services]
    public class DOOR_CARRESULT_ServiceImpl : BaseServiceImpl<IDOOR_CARRESULTDao>, IDOOR_CARRESULT_Service
    {
		[ServicesTransaction(UseTransaction = false)]
		public IList<DOOR_CARRESULT> Affairs_QueryObjectByCarNo(string carNo)
		{
			IList<DOOR_CARRESULT> rs = null;
			try
			{
				return base.MainDao.Execute_QueryByCarNo(carNo);
			}
			catch (Exception ex)
			{
				logObj.Error(ex.Message);
				return null;
			}
		}


	}
}
