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
    public class PM_Bill_Cars_ServiceImpl : BaseServiceImpl<IPM_Bill_CarsDao>, IPM_Bill_Cars_Service
    {
		[ServicesTransaction(UseTransaction = false)]
		public PM_Bill_Cars Affairs_QueryObjectByCarNo(string recCarNo)
		{
			PM_Bill_Cars rs = null;
			try
			{
				return base.MainDao.Execute_QueryObjectByCarNo(recCarNo);
			}
			catch (Exception ex)
			{
				logObj.Error(ex.Message.ToString());
				return null;
			}
		}

		[ServicesTransaction(UseTransaction = false)]
		public PM_Bill_Cars Affairs_QueryObjectByCarNoForBusinessType(string carNo)
		{
			PM_Bill_Cars rs = null;
			try
			{
			     rs =MainDao.Execute_QueryObjectByCarNoForBusinessType(carNo);
			}
			catch (Exception ex)
			{
				logObj.Error(ex.Message.ToString());
				 
			}
			return rs;
		}

        [ServicesTransaction(UseTransaction = false)]
        public PM_Bill_Cars Affairs_QueryObjectByCarById(string billId)
        {
            PM_Bill_Cars rs = null;
            try
            {
                rs = MainDao.Execute_QueryObjectByCarById(billId);
            }
            catch (Exception ex)
            {
                logObj.Error(ex.Message.ToString());

            }
            return rs;
        }
    }
}
