
using LTN.CS.BLHardSDK.SDKInterface;
using LTN.CS.BLHardSDK.Tool;
using System;
using System.Linq;
using System.Text;
using System.Threading;

namespace LTN.CS.BLHardSDK.ICSDK
{
    public class ICOperateImpl : IICOperate
    {
        private readonly static IICOperate ICAPI = new ICOperateImpl();
        public static IICOperate CreateInstance() { return ICAPI; }


        private readonly Byte[] KEY = { 0xff, 0xff, 0xff, 0xff, 0xff, 0xff };

        public Thread _parsingThread;    //开寻卡线程

        /// <summary>
        /// 通讯设备标识符
        /// </summary>
        public static int icdevnew;

        private bool m_IsTryToClosePort = false;// 准备关闭串口=true
        private bool m_Isoperateflag = false;// 准备关闭串口=true
        public bool iccadflag;
        /// <summary>
        /// 状态
        /// </summary>
        public static Int16 stnew;
        /// <summary>
        /// 状态
        /// </summary>
        public static Int16 sttnew;

        /// <summary>
        /// 状态
        /// </summary>
        public static int stuts;

        public string resultnew;
        public string centerdata;

        /// <summary>
        /// 获取身份证全部信息包括照片（照片路径D:\ZP.bmp）
        /// </summary>
        /// <param name="port"></param>
        /// <returns></returns>
        //public CA_IdentityBasic_Info GetIDCardInfoAllAndPhoto(int port)
        //{
        //    CA_IdentityBasic_Info IdentityBasicInfo = new CA_IdentityBasic_Info();
        //    int icdev = -1;
        //    port = port - 1;
        //    string result = null;
        //    try
        //    {
        //        icdev = ICSDK.device_open(port, 115200);
        //        if (icdev > 0)
        //        {
        //            //byte[] msr = new byte[1024];
        //            //int rs = ICSDK.IDCard_ReadCard(icdev, msr);
        //            byte[] message = new byte[1024];
        //            string bmpPath = @"D:\ZP.bmp";
        //            byte[] photoPath = Encoding.Default.GetBytes(bmpPath);
        //            int rs = ICSDK.IDCard_ReadCard_Extra(icdev, photoPath, message);
        //            result = Encoding.Default.GetString(message).TrimEnd('\0');
        //            if (rs == 0)
        //            {
        //                for (int i = 0; i < 10; i++)
        //                {
        //                    byte[] info = new byte[79];
        //                    ICSDK.IDCard_GetCardInfo(icdev, i, info);
        //                    string infoStr = Encoding.Default.GetString(info).TrimEnd('\0');
        //                    switch (i)
        //                    {
        //                        case 0:
        //                            IdentityBasicInfo.sName = infoStr.Trim();
        //                            break;
        //                        case 1:
        //                            IdentityBasicInfo.sSex = infoStr.Trim();
        //                            break;
        //                        case 2:
        //                            IdentityBasicInfo.sNation = infoStr.Trim();
        //                            break;
        //                        case 3:
        //                            infoStr = infoStr.Trim().Insert(4, ".");
        //                            infoStr = infoStr.Trim().Insert(7, ".");
        //                            IdentityBasicInfo.sBirthday = DateTime.Parse(infoStr).ToString();
        //                            break;
        //                        case 4:
        //                            IdentityBasicInfo.sAddress = infoStr.Trim();
        //                            break;
        //                        case 5:
        //                            IdentityBasicInfo.sIDNumber = infoStr.Trim();
        //                            break;
        //                        case 6:
        //                            IdentityBasicInfo.sIssueDepartment = infoStr.Trim();
        //                            break;
        //                        case 7:
        //                            infoStr = infoStr.Trim().Insert(4, ".");
        //                            infoStr = infoStr.Trim().Insert(7, ".");
        //                            IdentityBasicInfo.sValidFromDate = DateTime.Parse(infoStr).ToString();
        //                            break;
        //                        case 8:
        //                            infoStr = infoStr.Trim().Insert(4, ".");
        //                            infoStr = infoStr.Trim().Insert(7, ".");
        //                            IdentityBasicInfo.sValidExpiryDate = DateTime.Parse(infoStr).ToString();
        //                            break;
        //                        case 9:
        //                            IdentityBasicInfo.sReserve = infoStr.Trim();
        //                            break;
        //                        default:
        //                            break;
        //                    }
        //                }
        //                ICSDK.device_beep(icdev, 258, 2);
        //            }
        //            else
        //            {
        //                //MyMessageDxUtil.ShowError("身份证读取失败！" + Encoding.Default.GetString(msr));
        //                return IdentityBasicInfo = null;
        //            }
        //        }
        //        else
        //        {
        //            //MyMessageDxUtil.ShowError("读卡器连接失败！");
        //            return IdentityBasicInfo = null;
        //        }
        //    }
        //    catch (Exception ee)
        //    {
        //        //MyMessageDxUtil.ShowError("读取信息异常请重试！" + ee);
        //        return IdentityBasicInfo = null;
        //    }
        //    finally
        //    {
        //        try
        //        {
        //            if (icdev > 0)
        //            {
        //                int a = ICSDK.device_close(icdev);
        //                if (a == 0)
        //                {
        //                    //MyMessageDxUtil.ShowError("读卡器已关闭！");
        //                }
        //                else
        //                {
        //                    //MyMessageDxUtil.ShowError("读卡器已关闭！");
        //                }
        //            }
        //        }
        //        catch
        //        {
        //        }
        //    }
        //    return IdentityBasicInfo;
        //}

