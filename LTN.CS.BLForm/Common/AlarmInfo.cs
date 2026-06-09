using Modbus.Device;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LTN.CS.BLForm.Common
{
   public class AlarmInfo
    {
        public int RedStatus { get; set; }
        public int GreenStatus { get; set; }
        public DateTime ShowTime { get; set; }
        //public DateTime GreenTime { get; set; }

        public IModbusSerialMaster modbusSerialMaster { get; set; }
    }
}
