using LTN.CS.BLEntities.Demo;
using MyBatis.DataMapper.Configuration.Module;
using System;
using System.Linq;
using LTN.CS.BLEntities.DO;
using LTN.CS.BLEntities.Common;
using LTN.CS.BLEntities.CM;
using LTN.CS.BLEntities.SM;
using LTN.CS.BLEntities.PM;



/****************************************************************
*   Copyright (c) 2018 江苏金恒,All rights reserved.
*   命名空间: LTN.CS.BaseEntities  
*   模块名称: BLEntityModule 
*   作用：
*   作者：016523-kolio
*	创建时间：2018/5/9 21:37:36
*   修改历史：
*****************************************************************/
namespace LTN.CS.BLEntities
{
    /// <summary>
    /// 别名注册类
    /// </summary>
    public class BLEntityModule : Module
    {
        public override void Load()
        {
            RegisterAlias<TS_Employee>();
            RegisterAlias<DOOR_BASE_MANAGE>();
            RegisterAlias<DOOR_AREA_MSG>();
            RegisterAlias<DOOR_CARS_INRECORD>();
            RegisterAlias<DOOR_CARS_OUTRECORD>();
            RegisterAlias<DOOR_CARS_RECORD_FINISHED>();
            RegisterAlias<DOOR_CARS_RECORD_UNFINISHED>();
            RegisterAlias<DOOR_DISCERN_DEVICE>();
            RegisterAlias<CAR_AUTHORIZATION_DETAIL>();
            RegisterAlias<CAR_AUTHORIZATION_MAIN>();
            RegisterAlias<CAR_BASE_MANAGE>();
            RegisterAlias<PM_Bill_Cars>();
            RegisterAlias<PM_Pond_Bill_Cars>();
            RegisterAlias<DOOR_CARRESULT>();
            RegisterAlias<AuthContition>();
            RegisterAlias<CM_CarExceptionInfo>();
            RegisterAlias<CarQueryCondition>();
            RegisterAlias<CarBaseQueryCondition>();
            RegisterAlias<QueryParamsCondition>();

            RegisterAlias<PmPondBillContition>();
            RegisterAlias<CM_WZCarsInfo>();
            RegisterAlias<BLACK_LIST>();
            RegisterAlias<DOOR_OpenInfo>();
            RegisterAlias<SM_MaterielInfo>();
            RegisterAlias<Door_CarEmsionInfo>();
            RegisterAlias<CAR_DISPATCH_ORIGINAL>();
            RegisterAlias<QueryCondition>();
            RegisterAlias<DRIVER_MSG_POOL>();
            RegisterAlias<DOOR_SHOWINFO>();
            RegisterAlias<SM_MATERIEL_LEVELTWO>();
            RegisterAlias<SM_MATERIEL_LEVELONE>();
            RegisterAlias<NEWIM_ErpMaterielInfoHis>();
            RegisterAlias<CM_BASIC_BUSINESS>();
        }
    }
}