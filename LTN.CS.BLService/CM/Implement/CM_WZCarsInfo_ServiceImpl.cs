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
    public class CM_WZCarsInfo_ServiceImpl : BaseServiceImpl<ICM_WZCarsInfo_Dao>, ICM_WZCarsInfo_Service
    {
        [ServicesTransaction(UseTransaction = false)]
        public CM_WZCarsInfo Affairs_QueryByCarNo(string carNo)
        {
            CM_WZCarsInfo rs = null;
            try
            {
                rs = MainDao.Execute_QueryObjectByCarNo(carNo);
            }
            catch (Exception ex)
            {
                logObj.Error(ex.Message.ToString());
                rs = null;
            }
            return rs;
        }

        public CM_WZCarsInfo Affairs_QueryByCarNoNew(string aUTHORIZATIONCARNO)
        {
            CM_WZCarsInfo rs = null;
            try
            {
                rs = MainDao.Execute_QueryObjectByCarNoNew(aUTHORIZATIONCARNO);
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
