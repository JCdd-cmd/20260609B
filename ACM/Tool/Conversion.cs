using System;
using ACM.Entity;
using System.IO;
using System.Text;
using ACM.BLL.Interface;
namespace ACM.Tool
{
    public static class Conversion
    {
        
        /// <summary>
        /// 给下位机发送的车卡信息  如根据对象得到 卡信息 ：  FD9DD918,20180320
        /// </summary>
        /// <param name="carcard"></param>
        /// <returns></returns>
        public static string SendCardInfo(CarCardVO carcard)
        {
            string data = null;
            if (carcard != null)
            {
                string cardNo = carcard.CardNO.Replace(" ", "");
                string endTime = carcard.EndTime.ToString();
                //将时间2017/9/6 11：22：28 转化为 20170906 格式
                string[] time = endTime.Split(' ')[0].Split('/');
                string strTime = null;
                for (int i = 0; i < time.Length; i++)
                {
                    if (time[i] != null)
                    {
                        if (Convert.ToInt32(time[i]) < 10) time[i] = "0" + time[i];
                        strTime += time[i];
                    }
                }
                data = String.Format("{0},{1}", cardNo, strTime);
            }
            return data;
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
                    sValue += System.Text.Encoding.ASCII.GetString(bs).Replace("\0","");//byte[]-> ASCII
                }
            }

