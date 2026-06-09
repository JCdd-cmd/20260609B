using LTN.CS.Base.BaseComm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LTN.CS.BLEntities.DO
{
	public class DOOR_DISCERN_DEVICE : BaseEntity
	{
		public int ID { get; set; }

		public string PAST_ID { get; set; }

		public string PAST_NO { get; set; }

		public string PAST_NAME { get; set; }

		public string CONTROLLER_NO { get; set; }

		public string CONTROLLER_NAME { get; set; }

		public string CAMERA_TYPE { get; set; }

		public string CAMERA_IP { get; set; }

		public string CAMERA_NAME { get; set; }

		public string CAMERA_PSW { get; set; }

		public int INTISONEINONEOUT { get; set; }

		public int USED_RESTRICTION { get; set; }

		public int INTISCHECK_STAY_TIME { get; set; }

		public int NEED_CHECK_COUNT { get; set; }

		public int INTISACTIVE { get; set; }

		public int INTISDELETE { get; set; }

		public string CREATEUSERID { get; set; }

		public string DEVICE_TYPE { get; set; }

		public DateTime CREATEDATETIME { get; set; }

		public string UPDATEUSERID { get; set; }

		public DateTime UPDATEDATETIME { get; set; }

		public string COMPANYID { get; set; }
	}
}
