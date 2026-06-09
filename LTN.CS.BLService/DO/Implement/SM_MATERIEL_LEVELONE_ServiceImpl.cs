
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
    public class SM_MATERIEL_LEVELONE_ServiceImpl : BaseServiceImpl<ISM_MATERIEL_LEVELONEDao>, ISM_MATERIEL_LEVELONE_Service
    {
		[ServicesTransaction(UseTransaction = false)]
		public SM_MATERIEL_LEVELONE Affairs_QueryForObjectById(string id)
		{
            SM_MATERIEL_LEVELONE rs = null;
			try
			{
                rs= MainDao.Execute_QueryForObjectById(id);
			}
			catch (Exception ex)
			{
				logObj.Error(ex.Message.ToString());
				 
			}
			return rs;
		}
		
    }
}