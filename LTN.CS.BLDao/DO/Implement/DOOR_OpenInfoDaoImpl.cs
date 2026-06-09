using LTN.CS.BLDao.DO.Interface;
using LTN.CS.Core.BaseDao;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LTN.CS.BLDao.DO.Implement
{
   public class DOOR_OpenInfoDaoImpl : BaseDaoImp, IDOOR_OpenInfoDao
    {
        public override string DataMaperNameSpace => "DOOR_OpenInfo";
    }
}
