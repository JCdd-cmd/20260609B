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
    public class DOOR_CARS_INRECORD_ServiceImpl : BaseServiceImpl<IDOOR_CARS_INRECORDDao>, IDOOR_CARS_INRECORD_Service
    {
		[ServicesTransaction(UseTransaction = false)]
		public DOOR_CARS_INRECORD Affairs_QueryObjectAuMainId(string aUTHORIZATIONCARNO)
		{
			DOOR_CARS_INRECORD rs = null;
			try
			{
				  rs= MainDao.Execute_QueryTopByCarNo(aUTHORIZATIONCARNO);
			}
			catch (Exception ex)
			{
				logObj.Error(ex.Message);
			}
            return rs;

        }

        [ServicesTransaction(UseTransaction = false)]
		public DOOR_CARS_INRECORD Affairs_QueryTopByCarNo(string carNo)
		{
			DOOR_CARS_INRECORD rs = null;
			try
			{
				 rs= MainDao.Execute_QueryTopBycarNo(carNo);
			}
			catch (Exception ex)
			{
				logObj.Error(ex.Message);
				
			}
            return rs;
        }
        [ServicesTransaction(UseTransaction = false)]
        public DOOR_CARS_INRECORD Affairs_QueryTopByCondition(CarQueryCondition condition)
		{
			DOOR_CARS_INRECORD rs = null;
			try
			{
				rs=MainDao.Execute_QueryInRecordByCarNo(condition);
			}
			catch (Exception ex)
			{
				logObj.Error(ex.Message);
				 
			}
			return rs;
		}

        [ServicesTransaction(UseTransaction = false)]
        public DOOR_CARS_INRECORD Affairs_QueryById(QueryParamsCondition con)
        {
            DOOR_CARS_INRECORD rs = null;
            try
            {
                rs = MainDao.Execute_QueryById(con);
            }
            catch (Exception ex)
            {
                logObj.Error(ex.Message);

            }
            return rs;
        }

        [ServicesTransaction(UseTransaction = false)]
        public DOOR_CARS_INRECORD Affairs_QueryByIdAndData(QueryParamsCondition con)
        {
            DOOR_CARS_INRECORD rs = null;
            try
            {
                rs = MainDao.Execute_QueryByIdAndData(con);
            }
            catch (Exception ex)
            {
                logObj.Error(ex.Message);

            }
            return rs;
        }


    }
}