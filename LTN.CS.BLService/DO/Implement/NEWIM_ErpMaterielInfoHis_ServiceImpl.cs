
using LTN.CS.Core.BaseDao;
using LTN.CS.Core.BaseService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using LTN.CS.BLEntities.CM;
using LTN.CS.BLDao.CM.Interface;
using LTN.CS.BLService.CM.Interface;
using LTN.CS.BLEntities.DO;
using LTN.CS.BLDao.DO.Interface;
using LTN.CS.BLService.DO.Interface;

namespace LTN.CS.BLService.DO.Implement
{
    [Services]
    public class NEWIM_ErpMaterielInfoHis_ServiceImpl : BaseServiceImpl<INEWIM_ErpMaterielInfoHisDao>, INEWIM_ErpMaterielInfoHis_Service
	{
		[ServicesTransaction(UseTransaction = false)]
		public NEWIM_ErpMaterielInfoHis Affairs_QueryForObjectByMaterielName(string materielName)
		{
			NEWIM_ErpMaterielInfoHis rs = null;
			try
			{
                rs= MainDao.Execute_QueryForObjectByMaterielName(materielName);
			}
			catch (Exception ex)
			{
				logObj.Error(ex.Message.ToString());
				 
			}
			return rs;
		}
		
    }
}