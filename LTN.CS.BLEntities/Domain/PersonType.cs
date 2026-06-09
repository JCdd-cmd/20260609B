using System;
using System.ComponentModel;
using System.Linq;


/****************************************************************
*   Copyright (c) 2018 江苏金恒,All rights reserved.
*   命名空间: LTN.CS.BaseEntities.Domain  
*   模块名称: PersonType 
*   作用：
*   作者：016523-kolio
*	创建时间：2018/5/8 21:16:19
*   修改历史：
*****************************************************************/
namespace LTN.CS.BaseEntities.Domain
{
    public enum PersonType
    {
        [Description("学生")]
        Student = 100,
        [Description("老师")]
        Teacher = 200
    }
}
