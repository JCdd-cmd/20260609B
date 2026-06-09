using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LTN.CS.BLEntities.EnumComm
{
    public enum BlackListSourceType
    {
        Empty = -1,//请选择
        PM = 0,  //管理平台
        DBW = 1, //大保卫平台
        APP = 2, //移动端
        Others = 3, //其他

    }
}
