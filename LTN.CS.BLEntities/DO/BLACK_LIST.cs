using LTN.CS.Base.BaseComm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LTN.CS.BLEntities.DO
{
	public class BLACK_LIST : BaseEntity
	{
		public int ID { get; set; }

		public string CAR_NO { get; set; }

		public int STATUS { get; set; }
	}
}
