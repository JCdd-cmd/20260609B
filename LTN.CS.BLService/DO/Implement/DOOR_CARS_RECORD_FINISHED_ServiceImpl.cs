using LTN.CS.BLDao.DO.Interface;
using LTN.CS.BLService.DO.Interface;
using LTN.CS.Core.BaseDao;
using LTN.CS.Core.BaseService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Collections;
using LTN.CS.BLEntities.DO;
using LTN.CS.BLEntities.Common;

namespace LTN.CS.BLService.DO.Implement
{
    [Services]
    public class DOOR_CARS_RECORD_FINISHED_ServiceImpl : BaseServiceImpl<IDOOR_CARS_RECORD_FINISHEDDao>, IDOOR_CARS_RECORD_FINISHED_Service
    {

		[ServicesTransaction(UseTransaction = false)]
		public DOOR_CARS_RECORD_FINISHED Affairs_QueryBYCondition(CarQueryCondition carQueryCondition)
		{
			DOOR_CARS_RECORD_FINISHED rs = null;
			try
			{
				rs = base.MainDao.Execute_QueryForObjectBycondition(carQueryCondition);
			}
			catch (Exception ex)
			{
				rs = null;
				logObj.Error(ex.Message.ToString());
			}
			return rs;
		}

		[ServicesTransaction(UseTransaction = false)]
		public int Excute_ProcForFhishedTableRecord(Hashtable param)
		{
			int rs = -1;
			try
			{
				rs = base.MainDao.Execute_ProcForFishedRecord(param);
			}
			catch (Exception ex)
			{
				rs = -1;
				logObj.Error(ex.Message.ToString());
			}
			return rs;
		}

        //”√“ª¥Œ

        [ServicesTransaction(UseTransaction = false)]
        public IList<DOOR_CARS_RECORD_FINISHED> Affairs_QueryForObjectByLEVELONE(string CARSNO)
        {
            IList<DOOR_CARS_RECORD_FINISHED> rs = null;
            try
            {
                rs = MainDao.Execute_QueryForLEVELONE(CARSNO);
            }
            catch (Exception ex)
            {
                logObj.Error(ex.Message.ToString());
            }
            return rs;
        }
    }
}