        ///// <summary>
        ///// 获取身份证信息（不包括照片）
        ///// </summary>
        ///// <param name="port"></param>
        ///// <returns></returns>
        //public CA_IdentityBasic_Info GetIDCardInfoAll(int port)
        //{
        //    CA_IdentityBasic_Info IdentityBasicInfo = new CA_IdentityBasic_Info();
        //    int idev = -1;
        //    port = port - 1;
        //    try
        //    {
        //        idev = ICSDK.device_open(port, 115200);
        //        if (idev > 0)
        //        {
        //            byte[] msr = new byte[1024];
        //            int rs = ICSDK.IDCard_ReadCard(idev, msr);
        //            if (rs == 0)
        //            {
        //                for (int i = 0; i < 10; i++)
        //                {
        //                    byte[] info = new byte[79];
        //                    ICSDK.IDCard_GetCardInfo(idev, i, info);
        //                    string infoStr = Encoding.Default.GetString(info).TrimEnd('\0');
        //                    switch (i)
        //                    {
        //                        case 0:
        //                            IdentityBasicInfo.sName = infoStr.Trim();
        //                            break;
        //                        case 1:
        //                            IdentityBasicInfo.sSex = infoStr.Trim();
        //                            break;
        //                        case 2:
        //                            IdentityBasicInfo.sNation = infoStr.Trim();
        //                            break;
        //                        case 3:
        //                            infoStr = infoStr.Trim().Insert(4, ".");
        //                            infoStr = infoStr.Trim().Insert(7, ".");
        //                            IdentityBasicInfo.sBirthday = DateTime.Parse(infoStr).ToString();
        //                            break;
        //                        case 4:
        //                            IdentityBasicInfo.sAddress = infoStr.Trim();
        //                            break;
        //                        case 5:
        //                            IdentityBasicInfo.sIDNumber = infoStr.Trim();
        //                            break;
        //                        case 6:
        //                            IdentityBasicInfo.sIssueDepartment = infoStr.Trim();
        //                            break;
        //                        case 7:
        //                            infoStr = infoStr.Trim().Insert(4, ".");
        //                            infoStr = infoStr.Trim().Insert(7, ".");
        //                            IdentityBasicInfo.sValidFromDate = DateTime.Parse(infoStr).ToString();
        //                            break;
        //                        case 8:
        //                            infoStr = infoStr.Trim().Insert(4, ".");
        //                            infoStr = infoStr.Trim().Insert(7, ".");
        //                            IdentityBasicInfo.sValidExpiryDate = DateTime.Parse(infoStr).ToString();
        //                            break;
        //                        case 9:
        //                            IdentityBasicInfo.sReserve = infoStr.Trim();
        //                            break;
        //                        default:
        //                            break;
        //                    }
        //                }
        //                ICSDK.device_beep(idev, 258, 2);
        //            }
        //            else
        //            {
        //                //MyMessageDxUtil.ShowError("身份证读取失败！" + Encoding.Default.GetString(msr));
        //                return IdentityBasicInfo = null;
        //            }
        //        }
        //        else
        //        {
        //            //MyMessageDxUtil.ShowError("读卡器连接失败！");
        //            return IdentityBasicInfo = null;
        //        }
        //    }
        //    catch (Exception ee)
        //    {
        //        //MyMessageDxUtil.ShowError("读取信息异常请重试！" + ee);
        //        return IdentityBasicInfo = null;
        //    }
        //    return IdentityBasicInfo;
        //}

