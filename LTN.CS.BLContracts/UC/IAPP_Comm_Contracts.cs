using LTN.CS.BLContracts.Comm;
using System;
using System.IO;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Activation;
using System.ServiceModel.Web;


/****************************************************************
*   Copyright (c) 2018 江苏金恒,All rights reserved.
*   命名空间: LTN.CS.BLContracts.UC  
*   模块名称: IAPP_Comm_Contracts 
*   作用：
*   作者：016523-kolio
*	创建时间：2018/12/11 16:36:28
*   修改历史：
*****************************************************************/
namespace LTN.CS.BLContracts.UC
{
    [ServiceContract(Namespace = "http://LTN.CS.BLContracts")]
    public interface IAPP_Comm_Contracts
    {
        /// <summary>
        /// 公共查询
        /// </summary>
        /// <param name="procedureName"></param>
        /// <param name="Params"></param>
        /// <returns></returns>
        [WebInvoke(Method = "POST", UriTemplate = "CommQuery", RequestFormat = WebMessageFormat.Json,
          BodyStyle = WebMessageBodyStyle.WrappedRequest, ResponseFormat = WebMessageFormat.Json)]
        //[WebInvoke(Method = "POST", UriTemplate = "CommQuery", ResponseFormat = WebMessageFormat.Json, RequestFormat = WebMessageFormat.Json)]
        AppResult CommQuery(string procedureName, string[] Params);

        /// <summary>
        /// 查询计量信息
        /// </summary>
        /// <param name="carsNo"></param>
        /// <returns></returns>
        [WebInvoke(Method = "POST", UriTemplate = "QueryTotalPlan", RequestFormat = WebMessageFormat.Json,
         BodyStyle = WebMessageBodyStyle.WrappedRequest, ResponseFormat = WebMessageFormat.Json)]
        AppResult QueryTotalPlan(string carsNo);

        /// <summary>
        /// 查询菜单权限
        /// </summary>
        /// <param name="userNo"></param>
        /// <returns></returns>
        [WebInvoke(Method = "POST", UriTemplate = "QueryTelMenu", RequestFormat = WebMessageFormat.Json,
 BodyStyle = WebMessageBodyStyle.WrappedRequest, ResponseFormat = WebMessageFormat.Json)]
        AppResult QueryTelMenu(string userNo);

    }
}
