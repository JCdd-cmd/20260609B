using LTN.CS.BLDao.DO.Interface;
using LTN.CS.Core.BaseDao;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Collections;
using LTN.CS.BLEntities.DO;
using LTN.CS.BLEntities.Common;

namespace LTN.CS.BLDao.DO.Implement
{
   public class DOOR_CARS_RECORD_FINISHEDDaoImpl : BaseDaoImp, IDOOR_CARS_RECORD_FINISHEDDao
    {
		public override string DataMaperNameSpace => "DOOR_CARS_RECORD_FINISHED";

		public int Execute_ProcForFishedRecord(Hashtable param)
		{
			return base.Basedao.dataMapper.QueryForObject<int>("DOOR_CARS_RECORD_FINISHED.PRC_InsertRecordFishedByUnFishedTable", param);
		}

		public DOOR_CARS_RECORD_FINISHED Execute_QueryForObjectBycondition(CarQueryCondition carQueryCondition)
		{
			return base.Basedao.dataMapper.QueryForObject<DOOR_CARS_RECORD_FINISHED>("SelectFinishedRecordObjectByCondition", carQueryCondition);
		}


        public override object Execute_Update(object parameterObject)
        {
            return Basedao.dataMapper.Update("DOOR_CARS_RECORD_FINISHED.UpdateById", parameterObject);
        }

        public IList<DOOR_CARS_RECORD_FINISHED> Execute_QueryForLEVELONE(string CARSNO)
        {
            return base.Basedao.dataMapper.QueryForList<DOOR_CARS_RECORD_FINISHED>("SelectFinishedRecordObjectByLEVELONE", CARSNO);
        }


    }
}