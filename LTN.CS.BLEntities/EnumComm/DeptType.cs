using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LTN.CS.BLEntities.EnumComm
{
    public enum DeptType
    {
        Empty = -1,//请选择
        InformalityDept = 1, //协力单位
        LogisticsDept= 2, //物流单位 
        TraderDept= 3, //采购供应单位
        Subsidiary=4, //关联公司
            Other=5 //其他单位
    }
}
