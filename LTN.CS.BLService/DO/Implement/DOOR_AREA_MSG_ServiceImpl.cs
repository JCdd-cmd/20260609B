using LTN.CS.BLDao.DO.Interface;
using LTN.CS.BLService.DO.Interface;
using LTN.CS.Core.BaseService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using LTN.CS.BLEntities.DO;
using LTN.CS.Core.BaseDao;

namespace LTN.CS.BLService.DO.Implement
{
    [Services]
    public class DOOR_AREA_MSG_ServiceImpl : BaseServiceImpl<IDOOR_AREA_MSGDao>, IDOOR_AREA_MSG_Service
    {
		[ServicesTransaction(UseTransaction = false)]
		public DOOR_AREA_MSG Affairs_QueryByForAreaId(string AreaId)
		{
			DOOR_AREA_MSG rs = null;
			try
			{
				return base.MainDao.Execute_QueryByAreaId(AreaId);
			}
			catch (Exception ex)
			{
				logObj.Error(ex.Message);
				return null;
			}
		}

		[ServicesTransaction(UseTransaction = false)]
		public IList<DOOR_AREA_MSG> Affairs_QueryByForList()
		{
			IList<DOOR_AREA_MSG> rs = null;
			try
			{
				return base.MainDao.Execute_QueryByForList();
			}
			catch (Exception ex)
			{
				logObj.Error(ex.Message);
				return null;
			}
		}
	}
}
