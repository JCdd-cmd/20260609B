using LTN.CS.BLDao.DO.Interface;
using LTN.CS.BLEntities.Common;
using LTN.CS.BLEntities.DO;
using LTN.CS.Core.BaseDao;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LTN.CS.BLDao.DO.Implement
{
   public class CAR_AUTHORIZATION_MAINDaoImpl : BaseDaoImp, ICAR_AUTHORIZATION_MAINDao
    {
		public override string DataMaperNameSpace => "CAR_AUTHORIZATION_MAIN";

		public CAR_AUTHORIZATION_MAIN Execute_QueryForObjectByCarNo(string recCarNo)
		{
			return base.Basedao.dataMapper.QueryForObject<CAR_AUTHORIZATION_MAIN>("CAR_AUTHORIZATION_MAIN.QueryByAuthorization", recCarNo);
		}

        public CAR_AUTHORIZATION_MAIN Execute_QueryForTopObjectByCarNo(string carNo)
        {
            return base.Basedao.dataMapper.QueryForObject<CAR_AUTHORIZATION_MAIN>("CAR_AUTHORIZATION_MAIN.QueryTopByAuthorization", carNo);
        }

        public CAR_AUTHORIZATION_MAIN Execute_QueryForTopObjectById(string id)
        {
            return base.Basedao.dataMapper.QueryForObject<CAR_AUTHORIZATION_MAIN>("CAR_AUTHORIZATION_MAIN.QueryById", id);
        }

        public CAR_AUTHORIZATION_MAIN Execute_QueryForTopObjectByQueryCarNoAndTime(AuthContition2 con)
        {
            return base.Basedao.dataMapper.QueryForObject<CAR_AUTHORIZATION_MAIN>("CAR_AUTHORIZATION_MAIN.QueryByCarNoAndTime", con);
        }
    }
}