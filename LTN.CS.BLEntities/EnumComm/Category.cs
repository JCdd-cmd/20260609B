using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LTN.CS.BLEntities.EnumComm
{
    public enum Category
    {
        Empty = -1,//请选择
        PM = 0,//管理平台
        UC = 1,//上位机
        LT = 2 ,//仓库终端
        QEM = 3 ,//查询机
        APP = 4,// app服务
        LED = 5, // LED显示
        Others = 6//其他
    }
}