        /// <summary>
        /// 获取身份证ID号
        /// </summary>
        /// <param name="port"></param>
        /// <returns></returns>
        public string GetIDNumber(int port)
        {
            Int16 st;
            int icdev = 0;
            string result = string.Empty;
            try
            {
                port = port - 1;//COM1
                //int baud = 115200;
                icdev = ICSDK.device_open(port, 115200);
                if (icdev > 0)
                {
                    //listBox1.Items.Add("设备打开:" + icdev);
                }
                else
                {
                    //listBox1.Items.Add("打开失败" + icdev);
                    result = string.Empty;
                }
                byte[] Receivedata = new byte[8];
                byte[] rlen = new byte[8];
                st = ICSDK.IDCard_Read_IDNUM(icdev, rlen, Receivedata);
                if (st == 0)
                {
                    result = Receivedata.Aggregate<byte, string>(null, (current, t) => current + (Convert.ToString(t, 16).Length == 1 ? ("0" + Convert.ToString(t, 16)) : Convert.ToString(t, 16))).ToUpper();
                    ICSDK.device_beep(icdev, 258, 2);
                }
                ICSDK.device_close(icdev);
            }
            catch (Exception eee)
            {
                result = string.Empty;
            }
            return result;
        }

        /// <summary>
        /// 鸣叫
        /// </summary>
        /// <param name="port"></param>
        /// <param name="delaytime"></param>
        /// <param name="times"></param>
        public void ICBeep(int port, int delaytime, int times)
        {
            Int16 st;
            int icdev = 0;
            try
            {
                port = port - 1;//COM1
                // int baud = 115200;
                icdev = ICSDK.device_open(port, 115200);
                if (icdev > 0)
                {
                    // listBox1.Items.Add("设备打开:" + icdev);
                }
                else
                {
                    //listBox1.Items.Add("打开失败" + icdev);
                    return;
                }
                //ICSDK.device_beep(icdev, 258, 3);
                ICSDK.device_beep(icdev, delaytime, times);
                ICSDK.device_close(icdev);
            }
            catch (Exception eee)
            {
                st = ICSDK.device_close(icdev);
                if (st == 0)
                {
                    // listBox1.Items.Add("设备关闭:" + icdev);
                }
                else
                {
                    //listBox1.Items.Add("设备关闭失败:" + icdev);
                }
            }
        }


        public void closeicreader()
        {

            try
            {
                // m_IsTryToClosePort = true;
                iccadflag = false;
                //while (m_Isoperateflag)
                //{
                //    System.Windows.Forms.Application.DoEvents();
                //}

                if (_parsingThread != null)
                {
                    _parsingThread.Abort();
                    _parsingThread.Join();

                }
                //while (_parsingThread.IsAlive) ;
                //Thread.Sleep(1000);
                GolCom.resultno = string.Empty;
                if (icdevnew>0)
                {
                    ICSDK.device_close(icdevnew);
                    icdevnew = 0;
                } 
                GolCom.resultno = string.Empty;
                //
            }
            catch (Exception)
            {
            }



        }

