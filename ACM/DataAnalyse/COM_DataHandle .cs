using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using ACM.BLL.Implement;
using ACM.BLL.Interface;
using ACM.Entity;
using ACM.Tool;
using System.Text.RegularExpressions;
using ACM.SerialPorts;
using System.Windows.Forms;
namespace ACM.DataAnalyse
{
    public static class COM_DataHandle
    {
        public static ICarCardDao cardao = new CarCardDaolmpl();

        public static IMJ_CardNew mjcardnew = new MJ_CardNewDaoImpl();
        //public static IWeight iWeightMater = new WeightImpl();
        readonly static Action<IBrushCardDao, string[], string> orAction = OfflineRecord;  //定义脱机数据保存委托
        /// <summary>
        /// 省份转数字
        /// </summary>
        /// <param name="num"></param>
        /// <returns></returns>
        public static string getCarNoType(string carNo)
        {
            string str;
            switch (carNo)
            {
                case "苏": str = "11";     
                    break;
                case "冀": str = "12";
                    break;
                case "齐": str = "13";
                    break;
                case "辽": str = "14";
                    break;
                case "黑": str = "15";
                    break;
                case "吉": str = "16";
                    break;
                case "陇": str = "17";
                    break;
                case "青": str = "18";
                    break;
                case "豫": str = "19";
                    break;
                case "鄂": str = "20";
                    break;
                case "湘": str = "21";
                    break;
                case "赣": str = "22";
                    break;
                case "浙": str = "23";
                    break;
                case "粤": str = "24";
                    break;
                case "滇": str = "25";
                    break;
                case "福": str = "26";
                    break;
                case "台": str = "27";
                    break;
                case "琼": str = "28";
                    break;
                case "晋": str = "29";
                    break;
                case "川": str = "30";
                    break;
                case "陕": str = "31";
                    break;
                case "黔": str = "32";
                    break;
                case "皖": str = "33";
                    break;
                case "渝": str = "34";
                    break;
                case "京": str = "35";
                    break;
                case "沪": str = "36";
                    break;
                case "津": str = "37";
                    break;
                case "桂": str = "38";
                    break;
                case "蒙": str = "39";
                    break;
                case "藏": str = "40";
                    break;
                case "新": str = "41";
                    break;
                case "宁": str = "42";
                    break;
                default: str = "43";           
                    break;      
            }
            return str;
        }
        /// <summary>
        /// 数字转省份
        /// </summary>
        /// <param name="num"></param>
        /// <returns></returns>
        public static string getCarNoOne(string num)
        {
            string str;
            switch (num)
            {
                case "11": str = "苏";
                    break;
                case "12": str = "冀";
                    break;
                case "13": str = "齐";
                    break;
                case "14": str = "辽";
                    break;
                case "15": str = "黑";
                    break;
                case "16": str = "吉";
                    break;
                case "17": str = "陇";
                    break;
                case "18": str = "青";
                    break;
                case "19": str = "豫";
                    break;
                case "20": str = "鄂";
                    break;
                case "21": str = "湘";
                    break;
                case "22": str = "赣";
                    break;
                case "23": str = "浙";
                    break;
                case "24": str = "粤";
                    break;
                case "25": str = "滇";
                    break;
                case "26": str = "福";
                    break;
                case "27": str = "台";
                    break;
                case "28": str = "琼";
                    break;
                case "29": str = "晋";
                    break;
                case "30": str = "川";
                    break;
                case "31": str = "陕";
                    break;
                case "32": str = "黔";
                    break;
                case "33": str = "皖";
                    break;
                case "34": str = "渝";
                    break;
                case "35": str = "京";
                    break;
                case "36": str = "沪";
                    break;
                case "37": str = "津";
                    break;
                case "38": str = "桂";
                    break;
                case "39": str = "蒙";
                    break;
                case "40": str = "藏";
                    break;
                case "41": str = "新";
                    break;
                case "42": str = "宁";
                    break;
                default: str = "无";
                    break;
            }
            return str;
        }
        public static void getType(Byte[] dateByte)
        {
            if (dateByte != null)
            {
                string strData1 = System.Text.ASCIIEncoding.ASCII.GetString(dateByte).Replace("\0", "").Trim();
                string strData = strData1.Substring(1,strData1.Length-2);
                switch (strData.Substring(0, 2))
                {
                    case "SI":
                        {
                            PlankId p = new PlankId();
                            //p.BanId = Convert.ToInt32(strData.Substring(3, 2));
                            //p.Status = strData.Substring(7,1);
                        }
                        break;
                    case "RI":
                        {
                            //string status = strData.Substring(7,1);
                        }
                        break;
                    case "AC":
                        {
                            MJ_CardNew s = new MJ_CardNew();
                            string acS = strData.Substring(strData.Length - 1, 1 );
                            if (acS == "S")
                            {
                                Regex reg = new Regex(@"\(([^)]*)\)");
                                foreach (Match m in reg.Matches(strData))
                                {
                                    string ss = m.Value;
                                    int g1 = ss.IndexOf('(');
                                    int g2 = ss.IndexOf(')');
                                    string regw = ss.Substring(g1 + 1, g2 - g1 - 1);
                                    s.ID = Convert.ToInt32(regw);
                                }
                                mjcardnew.updateFlag2(s);
                            }
                            //s.BanId = Convert.ToInt32(strData.Substring(4, 2));
                            //int g1 = strData.IndexOf('(');
                            //int g2 = strData.IndexOf(')');
                            //s.IntId = Convert.ToInt32(strData.Substring(g1+1, (g2-g1-1)));
                            //s.Status = strData.Substring(strData.Length-1,1);
                        }
                        break;
                    case "UR":
                        {
                            try
                            {
                                SwipCard sc = new SwipCard();
                                sc.BanId = Convert.ToInt32(strData.Substring(4, 2));
                                int intId;
                                int LimitId;
                                string GoCity;
                                int num = 0;
                                Regex reg = new Regex(@"\(([^)]*)\)");
                                foreach (Match m in reg.Matches(strData))
                                {
                                    string ss = m.Value;
                                    int g1 = ss.IndexOf('(');
                                    int g2 = ss.IndexOf(')');
                                    string regw = ss.Substring(g1 + 1, g2 - g1 - 1);
                                    if (num == 0)
                                    {
                                        sc.KeyId = Convert.ToInt32(regw);
                                        num = num + 1;
                                    }
                                    else if (num == 1)
                                    {
                                        sc.LimitId = Convert.ToInt32(regw);
                                        num = num + 1;
                                    }
                                    else if (num == 2)
                                    {
                                        sc.GoCity = regw;
                                    }

                                }
                                sc.swipTime = DateTime.Now;


                                //插入本地刷卡表中,成功后

                                if (mjcardnew.insert_SwipCard(sc))
                                {
                                    //GolCom._weightMater1.SendCode(Conversion.setSound("3"));
                                    if (sc.BanId.ToString().PadLeft(2, '0')=="01")
                                    {
                                        GolCom._weightMater1.SendCode(Conversion.SwipCardRealTime(sc.KeyId, sc.LimitId, sc.GoCity, "S"));
                                    }
                                    else if (sc.BanId.ToString().PadLeft(2, '0') == "02")
                                    {
                                        GolCom._weightMater2.SendCode(Conversion.SwipCardRealTime(sc.KeyId, sc.LimitId, sc.GoCity, "S"));
                                    }
                                    
                                }
                                else
                                {
                                    if (sc.BanId.ToString().PadLeft(2, '0') == "01")
                                    {
                                        GolCom._weightMater1.SendCode(Conversion.SwipCardRealTime(sc.KeyId, sc.LimitId, sc.GoCity, "F"));
                                    }
                                    else if (sc.BanId.ToString().PadLeft(2, '0') == "02")
                                    {
                                        GolCom._weightMater2.SendCode(Conversion.SwipCardRealTime(sc.KeyId, sc.LimitId, sc.GoCity, "F"));
                                    }
                                }

                                //MessageBox.Show("刷卡成功");
                            }
                            catch (Exception)
                            {
                                
                            }
                            

                        }
                        break;
                    case "TR":
                        { 
                        
                        }
                        break;
                    case "CD":
                        {
                            MessageBox.Show("时间成功");
                            //PlankId p = new PlankId();
                            //p.BanId = Convert.ToInt32(strData.Substring(3, 2));
                            //p.Status = strData.Substring(strData.Length-1,1);
                        }
                        break;
                    case "SV":
                        {
                            //MessageBox.Show("音量成功");
                            //PlankId p = new PlankId();
                            //p.BanId = Convert.ToInt32(strData.Substring(3, 2));
                            //p.Status = strData.Substring(strData.Length - 1, 1);
                        }
                        break;
                    case "HB":
                        {
                            PlankId p = new PlankId();
                            //p.BanId = Convert.ToInt32(strData.Substring(3,2)) ;
                            //int g1 = strData.IndexOf('(');
                            //int g2 = strData.IndexOf(')');

                            //p.heartTime = Convert.ToDateTime(strData.Substring(g1 + 1, g2 - g1 - 1));
                        }
                        break;
                    case "FSDB":
                        {
                            PlankId p = new PlankId();
                            //p.BanId = Convert.ToInt32(strData.Substring(5, 2));
                            //p.Status = strData.Substring(strData.Length - 1, 1);
                        }
                        break;
                    case "FSDE":
                        {
                            PlankId p = new PlankId();
                            //p.BanId = Convert.ToInt32(strData.Substring(5, 2));
                            //strData.Substring(strData.Length - 1, 1);
                        }
                        break;
                }


            }
        }

