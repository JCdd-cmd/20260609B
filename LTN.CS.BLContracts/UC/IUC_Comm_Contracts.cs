using LTN.CS.BLContracts.Comm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.ServiceModel.Web;

/****************************************************************
*   Copyright (c) 2018 江苏金恒,All rights reserved.
*   命名空间: LTN.CS.BLContracts.UC  
*   模块名称: IUC_Comm_Contracts 
*   作用：
*   作者：016523-kolio
*	创建时间：2018/9/12 20:25:12
*   修改历史：
*****************************************************************/
namespace LTN.CS.BLContracts.UC
{
    [ServiceContract(Namespace = "http://LTN.CS.BLContracts")]
    public interface IUC_Comm_Contracts
    {
        ///// <summary>
        ///// 更新下发车辆身份证关系对照表  DC
        ///// </summary>
        ///// <param name="ruleDetailId"></param>
        ///// <param name="isDowned"></param>
        ///// <returns></returns>
        [OperationContract]
        bool Contracts_UpdateAuthorizationIdentityForWCF(int ruleDetailId, bool isDowned);

        ///// <summary>
        ///// 更新控制器下发状态
        ///// </summary>
        ///// <param name="controllerId"></param>
        ///// <returns></returns>
        //[OperationContract]
        //bool Contracts_UpdateControllerForWCF(string controllerId,bool isDowned);

        ///// <summary>
        ///// 查询身份证关系对照表
        ///// 查询身份证待下发  
        ///// </summary>
        ///// <param name="controllerId"></param>
        ///// <returns></returns>
        //[OperationContract]
        //IList<BLEntities.CA.WCF.CA_Authorization_Identity_Detail_WCF> Contracts_QueryAuthorizationIdentityDetail(int controllerId);

        ///// <summary>
        ///// 查询车辆IC卡关系对照表
        ///// 查询身份证待下发
        ///// </summary>
        ///// <param name="controllerId"></param>
        ///// <returns></returns>
        //[OperationContract]
        //IList<BLEntities.CA.WCF.CA_Authorization_ICCard_Detail_WCF> Contracts_QueryAuthorizationICCardDetail(int controllerId);

        ///// <summary>
        ///// 更新车辆IC卡关系对照表IC
        ///// </summary>
        ///// <param name="ruleDetailId"></param>
        ///// <param name="isDowned"></param>
        ///// <returns></returns>
        //[OperationContract]
        //bool Contracts_UpdateAuthorizationICCardForWCF(int ruleDetailId, bool isDowned);

        ///// <summary>
        ///// 更新车辆下发权限AC
        ///// </summary>
        ///// <param name="ruleDetailId"></param>
        ///// <param name="isDowned"></param>
        ///// <returns></returns>
        //[OperationContract]
        //bool Contracts_UpdateAuthorizationForWCF(int ruleDetailId, bool isDowned);

        ///// <summary>
        ///// 查询是否工作日
        ///// </summary>
        ///// <param name="controllerId"></param>
        ///// <returns></returns>
        //[OperationContract]
        //CA_Vacations_Detail_WCF Contracts_QueryVacationsDetail(int controllerId);

        ///// <summary>
        ///// 更新是否工作日下发状态 IV
        ///// </summary>
        ///// <param name="ruleDetailId"></param>
        ///// <param name="isDowned"></param>
        ///// <returns></returns>
        //[OperationContract]
        //bool Contracts_UpdateVacationsForWCF(int ruleDetailId, bool isDowned);

        ///// <summary>
        /////  查询下发车辆权限规则
        ///// </summary>CA_Cars_Authorization_Detail_WCF
        ///// <param name="controllerId"></param>
        ///// <returns></returns>
        //[OperationContract]
        //IList<CA_Cars_Permissions_Rules_WCF> Contracts_QueryRuleDetail(int controllerId);

        ///// <summary>
        ///// 查询车辆权限
        ///// </summary>
        ///// <param name="controllerId"></param>
        ///// <returns></returns>
        //[OperationContract]
        //IList<CA_Cars_Authorization_Detail_WCF> Contracts_QueryAuthorizationDetail(int controllerId);


        ///// <summary>
        /////  更新权限规则下发明细AQ 
        ///// </summary>
        ///// <param name="ruleDetailId"></param>
        ///// <param name="isDowned">未更新-false,更新-true</param>
        ///// <returns></returns>
        //[OperationContract]
        //bool Contracts_UpdateRulesForWCF(int ruleDetailId,bool isDowned);

        ///// <summary>
        ///// 检查是否存在未出厂记录
        ///// </summary>
        ///// <param name="controllerId"></param>
        ///// <returns></returns>
        //[OperationContract]
        //IList<CA_Cars_CanInCount_WCF> Contracts_QueryUnfinishedRecordDetail(string ControllerId,int AuthorizationId); 

        ///// <summary>
        ///// 检查入厂停留时间
        ///// </summary>
        ///// <param name="controllerId"></param>
        ///// <returns></returns>
        //[OperationContract]
        //IList<CA_Cars_StayTime_WCF> Contracts_QueryStayTimeDetail(int areId,int AuthorizationId);

        ///// <summary>
        ///// 检查入厂次数限制
        ///// </summary>
        ///// <param name="controllerId"></param>
        ///// <returns></returns>
        //[OperationContract]
        //IList<CA_Cars_Records_WCF> Contracts_QueryCarsInCountOutDetail(string ControllerId,int AuthorizationId);

        ////权限情况查询，车号----车辆授权主档
        //[OperationContract]
        //IList<CR_Cars_Record_Unfinished> Contracts_QueryUnfishedRecordByAnthorizationId(string authorizationId);

        ///// <summary>
        ///// 根据授权ID查询是否需要校验次数
        ///// </summary>
        ///// <param name="controllerId"></param>
        ///// <returns></returns>
        //[OperationContract]
        //CA_Authorization_IsNeedCheckCount_WCF Contracts_QueryNeedCheckCount(string controllerId);

        ///// <summary>
        ///// 更新控制逻辑下发状态
        ///// </summary>
        ///// <param name="controllerId"></param>
        ///// <param name="isDowded"></param>
        ///// <returns></returns>
        //[OperationContract]
        //bool Contracts_UpdateLogicStatusForWCF(string controllerId, bool isDowned);




    }
}
