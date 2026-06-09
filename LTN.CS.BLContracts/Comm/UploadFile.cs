using System;
using System.IO;
using System.Linq;
using System.ServiceModel;


/****************************************************************
*   Copyright (c) 2018 江苏金恒,All rights reserved.
*   命名空间: LTN.CS.BLAppServer  
*   模块名称: UploadFile 
*   作用：
*   作者：016523-kolio
*	创建时间：2019-3-4 21:50:22
*   修改历史：
*****************************************************************/
namespace LTN.CS.BLContracts.Comm
{
    //[MessageContract]
    public class UploadFile
    {
        //[MessageBodyMember]
        public Stream FormStream { get; set; }

        //[MessageHeader]
        public string IP { get; set; }

        //[MessageHeader]
        public string FtpDir { get; set; }

        //[MessageHeader]
        public string FileName { get; set; }
    }
}
