using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;


namespace LTN.CS.BLHardSDK.DataAnalyse
{
    public class AccessBusinessImpl : IBaseBusiness
    {
        public  static string ThroughCom = "com1";
        //是否重复下发
        //重复下发上线
        //重复下发间隔秒


        //AC:{板子Id}[DK(明细主键)]S    
        //AC:{板子Id}[DK(明细主键)]F
        /// <summary>
        /// 权限下发
        /// </summary>
        /// <param name="dateByte"></param>
        /// <param name="msg"></param>
        /// <returns></returns>
        public bool OprateBytesData(byte[] dateByte, out string msg)
        {
            bool flag = false;
            string xiaoxi = "数据正常";
            try
            {
                string strData1 = System.Text.ASCIIEncoding.ASCII.GetString(dateByte).Replace("\0", "").Trim();
                string strData = strData1.Substring(1, strData1.Length - 2);
                string acS = strData.Substring(strData.Length - 1, 1);
                if (acS == "S")
                {
                    Regex reg = new Regex(@"\(([^)]*)\)");
                    foreach (Match m in reg.Matches(strData))
                    {
                        string ss = m.Value;
                        int g1 = ss.IndexOf('(');
                        int g2 = ss.IndexOf(')');
                        string regw = ss.Substring(g1 + 1, g2 - g1 - 1);
                        //ID = Convert.ToInt32(regw);
                    }
                    //CA.Cars_Authorization_Detail 数据状态改成已下发
                    //根据ID改变数据库中数据权限是否下发，成功为true
                    flag = true;
                }
                msg = xiaoxi;
                return flag;
            }
            catch (Exception ex)
            {
                msg = ex.Message;
                return flag;
            }

        }
    }
}
