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
    public class CM_CarExceptionInfo_ServiceImpl : BaseServiceImpl<ICM_CarExceptionInfo_Dao>, ICM_CarExceptionInfo_Service
    {
        [ServicesTransaction(UseTransaction = true)]
        public object Affairs_InsertEntity(CM_CarExceptionInfo entity)
        {
            object rs = null;
            try
            {
                rs = MainDao.Execute_Insert(entity);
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
