using LTN.CS.Base.BaseComm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LTN.CS.BLEntities.DO
{
	public class DOOR_OpenInfo : BaseEntity
	{
		public int IntId { get; set; }

		public string RecIp { get; set; }

		public string CarNo { get; set; }

		public string InOutDoor { get; set; }
	}
}
