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
   public class SM_MATERIEL_LEVELTWODaoImpl : BaseDaoImp, ISM_MATERIEL_LEVELTWODao
    {
		public override string DataMaperNameSpace => "SM_MATERIEL_LEVELTWO";

		public SM_MATERIEL_LEVELTWO Execute_QueryForObjectByMaterielName(string materielName)
		{
			return base.Basedao.dataMapper.QueryForObject<SM_MATERIEL_LEVELTWO>("SM_MATERIEL_LEVELTWO.QueryByMaterielName", materielName);
		}

        //public CAR_AUTHORIZATION_MAIN Execute_QueryForTopObjectByCarNo(string carNo)
        //{
        //    return base.Basedao.dataMapper.QueryForObject<CAR_AUTHORIZATION_MAIN>("CAR_AUTHORIZATION_MAIN.QueryTopByAuthorization", carNo);
        //}
    }
}