        /// <summary>
        /// 控制板数据处理
        /// </summary>
        /// <param name="data"></param>
        public static void Receive_Data_PCB(Byte[] dataByte, string OutOrIn)
        {
            string error = null;
            try
            {
                if (dataByte != null)
                {
                    string read = null;
                    string strData = System.Text.ASCIIEncoding.ASCII.GetString(dataByte).Replace("\0", "");
                    if (strData.Length < 25)
                    {
                        read = strData.Replace(Environment.NewLine, "");
                        if (read.Length == 8)
                        {
                            GlobalVariate.SetResult(read, OutOrIn);
                            if (OutOrIn == "OUT")
                            {
                                if (read == "SUCCEED!" || read == "CONTAIN!")
                                {
                                    GlobalVariate.HandleResultFlag_Out = 1;
                                }
                                else
                                {
                                    GlobalVariate.HandleResultFlag_Out = 0;
                                }
                            }
                            else
                            {
                                if (read == "SUCCEED!" || read == "CONTAIN!")
                                {
                                    GlobalVariate.HandleResultFlag_In = 1;
                                }
                                else
                                {
                                    GlobalVariate.HandleResultFlag_In = 0;
                                }
                            }
                        }
                        else if (read.Length == 9)
                        {
                            read = read.Replace("!", "");
                            CarCardVO cvo = cardao.selectCardNO_Info(read);
                            if (cvo != null)
                            {
                                string data = Convert.ToString(1);
                                Send_Data_OutOrInPCB(data,OutOrIn);
                                SaveData(read, OutOrIn);
                            }
                        }
                    }
                    else
                    {
                        IBrushCardDao creditdao = new BrushCardDaolmpl();
                        int indexStart = strData.IndexOf("+") + 1;
                        int indexEnd = strData.IndexOf("!");
                        int count = Convert.ToInt32(strData.Substring(indexStart, indexEnd - indexStart));
                        error = strData.Substring(indexStart, indexEnd - indexStart);
                        string[] dataResult = strData.Substring(0, indexStart - 1).Replace("\r", "").Split('\n').Where(s => !string.IsNullOrEmpty(s)).ToArray();
                        if (count == dataResult.Length)
                        {
                            Send_Data_OutOrInPCB("1", OutOrIn);
                            orAction.BeginInvoke(creditdao, dataResult, OutOrIn, null, null); //使用线程进行脱机记录保存
                        }
                        else
                        {
                            Send_Data_OutOrInPCB("!!!!!!!!", OutOrIn);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Log.WriteLogFile(error);
                Log.WriteLogTxt(ex, "");
            }
        }


        /// <summary>
        /// 发送数据到PCB板出口或者入口
        /// </summary>
        /// <returns></returns>
        public static bool Send_Data_OutOrInPCB(string data, string OutOrIn)
        {
            bool flag = false;
            try
            {
                SerialPort PCB_SerialPort = ((OutOrIn == "OUT") ? (GlobalVariate.PCB_OutSerialPort) : (GlobalVariate.PCB_InSerialPort));
                if (PCB_SerialPort != null)
                {
                    if (!PCB_SerialPort.IsOpen)
                    {
                        PCB_SerialPort.Open();
                        if(OutOrIn == "OUT")  GlobalVariate.PCB_OutSerialPort = PCB_SerialPort;
                        else  GlobalVariate.PCB_InSerialPort = PCB_SerialPort;
                    }
                    data = data + Environment.NewLine; //加换行标志
                    ////data = data + "\r\n";
                    PCB_SerialPort.Write(data);
                    flag = true;
                }
            }
            catch (Exception ex)
            {
                Log.WriteLogTxt(ex, "");
            }
            return flag;
        }

        /// <summary>
        /// 发送数据到PCB板
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public static void Send_Data_PCB(string data,string OutOrIn)
        {
            try
            {
                data = data + Environment.NewLine; //加换行标志
                SerialPort PCB_OutSerialPort = GlobalVariate.PCB_OutSerialPort;
                SerialPort PCB_InSerialPort = GlobalVariate.PCB_InSerialPort;
                if (PCB_OutSerialPort != null && OutOrIn == "OUT")
                {
                    if (!PCB_OutSerialPort.IsOpen)
                    {
                        PCB_OutSerialPort.Open();
                        GlobalVariate.PCB_OutSerialPort = PCB_OutSerialPort;
                    }
                    PCB_OutSerialPort.Write(data);
                }

                if (PCB_InSerialPort != null && OutOrIn == "IN")
                {
                    if (!PCB_InSerialPort.IsOpen)
                    {
                        PCB_InSerialPort.Open();
                        GlobalVariate.PCB_InSerialPort = PCB_InSerialPort; 
                    }
                    PCB_InSerialPort.Write(data);
                }
            }
            catch (Exception ex)
            {
                Log.WriteLogTxt(ex, "");
            }
            //return flag;
        }

        /// <summary>
        /// 脱机数据记录保存
        /// </summary>
        /// <param name="creditdao"></param>
        /// <param name="dataResult"></param>
        private static void OfflineRecord(IBrushCardDao creditdao, string[] dataResult, string OutOrIn)
        {
            if (creditdao != null && dataResult != null)
            {
                for (int i = 0; i < dataResult.Length; i++)
                {
                    string strCard = dataResult[i].Substring(0, 8);
                    string strTime = dataResult[i].Substring(9, 14);
                    DateTime time = Conversion.StringToDateTime(strTime);
                    BurshCardVO creditCard = new BurshCardVO()
                    {
                        CardNO = strCard,
                        Attribute = ((OutOrIn == "OUT") ? (GlobalVariate.OutDoorFlag) : (GlobalVariate.InDoorFlag)),
                        CreditCardTime = time.ToString()
                    };
                    bool result = creditdao.insert_Info(creditCard);
                }
            }
        }


        #region 刷卡记录保存


        /// <summary>
        /// 刷卡记录保存数据到数据库
        /// </summary>
        public static void SaveData(string date, string OutOrIn)
        {
            bool flag = false;
            IBrushCardDao creditdao = new BrushCardDaolmpl();
            if (date.Length == 8)
            {
                BurshCardVO creditCard = new BurshCardVO()
                {
                    CardNO = date,
                    Attribute = ((OutOrIn == "OUT") ? (GlobalVariate.OutDoorFlag) : (GlobalVariate.InDoorFlag)),
                    CreditCardTime = DateTime.Now.ToString()
                };
                flag = creditdao.insert_Info(creditCard);
            }
        }

        #endregion




        /// <summary>
        /// 更新数据到下位机
        /// </summary>
        public static void UpdateData()
        {
            GlobalVariate.SetResult(null,"OUT");
            GlobalVariate.SetResult(null,"IN");
            GlobalVariate.SetCardInfo(null, "OUT");
            GlobalVariate.SetCardInfo(null, "IN");
            ICarCardDao cardao = new CarCardDaolmpl();
            IList<CarCardVO> list = cardao.selectUpdate_Info();
            IList<CarCardVO> outList = new List<CarCardVO>();
            IList<CarCardVO> inList = new List<CarCardVO>();
            SerialPort myOutSerialPort = GlobalVariate.PCB_OutSerialPort;
            SerialPort myInSerialPort = GlobalVariate.PCB_InSerialPort;
            try
            {
                if (myOutSerialPort != null)
                {
                    if (!myOutSerialPort.IsOpen)
                    {
                        myOutSerialPort.Open();
                        GlobalVariate.PCB_OutSerialPort = myOutSerialPort;
                    }
                }

                if (myInSerialPort != null)
                {
                    if (!myInSerialPort.IsOpen)
                    {
                        myInSerialPort.Open();
                        GlobalVariate.PCB_InSerialPort = myInSerialPort;
                    }
                }

                for (int i = 0; i < list.Count; i++)
                {
                    string data = Conversion.SendCardInfo(list[i]);
                    if (Conversion.getFlag(list[i].IssuingCardFlag, GlobalVariate.OutDoorFlag) == 0)
                    {
                        GlobalVariate.SetCardInfo(list[i].CardNO.Replace(" ", ""),"OUT");
                        outList.Add(list[i]);
                        COM_DataHandle.Send_Data_PCB(data, "OUT");
                        System.Threading.Thread.Sleep(200);
                    }
                    if (Conversion.getFlag(list[i].IssuingCardFlag, GlobalVariate.InDoorFlag) == 0)
                    {
                        GlobalVariate.SetCardInfo(list[i].CardNO.Replace(" ", ""),"IN");
                        inList.Add(list[i]);
                        COM_DataHandle.Send_Data_PCB(data, "IN");
                        System.Threading.Thread.Sleep(200);
                    }
                }
                ReviseFKFlag(outList, "OUT");
                ReviseFKFlag(inList, "IN");
            }
            catch (Exception ex)
            {
                Log.WriteLogTxt(ex, "");
            }
        }



        /// <summary>
        /// 修改发卡标记位
        /// </summary>
        public static void ReviseFKFlag(IList<CarCardVO> list, string OutOrIn)
        {
            if (list != null)
            {
                string outCrdIf = GlobalVariate.GetCardInfo("OUT");
                string inCrdIf = GlobalVariate.GetCardInfo("IN");
                //string[] OutCardInfo = GlobalVariate.GetOutCardInfo.Split(' ').Where(s => !string.IsNullOrEmpty(s)).ToArray();
                //string[] InCardInfo = GlobalVariate.GetOutCardInfo.Split(' ').Where(s => !string.IsNullOrEmpty(s)).ToArray();
                if (OutOrIn == "OUT" && GlobalVariate.GetResult(OutOrIn) != null && outCrdIf != null)
                {
                    string[] OutCardInfo = outCrdIf.Split(' ').Where(s => !string.IsNullOrEmpty(s)).ToArray();
                    string[] result = GlobalVariate.GetResult(OutOrIn).Split(' ').Where(s => !string.IsNullOrEmpty(s)).ToArray();
                    if (OutCardInfo != null && result != null && (result.Length == OutCardInfo.Length))
                    {
                        for (int i = 0; i < OutCardInfo.Length; i++)
                        {
                            list[i].IssuingCardFlag = Conversion.setFlag((result[i] == "SUCCEED!") ? 1 : 0, list[i].IssuingCardFlag, GlobalVariate.OutDoorFlag);
                            list[i].State = Conversion.setFlag((result[i] == "SUCCEED!") ? 1 : 0, list[i].State, GlobalVariate.OutDoorFlag);
                            cardao.update_Info(list[i]);
                            System.Threading.Thread.Sleep(5);
                        }
                    }
                }
                if (OutOrIn == "IN" && GlobalVariate.GetResult(OutOrIn) != null && inCrdIf != null)
                {
                    string[] InCardInfo = inCrdIf.Split(' ').Where(s => !string.IsNullOrEmpty(s)).ToArray();
                    string[] result = GlobalVariate.GetResult(OutOrIn).Split(' ').Where(s => !string.IsNullOrEmpty(s)).ToArray();
                    if (InCardInfo != null && result != null && (result.Length == InCardInfo.Length))
                    {
                        if (InCardInfo != null && result != null && (result.Length == InCardInfo.Length))
                        {
                            for (int i = 0; i < InCardInfo.Length; i++)
                            {
                                list[i].IssuingCardFlag = Conversion.setFlag((result[i] == "SUCCEED!") ? 1 : 0, list[i].IssuingCardFlag, GlobalVariate.InDoorFlag);
                                list[i].State = Conversion.setFlag((result[i] == "SUCCEED!") ? 1 : 0, list[i].State, GlobalVariate.InDoorFlag);
                                cardao.update_Info(list[i]);
                                System.Threading.Thread.Sleep(5);
                            }
                        }
                    }
                }
            }
        }

        /// <summary>
        ///挂失修改状态标志位
        /// </summary>
        public static void ReviseLostStateFlag()
        {
            IList<CarCardVO> listLost = cardao.selectLostCard_Info();
           
            if (listLost != null)
            {
                for (int i = 0; i < listLost.Count; i++)
                {
                    if (Conversion.getFlag(listLost[i].CardLostFlag, GlobalVariate.OutDoorFlag) == 1 && Conversion.getFlag(listLost[i].State, GlobalVariate.OutDoorFlag) == 1)
                    {
                        listLost[i].State = Conversion.setFlag(0, listLost[i].State, GlobalVariate.OutDoorFlag);
                        cardao.update_Info(listLost[i]);
                    }
                    if (Conversion.getFlag(listLost[i].CardLostFlag, GlobalVariate.InDoorFlag) == 1 && Conversion.getFlag(listLost[i].State, GlobalVariate.InDoorFlag) == 1)
                    {
                        listLost[i].State = Conversion.setFlag(0, listLost[i].State, GlobalVariate.InDoorFlag);
                        cardao.update_Info(listLost[i]);
                    }
                }
            }
        }

        /// <summary>
        ///注销修改状态标志位
        /// </summary>
        public static void ReviseCancelStateFlag()
        {
            IList<CarCardVO> listCancel = cardao.selectCancelCard_Info();
            if (listCancel != null)
            {
                for (int i = 0; i < listCancel.Count; i++)
                {
                    if (Conversion.getFlag(listCancel[i].CancelFlag, GlobalVariate.OutDoorFlag) == 1 && Conversion.getFlag(listCancel[i].State, GlobalVariate.OutDoorFlag) == 1)
                    {
                        listCancel[i].State = Conversion.setFlag(0, listCancel[i].State, GlobalVariate.OutDoorFlag);
                        cardao.update_Info(listCancel[i]);
                    }
                    if (Conversion.getFlag(listCancel[i].CancelFlag, GlobalVariate.InDoorFlag) == 1 && Conversion.getFlag(listCancel[i].State, GlobalVariate.InDoorFlag) == 1)
                    {
                        listCancel[i].State = Conversion.setFlag(0, listCancel[i].State, GlobalVariate.InDoorFlag);
                        cardao.update_Info(listCancel[i]);
                    }
                }
            }
        }
        /// <summary>
        ///解挂修改状态标志位
        /// </summary>
        public static void ReviseFoundStateFlag()
        {
            IList<CarCardVO> listFound = cardao.selectAbnormalCard_Info();
            if (listFound != null)
            {
                for (int i = 0; i < listFound.Count; i++)
                {
                    if (Conversion.getFlag(listFound[i].State, GlobalVariate.OutDoorFlag) == 0 && Conversion.getFlag(listFound[i].CardLostFlag, GlobalVariate.OutDoorFlag) == 0)
                    {
                        listFound[i].State = Conversion.setFlag(1, listFound[i].State, GlobalVariate.OutDoorFlag);
                        cardao.update_Info(listFound[i]);
                    }
                    if (Conversion.getFlag(listFound[i].State, GlobalVariate.InDoorFlag) == 0 && Conversion.getFlag(listFound[i].CardLostFlag, GlobalVariate.InDoorFlag) == 0)
                    {
                        listFound[i].State = Conversion.setFlag(1, listFound[i].State, GlobalVariate.InDoorFlag);
                        cardao.update_Info(listFound[i]);
                    }
                }
            }

        }

    }
}
