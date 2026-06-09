using LTN.CS.BLContracts.UC;
using LTN.CS.BLHardSDK.DataAnalyse.SendDataObject;
using LTN.CS.BLHardSDK.SerialPorts;
using LTN.CS.BLHardSDK.Tool;
using LTN.CS.Core.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;

namespace LTN.CS.BLHardSDK.DataAnalyse
{
   public class AQ_BusinessImpl : BaseBusiness
    {
        //注入service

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

        public override string ThroughCom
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
                if (acS == "S")
                {
                    string pattern1 = @"(?is)(?<=\{)(.*)(?=\})";
                    string pattern2 = @"(?is)(?<=\()(.*)(?=\))";
                    string contrillerId = new Regex(pattern1).Match(strData).Value;
                    int ruledetailId = Convert.ToInt32( new Regex(pattern2).Match(strData).Value);
                    IUC_Comm_Contracts uc_Comm_Contracts = MySpringHelper.GetObject<IUC_Comm_Contracts>("serverApp_UC_Comm_Contracts");
                    if (uc_Comm_Contracts.Contracts_UpdateRulesForWCF(ruledetailId, true))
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
            ISerialPort serialport= new SerialPortImpl();
            AQ_Data aqdata = new AQ_Data();
            if (type.GetType() == typeof(AQ_Data))
            {
                aqdata = (AQ_Data)type;
                serialport = getSerialPort(aqdata.ControllerId);
                if (serialport!=null)
                {
                    if (serialport.SendCode(Conversion.getAQData(aqdata.MkId.ToString(), aqdata.DKId.ToString(), aqdata.RuleNo, aqdata.RuleStatus, aqdata.isInOut.ToString(), aqdata.isValidateCount.ToString(), aqdata.forbiddenTime.ToString(), aqdata.holidayOpen.ToString(), aqdata.RuleMedia, aqdata.StayTime.ToString(), aqdata.ForbiddenTime1, aqdata.ForbiddenTime2, aqdata.ForbiddenTime3)))
                    {
                        flag = true;
                    }
                    Thread.Sleep(timenum);
                }
            }
            return flag;
        }

        /// <summary>
        /// 获取串口信息
        /// </summary>
        /// <param name="ControlledId"></param>
        /// <returns></returns>
        public ISerialPort getSerialPort(string ControlledId)
        {
            ISerialPort _SerialPort = new SerialPortImpl();
            GolCom.dictionarySerialPort.TryGetValue(ControlledId+ ThroughCom, out _SerialPort);
            return _SerialPort;
        }

    }
}
