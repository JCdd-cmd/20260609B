using System;
using System.Linq;


/****************************************************************
*   Copyright (c) 2018 江苏金恒,All rights reserved.
*   命名空间: LTN.CS.BLEntities.EnumComm  
*   模块名称: GuardNodeType 
*   作用：
*   作者：016523-kolio
*	创建时间：2018/8/15 10:25:07
*   修改历史：
*****************************************************************/
namespace LTN.CS.BLEntities.EnumComm
{
    public enum GuardNodeType
    {
        Guard_Area = 1,   // 门禁区域
        Guard_Past = 2,    // 门禁门岗
        Guard_UpperPC = 3,   // 门禁上位机
        Guard_Channel = 4,    // 门禁通道
        Guard_Controller = 5   // 门禁控制器
    }
}
