using LTN.CS.BLDao.CM.Interface;
using LTN.CS.BLEntities.CM;
using LTN.CS.BLService.CM.Interface;
using LTN.CS.Core.BaseDao;
using LTN.CS.Core.BaseService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LTN.CS.BLService.CM.Implement
{
    [Services]
    public class CM_BASIC_BUSINESS_ServiceImpl : BaseServiceImpl<ICM_BASIC_BUSINESS_Dao>, ICM_BASIC_BUSINESS_Service
    {
        [ServicesTransaction(UseTransaction = false)]
        public CM_BASIC_BUSINESS Affairs_QueryById(int Id)
        {
            CM_BASIC_BUSINESS rs = null;
            try
            {
                rs = MainDao.Execute_QueryObjectById(Id);
            }
            catch (Exception ex)
            {
                logObj.Error(ex.Message.ToString());
                rs = null;
            }
            return rs;
        }

        
    }
}
