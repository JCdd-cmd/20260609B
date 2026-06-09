using LTN.CS.BLDao.DO.Interface;
using LTN.CS.Core.BaseDao;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using LTN.CS.BLEntities.DO;
using LTN.CS.BLEntities.Common;
using LTN.CS.BLEntities.EnumComm;

namespace LTN.CS.BLDao.DO.Implement
{
    public class CAR_BASE_MANAGEDaoImpl : BaseDaoImp, ICAR_BASE_MANAGEDao
    {
        public CAR_BASE_MANAGE Execute_QueryByCarNo(string carNo)
        {
            return Basedao.dataMapper.QueryForObject<CAR_BASE_MANAGE>("CAR_BASE_MANAGE.QueryByCarNo", carNo);
        }
        public CAR_BASE_MANAGE Execute_QueryByCarNo_S(string carNo)
        {
            return Basedao.dataMapper.QueryForObject<CAR_BASE_MANAGE>("CAR_BASE_MANAGE.QueryByCarNo_S", carNo);
        }

        public CAR_BASE_MANAGE Execute_QueryByQueryCondition(CarBaseQueryCondition condition)
        {
            return Basedao.dataMapper.QueryForObject<CAR_BASE_MANAGE>( "SelectCarByCondition", condition);
        }
        public CAR_BASE_MANAGE Execute_QueryByQueryCondition_S(CarBaseQueryCondition condition)
        {
            return Basedao.dataMapper.QueryForObject<CAR_BASE_MANAGE>("SelectCarByCondition_S", condition);
        }
    }
}
