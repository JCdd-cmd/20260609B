using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LTN.CS.BLHardSDK.DataAnalyse.SendDataObject
{
   public class OC_Data
    {
        
        public string ControllerId { get; set; }
        public string EkId { get; set; }
        public string isOneInOut { get; set; }
        public string isStartForbiddenTime { get; set; }
        public string isCheckStayTimeOut { get; set; }
        public string isCheckCarInCount { get; set; }
    }
}
