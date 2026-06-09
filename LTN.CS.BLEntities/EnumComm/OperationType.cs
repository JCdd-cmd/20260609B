using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LTN.CS.BLEntities.EnumComm
{
    public enum OperationType
    {
        Empty = -1,//请选择
        Loss =0,//挂失
        RelieLoss=1,//解除挂失
        PatchCard=2,//补办
        ReplaceCard=3,//换卡
        Published =4 ,//新办
        Logout =5, //注销
        Delay=6 //复审
    }
}
