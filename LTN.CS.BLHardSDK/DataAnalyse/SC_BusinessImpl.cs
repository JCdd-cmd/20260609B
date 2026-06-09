using LTN.CS.BLContracts.UC;
using LTN.CS.BLEntities.CA.WCF;
using LTN.CS.BLHardSDK.DataAnalyse.SendDataObject;
using LTN.CS.BLHardSDK.SerialPorts;
using LTN.CS.BLHardSDK.Tool;
using LTN.CS.Core.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace LTN.CS.BLHardSDK.DataAnalyse
{
  public  class SC_BusinessImpl:BaseBusiness
    {
        public override bool sendagain
        {
            get
            {
                return true;
            }
        }

        public override int sendagainnum
        {
            get
            {
                return 3;
            }
        }

        public override int sendagaintime
        {
            get
            {
                return 3;
            }
        }

        public  override string ThroughCom
        {
            get
            {
                return "COM1";
            }
        }

        public override int timenum
        {
            get
            {
                return 20;
            }
        }

        public override bool getdata(string strData, out string msg)
        {
            bool flag = false;
            string xiaoxi = "数据正常";
            try
            {
                string acS = strData.Substring(strData.Length - 1, 1);
                string pattern1 = @"(?is)(?<=\{)(.*)(?=\})";
                string result1 = new Regex(pattern1).Match(strData).Value;  //控制器ID
                result1 = result1.Substring(0, 3);
                int id1 = strData.IndexOf("(");
                int id2 = strData.IndexOf(")");
                int id3 = strData.LastIndexOf("(");
                int id4 = strData.LastIndexOf(")");
                string result2 = strData.Substring(id1 + 1, id2 - id1 - 1); // 车牌号
                string result3 = strData.Substring(id3 + 1, id4 - id3 - 1);  //车辆授权ID
                string ControlledId = result1;
                int AuthorizationId = Convert.ToInt32(result3);
                IUC_Comm_Contracts uc_Comm_Contracts = MySpringHelper.GetObject<IUC_Comm_Contracts>("serverApp_UC_Comm_Contracts");
                IList<CA_Cars_Records_WCF> list;
                list = uc_Comm_Contracts.Contracts_QueryCarsInCountOutDetail(ControlledId, AuthorizationId);
                SC_Data scdata = new SC_Data();
                if (list.Count!=0)
                {
                    for (int i = 0; i < list.Count; i++)
                    {
                        scdata.ControllerId = list[i].ControllerId;
                        scdata.CarNo = list[i].CarsNo;
                        scdata.AuthormationId = list[i].AuthorizationId.ToString();
                        scdata.RemainCount = list[i].ReamainCounts;
                        if (senddata(scdata))
                        {
                            flag = true;
                        }
                    }
                }
                else
                {
                    scdata.ControllerId = result1;
                    scdata.CarNo = result2;
                    scdata.AuthormationId = result3;
                    scdata.RemainCount = 0;
                    if (senddata(scdata))
                    {
                        flag = true;
                    }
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

        public override bool senddata(object type)
        {
            bool flag = false;
            ISerialPort serialport;
            SC_Data scdata = new SC_Data();
            if (type.GetType() == typeof(SC_Data))
            {
                scdata = (SC_Data)type;
                serialport = getSerialPort(scdata.ControllerId);
                //SC:[C(车牌号)][I(授权ID)][C(剩余入厂次数)]   ----- 剩余入厂次数 
                if (serialport!=null)
                {
                    if (serialport.SendCode(Conversion.getSCData(scdata.CarNo, scdata.AuthormationId, scdata.RemainCount.ToString())))
                    {
                        flag = true;
                    }
                }

            }
            return flag;

        }

        /// <summary>
        /// 获取串口
        /// </summary>
        /// <param name="ControlledId"></param>
        /// <returns></returns>
        public static ISerialPort getSerialPort(string ControlledId)
        {
            ISerialPort _SerialPort1;
            GolCom.dictionarySerialPort.TryGetValue(ControlledId+ "COM1", out _SerialPort1);
            return _SerialPort1;
        }

    }
}
