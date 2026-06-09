using LTN.CS.BLDao.DO.Interface;
using LTN.CS.BLEntities.DO;
using LTN.CS.BLService.DO.Interface;
using LTN.CS.Core.BaseDao;
using LTN.CS.Core.BaseService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LTN.CS.BLService.DO.Implement
{
    [Services]
    public class DOOR_SHOWINFO_ServiceImpl : BaseServiceImpl<IDOOR_SHOWINFODao>, IDOOR_SHOWINFO_Service
    {
        [ServicesTransaction(UseTransaction = false)]
        public IList<DOOR_SHOWINFO> Affairs_QueryForListByDoorInfo(string doorInfo)
        {
            IList<DOOR_SHOWINFO> rs = null;
            try
            {
                rs= MainDao.Execute_QueryByAreaIDoorInfo(doorInfo);
            }
            catch (Exception ex)
            {                
                logObj.Error(ex.Message.ToString());             
            }
            return rs;
        }
    }
}
