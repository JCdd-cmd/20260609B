using LTN.CS.Base.BaseComm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LTN.CS.BLEntities.DO
{
	public class CAR_BASE_MANAGE : BaseEntity
	{
		public int ID { get; set; }

		public string VEHICLES_NO { get; set; }

		public string CARS_NO { get; set; }

		public string CARS_COLOR { get; set; }

		public string CARS_TYPE { get; set; }

		public int INTISACTIVE { get; set; }

		public int IntIsCheck { get; set; }

		public string TYPE_OF { get; set; }

		public string VEHICLE_EMISSIONS_SELF { get; set; }

		public string VEHICLE_EMISSIONS_SYSTEM { get; set; }
	}
}
