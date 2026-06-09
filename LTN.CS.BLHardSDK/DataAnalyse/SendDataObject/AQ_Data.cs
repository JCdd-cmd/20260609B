using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LTN.CS.BLHardSDK.DataAnalyse.SendDataObject
{
  public  class AQ_Data
    {
        public string ControllerId { get; set; }
        public int MkId { get; set; }
        public int DKId { get; set; }

        public string RuleNo { get; set; }
        public string RuleStatus { get; set; }
        public int isInOut { get; set; }
         public int isValidateCount { get; set; }

        public int forbiddenTime { get; set; }
        public int holidayOpen { get; set; }
        public string RuleMedia { get; set; }
        public string StayTime { get; set; }
        public string ForbiddenTime1 { get; set; }
        public string ForbiddenTime2 { get; set; }
        public string ForbiddenTime3 { get; set; }


    }
}
