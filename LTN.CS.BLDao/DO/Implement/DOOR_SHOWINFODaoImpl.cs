using LTN.CS.BLDao.DO.Interface;
using LTN.CS.BLEntities.DO;
using LTN.CS.Core.BaseDao;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LTN.CS.BLDao.DO.Implement
{
    public class DOOR_SHOWINFODaoImpl : BaseDaoImp, IDOOR_SHOWINFODao
    {
        public IList<DOOR_SHOWINFO> Execute_QueryByAreaIDoorInfo(string doorInfo)
        {
            return Basedao.dataMapper.QueryForList<DOOR_SHOWINFO>("Select_DOOR_SHOWINFOByDoorInfo", doorInfo);
        }

        public override object Execute_Update(object parameterObject)
        {
            return Basedao.dataMapper.Update("UpdateByDoorInfo", parameterObject);
        }
    }
}
