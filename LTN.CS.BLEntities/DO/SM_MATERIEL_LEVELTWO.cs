using LTN.CS.Base.BaseComm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LTN.CS.BLEntities.DO
{
	//二级物料类
	public class SM_MATERIEL_LEVELTWO : BaseEntity
	{
		public int I_IntId { get; set; }
		//和一级物料Id关联
		public int I_MainId { get; set; }
		//物料代码
		public string C_MaterielCode { get; set; }
		//物料名称
		public string C_MaterielName { get; set; }

		public string C_MaterielSpec { get; set; }

		public DateTime D_CreateTime { get; set; }

		public DateTime D_UpDateTime { get; set; }

		
	}
}