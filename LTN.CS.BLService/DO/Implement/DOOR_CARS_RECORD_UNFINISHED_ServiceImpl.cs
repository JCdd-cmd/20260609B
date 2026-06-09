using LTN.CS.BLDao.DO.Interface;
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
    public class DOOR_CARS_RECORD_UNFINISHED_ServiceImpl : BaseServiceImpl<IDOOR_CARS_RECORD_UNFINISHEDDao>, IDOOR_CARS_RECORD_UNFINISHED_Service
    {
		[ServicesTransaction(UseTransaction = false)]
		public int Affairs_DeleteByAuthorizationId(string AuthorizationId)
		{
			int Rs = -1;
			try
			{
				return base.MainDao.Execute_DeleteByAuthorizationId(AuthorizationId);
			}
			catch (Exception ex)
			{
				logObj.Error(ex.Message.ToString());
				return -1;
			}
		}
	}
}
