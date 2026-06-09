using LTN.CS.BLDao.DO.Interface;
using LTN.CS.BLService.DO.Interface;
using LTN.CS.Core.BaseDao;
using LTN.CS.Core.BaseService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using LTN.CS.BLEntities.DO;
using LTN.CS.BLEntities.Common;
using LTN.CS.BLEntities.EnumComm;

namespace LTN.CS.BLService.DO.Implement
{
    [Services]
    public class CAR_BASE_MANAGE_ServiceImpl : BaseServiceImpl<ICAR_BASE_MANAGEDao>, ICAR_BASE_MANAGE_Service
    {
		[ServicesTransaction(UseTransaction = false)]
		public CAR_BASE_MANAGE Affairs_QueryByCarNo(string CarNo)
		{
			CAR_BASE_MANAGE rs = null;
			try
			{
				return MainDao.Execute_QueryByCarNo(CarNo);
			}
			catch (Exception ex)
			{
				logObj.Error(ex.Message);
				return null;
			}
		}
        [ServicesTransaction(UseTransaction = false)]
        public CAR_BASE_MANAGE Affairs_QueryByCarNo_S(string CarNo)
        {
            CAR_BASE_MANAGE rs = null;
            try
            {
                CarNo=CarNo.Replace("浙", "");
                return MainDao.Execute_QueryByCarNo_S(CarNo);
            }
            catch (Exception ex)
            {
                logObj.Error(ex.Message);
                return null;
            }
        }

        [ServicesTransaction(UseTransaction = false)]
        public CAR_BASE_MANAGE Affairs_QueryByCondition(CarBaseQueryCondition condition)
        {
            CAR_BASE_MANAGE rs = null;
            try
            {
                rs= MainDao.Execute_QueryByQueryCondition(condition);
            }
            catch (Exception ex)
            {
                logObj.Error(ex.Message);              
            }
            return rs;
        }
        [ServicesTransaction(UseTransaction = false)]
        public CAR_BASE_MANAGE Affairs_QueryByCondition_S(CarBaseQueryCondition condition)
        {
            CAR_BASE_MANAGE rs = null;
            try
            {
                condition.carNo = condition.carNo.Replace("浙", "");
                rs = MainDao.Execute_QueryByQueryCondition_S(condition);
            }
            catch (Exception ex)
            {
                logObj.Error(ex.Message);
            }
            return rs;
        }
    }
}