        public string ICIDNOReadThedrd(int port)
        {

            try
            {
                resultnew = string.Empty;
                iccadflag = true;
                port = port - 1;//COM1
                int baud = 115200;
                //if(icdevnew)
                icdevnew = ICSDK.device_open(port, baud);
                if (icdevnew > 0)
                {
                    //listBox1.Items.Add("设备打开:" + icdev);
                    _parsingThread = new Thread(ParsingComm);
                    GolCom.devnew = icdevnew;
                    //_parsingThread.IsBackground = true;
                    _parsingThread.Start();
                }
                else
                {
                    //listBox1.Items.Add("打开失败" + icdev);
                    resultnew = string.Empty;
                    return resultnew;
                    //ICSDK.device_close(icdevnew);
                }


            }
            catch (Exception ex)
            {
                resultnew = string.Empty;
            }
            return resultnew;
        }

        //读卡
        public void ParsingComm()
        {
            try
            {
                while (iccadflag && icdevnew > 0)
                {
                    m_Isoperateflag = true;
                    Thread.Sleep(1000);
                    //寻卡如果没有卡 一直寻卡
                    stnew = ICSDK.dev_cardstate(icdevnew, ref stuts);
                    if (stnew == 0)
                    {
                        //无卡
                        if (stuts == 0 && iccadflag)
                        {
                            stnew = ICSDK.dev_cardstate(icdevnew, ref stuts);
                        }
                        if (stuts == 1 && iccadflag)
                        {
                            byte[] cardID = new byte[4];
                            byte[] cardtype = new byte[1];
                            stnew = ICSDK.rf_card(icdevnew, 0, cardtype, cardID);
                            if (stnew == 0)
                            {
                                sttnew = ICSDK.rf_authentication(icdevnew, 0, 0, KEY);
                                byte[] Data = new byte[16];
                                if (sttnew == 0)
                                {
                                    ICSDK.rf_read(icdevnew, 0, Data);
                                    centerdata = Data.Aggregate<byte, string>(null, (current, t) => current + (Convert.ToString(t, 16).Length == 1 ? ("0" + Convert.ToString(t, 16)) : Convert.ToString(t, 16))).Substring(0, 8).ToUpper();
                                    if (resultnew != centerdata)
                                    {
                                        resultnew = centerdata;
                                        ICSDK.device_beep(icdevnew, 258, 2);
                                        GolCom.resultno = resultnew;

                                    }

                                }
                                else
                                {
                                    resultnew = string.Empty;
                                    GolCom.resultno = resultnew;
                                }
                            }
                            else
                            {
                                resultnew = string.Empty;
                                GolCom.resultno = resultnew;
                            }
                            stuts = 0;
                            Thread.Sleep(500);
                        }
                        m_Isoperateflag = false;
                    }
                    m_Isoperateflag = false;
                }
                m_Isoperateflag = false;
                if (icdevnew > 0)
                {
                    ICSDK.device_close(icdevnew);
                    icdevnew = 0;
                }
            }
            catch (Exception ex)
            {
                resultnew = string.Empty;
                try
                {
                    if (icdevnew > 0)
                    {
                        ICSDK.device_close(icdevnew);
                        icdevnew = 0;
                    }
                }
                catch (Exception)
                {

                }
            }
        }


