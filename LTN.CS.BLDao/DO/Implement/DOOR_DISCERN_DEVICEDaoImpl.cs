using LTN.CS.BLDao.DO.Interface;
using LTN.CS.Core.BaseDao;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using LTN.CS.BLEntities.DO;

namespace LTN.CS.BLDao.DO.Implement
{
    public class DOOR_DISCERN_DEVICEDaoImpl : BaseDaoImp, IDOOR_DISCERN_DEVICEDao
    {
        public override string DataMaperNameSpace => "DOOR_DISCERN_DEVICE";

        public IList<DOOR_DISCERN_DEVICE> Execute_QueryForListByPastId(string pastId)
        {
            return base.Basedao.dataMapper.QueryForList<DOOR_DISCERN_DEVICE>("DOOR_DISCERN_DEVICE.QueryForListByPastId", pastId);
        }
    }
}
