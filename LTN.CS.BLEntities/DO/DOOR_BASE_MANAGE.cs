using LTN.CS.Base.BaseComm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LTN.CS.BLEntities.DO
{
	public class DOOR_BASE_MANAGE : BaseEntity
	{
		public int ID { get; set; }

		public string AREA_ID { get; set; }

		public string PAST_NO { get; set; }

		public string PAST_NAME { get; set; }

		public string PAST_DESC { get; set; }

		public string PAST_PC_IP { get; set; }

		public string PAST_LED_IP { get; set; }

		public string PAST_VEDIO_IP { get; set; }

		public string PAST_VEDIO_NAME { get; set; }

		public string PAST_VEDIO_PSW { get; set; }

		public string PAST_NUM { get; set; }

		public int INTISACTIVE { get; set; }

		public int INTISDELETE { get; set; }

		public string CREATEUSERID { get; set; }

		public string UPDATEUSERID { get; set; }

		public int INT_IS_DOUBLE_DOOR { get; set; }

		public int INT_IS_CLOSED_LOOP { get; set; }

		public string IN_DZ { get; set; }
		public string OUT_DZ { get; set; }
	}
}
 