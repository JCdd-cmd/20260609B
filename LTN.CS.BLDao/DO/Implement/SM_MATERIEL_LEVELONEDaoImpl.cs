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
   public class SM_MATERIEL_LEVELONEDaoImpl : BaseDaoImp, ISM_MATERIEL_LEVELONEDao
    {
		public override string DataMaperNameSpace => "SM_MATERIEL_LEVELONE";

		public SM_MATERIEL_LEVELONE Execute_QueryForObjectById(string id)
		{
			return base.Basedao.dataMapper.QueryForObject<SM_MATERIEL_LEVELONE>("SM_MATERIEL_LEVELONE.QueryById", id);
		}

        //public CAR_AUTHORIZATION_MAIN Execute_QueryForTopObjectByCarNo(string carNo)
        //{
        //    return base.Basedao.dataMapper.QueryForObject<CAR_AUTHORIZATION_MAIN>("CAR_AUTHORIZATION_MAIN.QueryTopByAuthorization", carNo);
        //}
    }
}