using LTN.CS.BLDao.DO.Interface;
using LTN.CS.BLService.DO.Interface;
using LTN.CS.Core.BaseDao;
using LTN.CS.Core.BaseService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using LTN.CS.BLEntities.DO;

namespace LTN.CS.BLService.DO.Implement
{
    [Services]
    public class DOOR_DISCERN_DEVICE_ServiceImpl : BaseServiceImpl<IDOOR_DISCERN_DEVICEDao>, IDOOR_DISCERN_DEVICE_Service
    {
		[ServicesTransaction(UseTransaction = false)]
		public IList<DOOR_DISCERN_DEVICE> Affairs_QueryForListByPastId(string pastId)
		{
			IList<DOOR_DISCERN_DEVICE> rs = null;
			try
			{
				return base.MainDao.Execute_QueryForListByPastId(pastId);
			}
			catch (Exception ex)
			{
				logObj.Error(ex.Message.ToString());
				return null;
			}
		}
	}
}
