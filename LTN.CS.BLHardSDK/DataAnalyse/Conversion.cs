using LTN.CS.BLHardSDK.Tool;
using MyBatis.Common.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LTN.CS.BLHardSDK.DataAnalyse
{
  public  class Conversion
    {
        private static readonly ILog log = LogManager.GetLogger("Conversion");

        /// <summary>
        /// 配置板子ID
        /// </summary>
        /// <param name="keyId"></param>
        /// <param name="Id"></param>
        /// <returns></returns>
        public static string getSIData(string keyId, string Id)
        {
            string strdata = null;
            strdata = string.Format(@"SI:{{{0}}}[EK({1})]", keyId, Id);
            string data1 = CRCModbus.CalculateCrc(strdata);
            strdata = strdata + data1;
            return GetSendData(strdata);

        }

        /// <summary>
        /// 重置板子ID
        /// </summary>
        /// <param name="keyId"></param>
        /// <param name="Id"></param>
        /// <returns></returns>
        public static string getRIData(string keyId, string Id)
        {
            string strdata = null;
            strdata = string.Format(@"RI:{{{0}}}[EK({1})]", keyId, Id);
            string data1 = CRCModbus.CalculateCrc(strdata);
            strdata = strdata + data1;
            return GetSendData(data1);
        }

        /// <summary>
        /// 下发车辆权限规则
        /// </summary>
        /// AQ:[MK 主键 ][DK 明细主键 ][RN 规则编号 ][S 权限状态 Y  N  ][O 是否一进一出0|1 ][C 是否校验次数0|1 ][F 禁行时段启动0|1 ][Q 节假日是否放开0|1 ]
        /// [M 权限介质 ][T 停留时间 ][D1 禁行时段7：00-8：00 ]
        /// [D2 禁行时段16：45-18：00 ][D3 禁行时段16：45-18：00 ]
        /// <param name="keyId"></param>
        /// <param name="Id"></param>
        /// <returns></returns>
        public static string getAQData(string Id, string detailId, string rules, string permession, string outType, string validateCount, string forbiddenTime, string holidayOpen, string permissionType, string pauseTime, string forbiddenTimeStart, string forbiddenTimeStart2, string forbiddenTimeStart3)
        {           
            string strdata = null;
            strdata = string.Format(@"AQ:[MK({0})][DK({1})][RN({2})][S({3})][O({4})][C({5})][F({6})][Q({7})][M({8})][T({9})][D1({10})][D2({11})][D3({12})]", Id, detailId, rules, permession, outType, validateCount, forbiddenTime, holidayOpen, permissionType, pauseTime, forbiddenTimeStart, forbiddenTimeStart2, forbiddenTimeStart3);
            //加校验符
            string  data1 = CRCModbus.CalculateCrc(strdata);
            strdata = strdata + data1;
            return GetSendData(strdata);
        }

        /// <summary>
        /// 下发车辆权限
        /// </summary>
        /// <returns></returns>
        public static string getACData(string s1, string s2, string s3, string s4, string s5, string s6,string s7)
        {
            string data = null;
            data = string.Format(@"AC:[MK({0})][DK({1})][S({2})][Q({3})][D1({4})][D2({5})][C({6})]", s1, s2, s3, s4, s5, s6,s7);
            string data1 = CRCModbus.CalculateCrc(data);
            data = data + data1;
            return GetSendData(data);
        }

        /// <summary>
        /// 下发是否节日
        /// </summary>
        /// <param name="s1"></param>
        /// <param name="s2"></param>
        /// <returns></returns>
        public static string getIVData(string s1, string s2)
        {
            string data = null;
            data = string.Format(@"IV:[F({0})][EK({1})]", s1, s2);
            string data1 = CRCModbus.CalculateCrc(data);
            data = data + data1;
            return GetSendData(data);
        }

        /// <summary>
        /// 下发车辆IC卡关系对照表
        /// </summary>
        /// <returns></returns>
        public static string getICData(string s1, string s2, string s3, string s4, string s5)
        {
            string data = null;
            data = string.Format(@"IC:[MK({0})][DK({1})][S({2})][C({3})][I({4})]", s1, s2, s3, s4, s5);
            string data1 = CRCModbus.CalculateCrc(data);
            data = data + data1;
            return GetSendData(data);
        }

        /// <summary>
        /// 下发车辆身份证关系对照表
        /// </summary>
        /// <returns></returns>
        public static string getDCData(string s1, string s2, string s3, string s4, string s5)
        {
            string data = null;
            data = string.Format(@"DC:[MK({0})][DK({1})][S({2})][C({3})][I({4})]", s1, s2, s3, s4, s5);
            string data1 = CRCModbus.CalculateCrc(data);
            data = data + data1;
            return GetSendData(data);
        }

        /// <summary>
        ///批量下发车辆权限
        /// </summary>
        /// <returns></returns>
        public static string getBACData(string s1, string s2, string s3, string s4, string s5, string s6, string s7)
        {
            string data = null;
            data = string.Format(@"BAC:{{[MK({0})][DK({1})][S({2})][Q({3})][D1({4})][D2({5})][C({6})]}}", s1, s2, s3, s4, s5, s6, s7);
            string data1 = CRCModbus.CalculateCrc(data);
            data = data + data1;
            return GetSendData(data);
        }

        /// <summary>
        ///批量下发车辆IC卡关系对照表
        /// </summary>
        /// <returns></returns>
        public static string getBICData(string s1, string s2, string s3, string s4, string s5)
        {
            string data = null;
            data = string.Format(@"BIC:{{[MK({0})][DK({1})][S({2})][C({3})][I({4})]}}", s1, s2, s3, s4, s5);
            string data1 = CRCModbus.CalculateCrc(data);
            data = data + data1;
            return GetSendData(data);
        }

        /// <summary>
        ///批量下发车辆身份证关系对照表
        /// </summary>
        /// <returns></returns>
        public static string getBDCData(string s1, string s2, string s3, string s4, string s5)
        {
            string data = null;
            data = string.Format(@"BDC:{{[MK({0})][DK({1})][S({2})][C({3})][I({4})]}}", s1, s2, s3, s4, s5);
            string data1 = CRCModbus.CalculateCrc(data);
            data = data + data1;
            return GetSendData(data);
        }

        /// <summary>
        ///开启全速下发模式
        /// </summary>
        /// <returns></returns>
        public static string getFSDBData(string s1)
        {
            string data = null;
            data = string.Format(@"FSDB:[EK({0})]", s1);
            string data1 = CRCModbus.CalculateCrc(data);
            data = data + data1;
            return GetSendData(data);
        }

        /// <summary>
        ///结束全速下发模式
        /// </summary>
        /// <returns></returns>
        public static string getFSDEData(string s1)
        {
            string data = null;
            data = string.Format(@"FSDE:[EK({0})]", s1);
            string data1 = CRCModbus.CalculateCrc(data);
            data = data + data1;
            return GetSendData(data);
        }

        /// <summary>
        ///权限情况查询-车号
        /// </summary>
        /// <returns></returns>
        public static string getPQCData(string s1,string s2)
        {
            string data = null;
            data = string.Format(@"PQC:[EK({0})][C({1})]", s1,s2);
            string data1 = CRCModbus.CalculateCrc(data);
            data = data + data1;
            return GetSendData(data);
        }

        /// <summary>
        ///权限情况查询-IC卡
        /// </summary>
        /// <returns></returns>
        public static string getPQIData(string s1, string s2)
        {
            string data = null;
            data = string.Format(@"PQI:[EK({0})][I({1})]", s1, s2);
            string data1 = CRCModbus.CalculateCrc(data);
            data = data + data1;
            return GetSendData(data);
        }

        /// <summary>
        ///权限情况查询-身份证
        /// </summary>
        /// <returns></returns>
        public static string getPQDData(string s1, string s2)
        {
            string data = null;
            data = string.Format(@"PQD:[EK({0})][I({1})]", s1, s2);
            string data1 = CRCModbus.CalculateCrc(data);
            data = data + data1;
            return GetSendData(data);
        }

        /// <summary>
        ///车号识别车号下发
        /// </summary>
        /// <returns></returns>
        public static string getCNData(string s1, string s2)
        {
            string data = null;
            data = string.Format(@"CN:[EK({0})][C({1})]", s1, s2);
            string data1 = CRCModbus.CalculateCrc(data);
            data = data + data1;
            return GetSendData(data);
        }

        /// <summary>
        ///检查是否存在未出厂记录
        /// </summary>
        /// <returns></returns>
        public static string getHRData(string s1, string s2, string s3)
        {
            string data = null;
            data = string.Format(@"HR:[C({0})][I({1})][R({2})]", s1, s2, s3);
            string data1 = CRCModbus.CalculateCrc(data);
            data = data + data1;
            return GetSendData(data);
        }

        /// <summary>
        ///检查入厂停留时间
        /// </summary>
        /// <returns></returns>
        public static string getSTData(string s1, string s2, string s3)
        {
            string data = null;
            data = string.Format(@"ST:[C({0})][I({1})][R({2})]", s1, s2, s3);
            string data1 = CRCModbus.CalculateCrc(data);
            data = data + data1;
            return GetSendData(data);
        }

        /// <summary>
        ///检查入厂次数限制
        /// </summary>
        /// <returns></returns>
        public static string getSCData(string s1, string s2, string s3)
        {
            string data = null;
            data = string.Format(@"SC:[C{0}][I({1})][C({2})]", s1, s2, s3);
            string data1 = CRCModbus.CalculateCrc(data);
            data = data + data1;
            return GetSendData(data);
        }

        /// <summary>
        ///实时入厂记录上传
        /// </summary>
        /// <returns></returns>
        public static string getURData(string s1, string s2, string s3,string s4)
        {
            string data = null;
            data = string.Format(@"UR:[K({0})][Q({1})][T({2})]{3}", s1, s2, s3,s4);
            string data1 = CRCModbus.CalculateCrc(data);
            data = data + data1;
            return GetSendData(data); 
        }

        /// <summary>
        ///脱机入场记录上传
        /// </summary>
        /// <returns></returns>
        public static string getTRData(string s1, string s2, string s3, string s4)
        {
            string data = null;
            data = string.Format(@"TR:[K({0})][Q({1})][T({2})]{3}", s1, s2, s3, s4);
            string data1 = CRCModbus.CalculateCrc(data);
            data = data + data1;
            return GetSendData(data);
        }

        /// <summary>
        ///时间同步
        /// </summary>
        /// <returns></returns>
        public static string getCDData(string s1, string s2)
        {
            string data = null;
            data = string.Format(@"CD:[EK({0})][D({1})]", s1, s2);
            string data1 = CRCModbus.CalculateCrc(data);
            data = data + data1;
            return GetSendData(data);
        }

        /// <summary>
        ///设置音量
        /// </summary>
        /// <returns></returns>
        public static string getSVData(string s1, string s2)
        {
            string data = null;
            data = string.Format(@"SV:[EK({0})][V({1})]", s1, s2);
            string data1 = CRCModbus.CalculateCrc(data);
            data = data + data1;
            return GetSendData(data);
        }

        /// <summary>
        ///下位机设备心跳
        /// </summary>
        /// <returns></returns>
        public static string getHBData(string s1, string s2)
        {
            string data = null;
            data = string.Format(@"HB:[D({0})]{1}", s1, s2);
            string data1 = CRCModbus.CalculateCrc(data);
            data = data + data1;
            return GetSendData(data);
        }

        /// <summary>
        /// 下发语音提示
        /// </summary>
        /// <param name="s1"></param>
        /// <param name="s2"></param>
        /// <param name="s3"></param>
        /// <returns></returns>
        public static string getVOData(string s1, string s2)
        {
            string data = null;
            data = string.Format(@"VO:[EK({0})][T({1})]", s1, s2);
            string data1 = CRCModbus.CalculateCrc(data);
            data = data + data1;
            return GetSendData(data);
        }

        /// <summary>
        /// 是否开启控制
        /// </summary>
        /// <param name="s1"></param>
        /// <param name="s2"></param>
        /// <param name="s3"></param>
        /// <param name="s4"></param>
        /// <param name="s5"></param>
        /// <returns></returns>
        public static string getOCData(string s1,string s2,string s3,string s4,string s5)
        {
            string data = null;
            data = string.Format(@"OC:[EK({0})][I({1})][U({2})][C({3})][N({4})]", s1, s2,s3,s4,s5);
            string data1 = CRCModbus.CalculateCrc(data);
            data = data + data1;
            return GetSendData(data);
        }

        /// <summary>
        /// 得到发送的数据 
        /// </summary>
        /// <param name="strData"></param>
        /// <returns></returns>
        public static string GetSendData(string strData)
        {
            string strSend = "";
            if (strData != null)
            {
                byte[] strByte = System.Text.ASCIIEncoding.ASCII.GetBytes(strData);
                string str = "";
                for (int i = 0; i < strByte.Length; i++)
                {
                    str += strByte[i].ToString("X") + ",";
                }
                string strSplice = String.Format(",02,{0}03", str);

                strSend = HexStringToASCII(strSplice);
            }
            return strSend;
        }

        /// <summary>
        /// 16进制字符串转化为ASCII
        /// </summary>
        /// <param name="hexstring"></param>
        /// <returns></returns>
        public static string HexStringToASCII(string hexstring)
        {
            int iValue;
            byte[] bs;
            string sValue = "";
            string[] tmpary = hexstring.Trim().Split(',');
            for (int i = 1; i < tmpary.Length; i++)
            {
                if (tmpary[i] != null)
                {
                    iValue = Convert.ToInt32(tmpary[i], 16); //?16进制->10进制
                    bs = System.BitConverter.GetBytes(iValue); //int->byte[]
                    sValue += System.Text.Encoding.ASCII.GetString(bs).Replace("\0", "");//byte[]-> ASCII
                }
            }
            return sValue;
        }

        /// <summary>
        /// 时间转字符串并格式化
        /// </summary>
        /// <param name="Time"></param>
        /// <returns></returns>
        public static string DateTimeToString(DateTime Time)
        {

            string[] time = Time.ToString().Split(' ')[0].Split('/');
            string strTime = null;
            string strTime1 = null;
            string timeDate = Time.ToString().Substring(10).Trim();
            string[] time1 = timeDate.Split(':');
            
            for (int i = 0; i < time.Length; i++)
            {
                if (time[i] != null)
                {
                    //if (Convert.ToInt32(time[i]) < 10) time[i] = "0" + time[i];
                    strTime += time[i];
                }
            }

            for (int j = 0; j < time1.Length; j++)
            {
                if (time1[j] != null)
                {
                    if (Convert.ToInt32(time1[j])<10)
                    {
                        time1[j]="0" + Convert.ToInt32(time1[j]).ToString();
                        strTime1 += time1[j];
                    }
                    else
                    {
                        strTime1 += time1[j];
                    }

                }
            }
            return strTime+strTime1;
        }

        /// <summary>
        /// utf-8转码
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public static string getUTFData(string data)
        {
            if (data!=null)
            {
                 byte[] buffer = Encoding.UTF8.GetBytes(data);
                 data = Encoding.UTF8.GetString(buffer, 0, buffer.Length);              
            }
            return data;           
        }
    }
}