            return sValue;
        }

        /// <summary>
        /// 时间格式转换为字符串格式
        /// </summary>
        /// <param name="Time"></param>
        /// <returns></returns>
        public static string DateTimeToString(DateTime Time)
        {

            string[] time = Time.ToString().Split(' ')[0].Split('/');
            string strTime = null;
            for (int i = 0; i < time.Length; i++)
            {
                if (time[i] != null)
                {
                    if (Convert.ToInt32(time[i]) < 10) time[i] = "0" + time[i];
                    strTime += time[i];
                }
            }
            return strTime;
        }
        /// <summary>
        /// 字符串格式转换为时间格式
        /// </summary>
        /// <returns></returns>
        public static DateTime StringToDateTime(string strTime)
        {
            DateTime Time = DateTime.Now;
            try
            {
                if (strTime.Length == 14)
                {
                    Time = Convert.ToDateTime(String.Format("{0}-{1}-{2} {3}:{4}:{5}", strTime.Substring(0, 4), strTime.Substring(4, 2), strTime.Substring(6, 2), strTime.Substring(8, 2), strTime.Substring(10, 2), strTime.Substring(12, 2)));
                }
            }
            catch (Exception ex)
            {
                Log.WriteLogTxt(ex, "");
            }
            return Time;
        }

       
        /// <summary>
        /// 根据PCB板的数据，修改对应的标记位  
        /// </summary>
        /// <param name="data"></param>
        /// <param name="DoorInfo"></param>
        /// DoorInfo = "F1_OUT";  1#门出口
        /// DoorInfo = "F1_IN";   1#门入口
        /// data 等于0或1
        /// <returns></returns>
        public static string setFlag(int data, string startFlag, string DoorInfo)
        {

            string endFlagh = "";
            if ((data == 0 || data == 1) && startFlag != null && DoorInfo != null)
            {
                char[] strR = new char[startFlag.Length];
                int DoorID = Convert.ToInt32(DoorInfo.Substring(1, 1));
                int OutOrIn = ((DoorInfo.Substring(3) == "OUT") ? 0 : 1);
                if (DoorID > 4) return "00000000";
                strR = startFlag.ToCharArray();
                strR[startFlag.Length - (2 * DoorID + OutOrIn) + 1] = ((data == 1) ? '1' : '0');
                for (int i = 0; i < strR.Length; i++)
                {
                    endFlagh += strR[i].ToString();
                }
            }
            else return "00000000";
            return endFlagh;
        }

        /// <summary>
        /// 得到对应标志位的值
        /// </summary>
        /// <param name="strFlag"></param>
        /// <param name="DoorInfo"></param>
        /// <returns></returns>
        public static int getFlag(string strFlag, string DoorInfo)
        {
            int IntR = -1;
            if (strFlag != null && DoorInfo != null)
            {
                int DoorID = Convert.ToInt32(DoorInfo.Substring(1, 1));
                int OutOrIn = ((DoorInfo.Substring(3) == "OUT") ? 0 : 1);
                if (DoorID > 4) return 0;
                IntR = Convert.ToInt32(strFlag[strFlag.Length - (2 * DoorID + OutOrIn) + 1].ToString());
            }
            else return 0;
            return IntR;
        }


        /// <summary>
        /// 将图片转化为二进制存储
        /// </summary>
        /// <param name="ImagePath"></param>
        /// <returns></returns>
        public static byte[] ImageToByte(string ImagePath)
        {
            FileStream fImageFile = new FileStream(ImagePath, FileMode.Open);
            byte[] fImageByte = new byte[(int)fImageFile.Length];
            fImageFile.Read(fImageByte, 0, fImageByte.Length);
            fImageFile.Close();
            return fImageByte;
        }


        /// <summary>
        /// 清空缓存的图片文件
        /// </summary>
        /// <param name="dir"></param>
        public static void DeleteFolder(string dir)
        {
            try
            {
                foreach (string d in Directory.GetFileSystemEntries(dir))
                {
                    if (File.Exists(d))
                    {
                        FileInfo fi = new FileInfo(d);
                        if (fi.Attributes.ToString().IndexOf("ReadOnly") != -1)
                            fi.Attributes = FileAttributes.Normal;
                        File.Delete(d);//直接删除其中的文件  
                    }
                    else
                    {
                        DirectoryInfo d1 = new DirectoryInfo(d);
                        if (d1.GetFiles().Length != 0)
                        {
                            DeleteFolder(d1.FullName);////递归删除子文件夹
                        }
                        Directory.Delete(d);
                    }
                }
            }
            catch (Exception ex)
            {

                Log.WriteLogTxt(ex,"");
            }
            
        } 
 

        /// <summary>
        /// 配置板子ID
        /// </summary>
        /// <param name="plankId"></param>
        /// <returns>SI:{11}</returns>
        public static string ConfigPlank(string plankId)
        {
            string data = null;
            if (plankId != "")
            {
                data = string.Format(@"SI:{{{0}}}",plankId);
            }
            return GetSendData(data);
        }

        
        /// <summary>
        /// 重置板子ID
        /// </summary>
        /// <param name="plankId"></param>
        /// <returns>RI:{11}</returns>
        public static string ResetPlank(string plankId)
        {
            string data = null;
            if (plankId != "")
            {
                data = string.Format(@"RI:{{{0}}}", plankId);
            }
            return GetSendData(data);
        }

        /// <summary>
        /// 发卡
        /// </summary>
        /// <param name="carcard"></param>
        /// <returns>AC:[K(12)][S(????????)][E(123AD)][R(????????)][D(20180413)][C1(??A5DOK8)][C2(??A1234)][C3(??L1234)]</returns>
        public static string SendCard(MJ_CardNew carcard)
        {
            string data = null;
            if (carcard != null)
            {
                int intId = carcard.ID;

                string phySicNo = carcard.IDNO;
                string identiy;
                if (carcard.IdentityNO.Length == 18)
                {
                     identiy = carcard.IdentityNO;
                }
                else
                {
                     identiy = "";
                }

                //string endTime = Convert.ToDateTime(carcard.EndDate).ToString("yyyyMMddhhmm");

                string endTime = carcard.EndDate;
                
                string carNo1 = StringToUnicode(carcard.CarNO1);
                
                
                string carNo2 = carcard.CarNO2;
                string carNo3 = carcard.CarNO3;
                data = string.Format(@"AC:[K({0})][S({1})][E({2})][R({3})][D({4})][C1({5})][C2({6})][C3({7})]", intId, "Y", phySicNo, identiy, endTime, carNo1, carNo2, carNo3);
           
            }


            return GetSendData(data);
        }

        /// <summary>
        /// 刷卡(实时)
        /// </summary>
        /// <param name="intId"></param>
        /// <param name="limitId"></param>
        /// <param name="inputWay"></param>
        /// <returns>
        /// </returns>
        //UR:[K(12)][Q(12)][T(sfz)]:S
        //UR:[K(12)][Q(12)][T(sfz)]:F

        public static string SwipCardRealTime(int intId,int limitId,string inputWay,string result)
        {
            string data = null;
            data = string.Format(@"UR:[K({0})][Q({1})][T({2})]:{3}", intId,limitId,inputWay,result);
            string oneLine = GetSendData(data);
            return oneLine;
        }
        


        /// <summary>
        /// 刷卡(脱机)
        /// </summary>
        /// <param name="intId"></param>
        /// <param name="limitId"></param>
        /// <returns>
        /// </returns>
        //TR:{[K(12)][Q(12)]}{[K(12)][Q(12)]}:S
        //TR:{[K(12)][Q(12)]}{[K(12)][Q(12)]}:F
        public static string SwipCardOffLine(int intId,int limitId,string result)
        {
            string data = null;
            data = string.Format(@"TR:{{[K({0})][Q({1})]}}{{[K({2})][Q({3})]}}:{4}", intId, limitId, intId, limitId, result);
            string oneLine = GetSendData(data);
            return oneLine;
        }



        /// <summary>
        /// 修改门禁板卡日期
        /// </summary>
        /// <param name="mjTime"></param>
        /// <returns> CD:[D(20180413151305)]</returns>
        public static string UpdateTimeMj(DateTime mjTime)
        {
            string data = null;
            data = string.Format(@"CD:[D({0})]",mjTime.ToString("yyyyMMddHHmmss"));
            return GetSendData(data);
        }

        /// <summary>
        /// 设置音量
        /// </summary>
        /// <param name="voice"></param>
        /// <returns>SV[8]</returns>
        public static string setSound(string voice)
        {
            string data = null;
            data = string.Format(@"SV[{0}]", voice);
            return GetSendData(data);
        }


        /// <summary>
        /// 心跳
        /// </summary>
        /// <param name="hTime"></param>
        /// <returns>HB[D(20180413152143)]</returns>
        public static string heartBeat(DateTime hTime)
        {
            string data = null;
            data = string.Format(@"HB[D({0})]", hTime.ToString("yyyyMMddHHmmss"));
            return GetSendData(data);
        }


        /// <summary>
        /// 全速下载开始
        /// </summary>
        /// <returns></returns>
        public static string downLoadStart()
        {
            string data = null;
            data = "FSDB";
            string oneLine =GetSendData(data);
            string twoLine = GetSendData("FSDB:{R}");
            return oneLine + "\r\n" + twoLine;
        }


        /// <summary>
        /// 全速下载结束
        /// </summary>
        /// <param name="plankId"></param>
        /// <returns></returns>
        public static string downLoadEnd(string plankId)
        {
            string data = null;
            data = "FSDE";
            string oneLine = GetSendData(data);
            string twoLine = GetSendData(string.Format(@"FSDE{{{0}}}:S",plankId));
            return oneLine + "\r\n" + twoLine;
        }


        /// <summary>
        /// 字符串转Unicode码
        /// </summary>
        /// <returns>The to unicode.</returns>
        /// <param name="value">Value.</param>
        public static string StringToUnicode(string value)
        {
            byte[] bytes = Encoding.Unicode.GetBytes(value);
            StringBuilder stringBuilder = new StringBuilder();
            for (int i = 0; i < bytes.Length; i += 2)
            {
                // 取两个字符，每个字符都是右对齐。
                stringBuilder.AppendFormat("u{0}{1}", bytes[i + 1].ToString("x").PadLeft(2, '0'), bytes[i].ToString("x").PadLeft(2, '0'));
            }
            return stringBuilder.ToString();
        }

        /// <summary>
        /// Unicode转字符串
        /// </summary>
        /// <returns>The to string.</returns>
        /// <param name="unicode">Unicode.</param>
        public static string UnicodeToString(string unicode)
        {
            string resultStr = "";
            string[] strList = unicode.Split('u');
            for (int i = 1; i < strList.Length; i++)
            {
                resultStr += (char)int.Parse(strList[i], System.Globalization.NumberStyles.HexNumber);
            }
            return resultStr;
        }
    }
}
