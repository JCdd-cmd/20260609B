using LTN.CS.Base.BaseComm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LTN.CS.BLEntities.DO
{
	public class DOOR_CARRESULT : BaseEntity
	{
		public int IntId { get; set; }

		public string CarNo { get; set; }

		public string ReadChannel { get; set; }

		public string ReadTime { get; set; }

		public string CarPlateColor { get; set; }

		public string IP { get; set; }
	}
}
