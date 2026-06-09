using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LTN.CS.BLHardSDK.DataAnalyse.SendDataObject
{
   public class AC_Data
    {
        public string ControllerId { get; set; }
        public string EkId { get; set; }
        public string MkId { get; set; }
        public string AuthormationStatus { get; set; }
        public string AuthormationRuleId { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }
        public string CarNo { get; set; }
    }
}
