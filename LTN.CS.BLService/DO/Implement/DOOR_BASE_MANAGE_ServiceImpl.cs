using LTN.CS.BLDao.DO.Interface;
using LTN.CS.BLService.DO.Interface;
using LTN.CS.Core.BaseService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using LTN.CS.BLEntities.DO;
using LTN.CS.Core.BaseDao;
using System.Collections;

namespace LTN.CS.BLService.DO.Implement
{
    [Services]
    public class DOOR_BASE_MANAGE_ServiceImpl : BaseServiceImpl<IDOOR_BASE_MANAGEDao>, IDOOR_BASE_MANAGE_Service
    {
		[ServicesTransaction(UseTransaction = false)]
		public DOOR_BASE_MANAGE Affairs_QueryByPcIp(string PcIP)
		{
			DOOR_BASE_MANAGE rs = null;
			try
			{
				return base.MainDao.Execute_QueryByByPcIp(PcIP);
			}
			catch (Exception ex)
			{
				logObj.Error(ex.Message);
				return null;
			}
		}

		[ServicesTransaction(UseTransaction = false)]
		public string Execute_ProcFortest(Hashtable param)
		{
			string rs = "";
			try
			{
				return base.MainDao.Execute_ProcFortest(param);
			}
			catch (Exception ex)
			{
				logObj.Error(ex.Message);
				return "";
			}
		}
	}
}
