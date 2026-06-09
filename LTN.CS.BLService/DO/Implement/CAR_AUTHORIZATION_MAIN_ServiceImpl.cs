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
    public class CAR_AUTHORIZATION_MAIN_ServiceImpl : BaseServiceImpl<ICAR_AUTHORIZATION_MAINDao>, ICAR_AUTHORIZATION_MAIN_Service
    {
		[ServicesTransaction(UseTransaction = false)]
		public CAR_AUTHORIZATION_MAIN Affairs_QueryForObjectByCarNo(string recCarNo)
		{
			CAR_AUTHORIZATION_MAIN rs = null;
			try
			{
                rs= MainDao.Execute_QueryForObjectByCarNo(recCarNo);
			}
			catch (Exception ex)
			{
				logObj.Error(ex.Message.ToString());
				 
			}
			return rs;
		}
		[ServicesTransaction(UseTransaction = false)]
		public CAR_AUTHORIZATION_MAIN Affairs_QueryTopForObjectByCarNo(string carNo)
        {
			CAR_AUTHORIZATION_MAIN rs = null;
			try
			{
				 rs= MainDao.Execute_QueryForTopObjectByCarNo(carNo);
			}
			catch (Exception ex)
			{
				logObj.Error(ex.Message.ToString());
				
			}
            return rs;
        }

        [ServicesTransaction(UseTransaction = false)]
        public CAR_AUTHORIZATION_MAIN Affairs_QueryTopForObjectById(string Id)
        {
            CAR_AUTHORIZATION_MAIN rs = null;
            try
            {
                rs = MainDao.Execute_QueryForTopObjectById(Id);
            }
            catch (Exception ex)
            {
                logObj.Error(ex.Message.ToString());

            }
            return rs;
        }

        [ServicesTransaction(UseTransaction = false)]
        public CAR_AUTHORIZATION_MAIN Affairs_QueryForTopObjectByQueryCarNoAndTime(AuthContition2 con)
        {
            CAR_AUTHORIZATION_MAIN rs = null;
            try
            {
                rs = MainDao.Execute_QueryForTopObjectByQueryCarNoAndTime(con);
            }
            catch (Exception ex)
            {
                logObj.Error(ex.Message.ToString());

            }
            return rs;
        }
    }
}