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
    public class CAR_AUTHORIZATION_DETAILDaoImpl : BaseDaoImp, ICAR_AUTHORIZATION_DETAILDao
    {
        public override string DataMaperNameSpace => "CAR_AUTHORIZATION_DETAIL";

        public IList<CAR_AUTHORIZATION_DETAIL> Execute_QueryForObjectByCarNo(AuthContition authContition)
        {
            return base.Basedao.dataMapper.QueryForList<CAR_AUTHORIZATION_DETAIL>("CAR_AUTHORIZATION_DETAIL.QueryAuthorizationByContition", authContition);
        }
    }
}
