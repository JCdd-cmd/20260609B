using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;

namespace LTN.CS.BLForm.Common
{
    public   class AlarmEntity
    {
        public string portName { get; set; }
        public SerialPort serialPort { get; set; }
        
    }
}
