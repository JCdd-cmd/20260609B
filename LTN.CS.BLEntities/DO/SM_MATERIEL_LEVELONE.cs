using LTN.CS.Base.BaseComm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LTN.CS.BLEntities.DO
{
	//一级物料类
	public class SM_MATERIEL_LEVELONE : BaseEntity
	{
        //和二级物料I_MainId关联
        public int I_IntId { get; set; }
		
		public int I_MainId { get; set; }
		//物料代码
		public string C_MaterielCode { get; set; }
		//物料名称
		public string C_MaterielName { get; set; }

        public int I_CreateUser { get; set; }

        public DateTime D_CreateTime { get; set; }

        public int I_UpDateUser { get; set; }

        public DateTime D_UpDateTime { get; set; }

		
	}
}