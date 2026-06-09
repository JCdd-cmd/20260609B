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

namespace LTN.CS.BLService.DO.Implement
{
    [Services]
    public  class DOOR_CARS_OUTRECORD_ServiceImpl : BaseServiceImpl<IDOOR_CARS_OUTRECORDDao>, IDOOR_CARS_OUTRECORD_Service
    {
		[ServicesTransaction(UseTransaction = false)]
		public DOOR_CARS_OUTRECORD Affairs_QueryTopByCondition(CarQueryCondition condition)
		{
			DOOR_CARS_OUTRECORD rs = null;
			try
			{
				return base.MainDao.Execute_QueryOutRecordByCarNo(condition);
			}
			catch (Exception ex)
			{
				logObj.Error(ex.Message);
				return null;
			}
		}
	}
}
