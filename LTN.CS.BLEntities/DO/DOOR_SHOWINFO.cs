using LTN.CS.Base.BaseComm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LTN.CS.BLEntities.DO
{
    public class DOOR_SHOWINFO: BaseEntity
    {
        public int ID { get; set; }
        public string CARNO { get; set; }
        public string CAREMMISION { get; set; }
        public string CARINOUTENABLE { get; set; }
        public DateTime CARINOUTTIME { get; set; }
        public string REASON { get; set; }
        public int INOUTSTATUS { get; set; }
        public string DOORINFO { get; set; }
    }
}