        /// <summary>
        /// 读取IC卡IDNO
        /// </summary>
        /// <param name="port"></param>
        /// <returns></returns>
        public string ICIDNORead(int port)
        {
            Int16 st, stt;
            int icdev = 0;
            string result = null;
            try
            {
                port = port - 1;//COM1
                int baud = 115200;
                icdev = ICSDK.device_open(port, baud);
                if (icdev > 0)
                {
                    //listBox1.Items.Add("设备打开:" + icdev);
                }
                else
                {
                    //listBox1.Items.Add("打开失败" + icdev);
                    result = string.Empty;
                    return result;
                }
                byte[] cardID = new byte[4];
                byte[] cardtype = new byte[1];
                st = ICSDK.rf_card(icdev, 0, cardtype, cardID);
                //listBox1.Items.Add("rf_card 激活非接触式存储卡" + st);

                if (st == 0)
                {
                    stt = ICSDK.rf_authentication(icdev, 0, 0, KEY);
                    // listBox1.Items.Add("rf_authentication 对非接触式存储卡的某一个扇区进行认证" + stt);
                    byte[] Data = new byte[16];
                    if (stt == 0)
                    {
                        ICSDK.rf_read(icdev, 0, Data);
                        result = Data.Aggregate<byte, string>(null, (current, t) => current + (Convert.ToString(t, 16).Length == 1 ? ("0" + Convert.ToString(t, 16)) : Convert.ToString(t, 16))).Substring(0, 8).ToUpper();
                        ICSDK.device_beep(icdev, 258, 2);
                    }
                    else
                    {
                        result = string.Empty;
                    }
                }
                else
                {
                    result = string.Empty;
                }
                ICSDK.device_close(icdev);
            }
            catch (Exception ex)
            {
                result = string.Empty;
            }
            return result;
        }

        /// <summary>
        /// 创建硬件连接
        /// </summary>
        /// <param name="port"></param>
        /// <returns></returns>
        public bool ICInit(int port)
        {
            Int16 st;
            int icdev = 0;
            bool result = false;
            try
            {
                port = port - 1;//COM1
                                // int baud = 115200;
                icdev = ICSDK.device_open(port, 115200);
                if (icdev > 0)
                {
                    // listBox1.Items.Add("设备打开:" + icdev);
                    return result = true;
                }
                else
                {
                    //listBox1.Items.Add("打开失败" + icdev);
                    return result = false;
                }
            }
            catch (Exception eee)
            {
                st = ICSDK.device_close(icdev);
                if (st == 0)
                {
                    // listBox1.Items.Add("设备关闭:" + icdev);
                }
                else
                {
                    //listBox1.Items.Add("设备关闭失败:" + icdev);
                }
            }
            return result;
        }

        public int ICWrite(int port, UInt32 addr, string message)
        {
            Int16 st, stt;
            int icdev = 0;
            int result = -1;
            try
            {
                port = port - 1;//COM1
                //int baud = 115200;
                icdev = ICSDK.device_open(port, 115200);
                if (icdev > 0)
                {
                    //listBox1.Items.Add("设备打开:" + icdev);
                }
                else
                {
                    //listBox1.Items.Add("打开失败" + icdev);
                    return result;
                }
                byte[] cardID = new byte[4];
                byte[] cardtype = new byte[1];
                st = ICSDK.rf_card(icdev, 0, cardtype, cardID);
                //listBox1.Items.Add("rf_card 激活非接触式存储卡" + st);

                byte[] key = { 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF };
                if (st == 0)
                {
                    stt = ICSDK.rf_authentication(icdev, 0, 0, key);
                    //listBox1.Items.Add("rf_authentication 对非接触式存储卡的某一个扇区进行认证" + stt);
                    if (stt == 0)
                    {
                        result = ICSDK.rf_write(icdev, addr, Encoding.Default.GetBytes(message));
                    }
                    st = ICSDK.device_close(icdev);
                }
            }
            catch (Exception eex)
            {
                if (icdev <= 0)
                {
                    // listBox1.Items.Add(eex.Message);
                }
                else
                {
                    // 关闭设备
                    st = ICSDK.device_close(icdev);
                    if (st == 0)
                    {
                        //listBox1.Items.Add("设备关闭:" + icdev);
                    }
                    else
                    {
                        //listBox1.Items.Add("设备关闭失败:" + icdev);
                    }
                }
            }
            return result;
        }
    }
}