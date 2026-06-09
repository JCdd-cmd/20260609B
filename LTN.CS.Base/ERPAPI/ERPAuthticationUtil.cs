using LTN.CS.Base.Helper;
using System;
using System.Linq;
using System.Text;
using System.Web;
using System.Xml;

/****************************************************************
*   Copyright (c) 2018 江苏金恒,All rights reserved.
*   命名空间: LTN.CS.Base.ERPInterface
*   模块名称: ERPAuthticationUtil 
*   作用：验证ERP登陆
*   作者：016523-kolio
*	创建时间：2018/2/5 15:39:34
*   修改历史：
*****************************************************************/
namespace LTN.CS.Base.ERPAPI
{
    public static class ERPAuthticationUtil
    {
        /// <summary>
        /// ERP登录验证
        /// </summary>
        /// <param name="username">用户名</param>
        /// <param name="password">密码</param>
        /// <param name="errMsg">错误信息</param>
        /// <param name="cname">中文名字</param>
        /// <param name="depname">所在部门</param>
        /// <returns></returns>
        public static bool ErpLoginCheck(string username, string password, out string errMsg, out string cname, out string depname)
        {
            errMsg = string.Empty;
            bool rs = false;
            cname = string.Empty;
            depname = string.Empty;
            try
            {
                Encoding myEncoding = Encoding.UTF8;  //设定入参字符编码
                string url = String.Format("http://172.18.60.71/erp/de/dejsXmlBuilder?className=com.icsc.dpms.du.xml.dujcLoginAuth&action=login&userno={0}&pwd={1}",
                    HttpUtility.UrlEncode(username, myEncoding), HttpUtility.UrlEncode(password, myEncoding)); //调用登陆服务
                string rsStr = MyHttpHelper.DoGet(url, Encoding.GetEncoding("GBK")); //获取返回结果
                if (rsStr != null && rsStr.Length > 0)
                {
                    XmlDocument doc = new XmlDocument();
                    string code = string.Empty;
                    string userno = string.Empty;
                    string msg = string.Empty;
                    doc.LoadXml(rsStr);
                    if (doc.GetElementsByTagName("error").Count != 0)
                    {
                        rs = false;
                        errMsg = "登陆失败：ERP登陆服务请求失败";
                    }
                    else if (doc.GetElementsByTagName("row").Count != 0)
                    {
                        XmlNodeList xnlTemp = doc.GetElementsByTagName("row");
                        if (xnlTemp.Count > 0)
                        {
                            XmlNode xn = xnlTemp[0];
                            foreach (XmlNode xnTemp in xn.ChildNodes)
                            {
                                string name = xnTemp.Name;
                                switch (name)
                                {
                                    case "code":
                                        code = xnTemp.InnerText;
                                        break;
                                    case "msg":
                                        msg = xnTemp.InnerText;
                                        break;
                                    case "userno":
                                        userno = xnTemp.InnerText;
                                        break;
                                    case "cname":
                                        cname = xnTemp.InnerText;
                                        break;
                                    case "depname":
                                        depname = xnTemp.InnerText;
                                        break;
                                    default: break;
                                }
                            }
                            if (code != string.Empty)
                            {
                                int rsInt = MyNumberHelper.ConvertToInt32(code);
                                if (rsInt > 400 || rsInt < 300)
                                {
                                    rs = false;
                                    errMsg = "登陆失败：" + msg;
                                }
                                else
                                {
                                    rs = true;
                                    errMsg = msg;
                                }
                            }
                            else
                            {
                                rs = false;
                                errMsg = "登陆失败：未获取到状态码";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return rs;
        }
    }
}
