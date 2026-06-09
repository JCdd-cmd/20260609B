using LTN.CS.BLDao.DO.Interface;
using LTN.CS.Core.BaseDao;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using LTN.CS.BLEntities.CM;
using LTN.CS.BLDao.CM.Interface;
using LTN.CS.BLEntities.DO;

namespace LTN.CS.BLDao.DO.Implement
{
   public class NEWIM_ErpMaterielInfoHisDaoImpl : BaseDaoImp, INEWIM_ErpMaterielInfoHisDao
    {
		public override string DataMaperNameSpace => "NEWIM_ErpMaterielInfoHis";

		public NEWIM_ErpMaterielInfoHis Execute_QueryForObjectByMaterielName(string materielName)
		{
			return base.Basedao.dataMapper.QueryForObject<NEWIM_ErpMaterielInfoHis>("NEWIM_ErpMaterielInfoHis.QueryByMaterielName", materielName);
		}

       
    }
}