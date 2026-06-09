using LTN.CS.BLDao.PM.Interface;
using LTN.CS.BLDao.SM.Interface;
using LTN.CS.BLEntities.Common;
using LTN.CS.BLEntities.DO;
using LTN.CS.BLEntities.PM;
using LTN.CS.BLService.PM.Interface;
using LTN.CS.Core.BaseDao;
using LTN.CS.Core.BaseService;
using System;
using System.Collections.Generic;

namespace LTN.CS.BLService.PM.Implement
{
    [Services]
	public class PM_Pond_Bill_Cars_ServiceImpl : BaseServiceImpl<IPM_Pond_Bill_Cars_Dao>, IPM_Pond_Bill_Cars_Service
    {
		[ServicesTransaction(UseTransaction = false)]
		public PM_Pond_Bill_Cars Affairs_QueryByCarNo(string carNo)
		{
            PM_Pond_Bill_Cars rs = null;
			try
			{
				 rs=MainDao.Execute_QueryObjectByCarNo(carNo);
			}
			catch (Exception ex)
			{
				rs = null;
				logObj.Error(ex.Message.ToString());				 
			}
			return rs;
		}

        [ServicesTransaction(UseTransaction = false)]
        public IList<PM_Pond_Bill_Cars> Affairs_QueryByCarNoAndDate(string carNo, DateTime startDate)
        {
            IList<PM_Pond_Bill_Cars> rs = new List<PM_Pond_Bill_Cars>();
            try
            {
                 rs = MainDao.Execute_QueryObjectByCarNoAndDate(carNo, startDate);
            }
            catch (Exception ex)
            {
                rs = null;
                logObj.Error(ex.Message.ToString());
            }
            return rs;
        }

        [ServicesTransaction(UseTransaction = false)]
        public IList<PM_Pond_Bill_Cars> Affairs_QueryByNetDateTime(PmPondBillContition condition)
        {
            
            IList<PM_Pond_Bill_Cars> rs = null;
            try
            {
                rs = MainDao.Execute_QueryObjectByNetDateTime(condition);
            }
            catch (Exception ex)
            {
                rs = null;
                logObj.Error(ex.Message.ToString());
            }
            return rs;
        }


     


    }

}