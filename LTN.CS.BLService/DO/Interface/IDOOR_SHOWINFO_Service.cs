using LTN.CS.BLEntities.DO;
using LTN.CS.Core.BaseService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LTN.CS.BLService.DO.Interface
{
    public interface IDOOR_SHOWINFO_Service : IBaseService
    {
       IList<DOOR_SHOWINFO> Affairs_QueryForListByDoorInfo(string doorInfo);
    }
}
