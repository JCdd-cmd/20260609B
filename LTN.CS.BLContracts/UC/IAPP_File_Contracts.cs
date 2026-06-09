using LTN.CS.BLContracts.Comm;
using System;
using System.IO;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;


/****************************************************************
*   Copyright (c) 2018 江苏金恒,All rights reserved.
*   命名空间: LTN.CS.BLContracts.UC  
*   模块名称: IAPP_File_Contracts 
*   作用：
*   作者：016523-kolio
*	创建时间：2019-3-5 8:43:58
*   修改历史：
*****************************************************************/
namespace LTN.CS.BLContracts.UC
{
    [ServiceContract(Namespace = "http://LTN.CS.BLContracts")]
    public interface IAPP_File_Contracts
    {
        /// <summary>
        /// 文件上传
        /// </summary>
        /// <param name="userNo"></param>
        /// <returns></returns>
        [WebInvoke(Method = "POST", UriTemplate = "UploadFile",
         ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.WrappedRequest, RequestFormat = WebMessageFormat.Json)]
        //[OperationContract(Action = "UploadFile", IsOneWay = true)]
        void UploadFile(Stream uploadFile);
    }
}
