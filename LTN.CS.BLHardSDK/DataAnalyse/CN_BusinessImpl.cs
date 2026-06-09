using LTN.CS.BLHardSDK.DataAnalyse.SendDataObject;
using LTN.CS.BLHardSDK.SerialPorts;
using LTN.CS.BLHardSDK.Tool;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace LTN.CS.BLHardSDK.DataAnalyse
{
   public class CN_BusinessImpl:BaseBusiness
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

        public override string ThroughCom
        {
            get
            {
                return "COM2";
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
                    string result1 = new Regex(pattern1).Match(strData).Value;
                    int id1 = strData.IndexOf("(");
                    int id2 = strData.IndexOf(")");
                    int id3 = strData.LastIndexOf("(");
                    int id4 = strData.LastIndexOf(")");
                    string result2 = strData.Substring(id1 + 1, id2 - id1 - 1);
                    string result3 = strData.Substring(id3 + 1, id4 - id3 - 1);

                    //CA.Cars_Permissions_Rules_Detail 数据状态改成已下发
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

        public override bool senddata(object type)
        {
            bool flag = false;
            ISerialPort serialport;
            CN_Data cndata = new CN_Data();
            if (type.GetType() == typeof(CN_Data))
            {
                cndata = (CN_Data)type;
                serialport = getSerialPort(cndata.ControllerId);
                if (serialport!=null)
                {
                    if (serialport.SendCode(Conversion.getCNData(cndata.EkId, cndata.CarNo)))
                    {
                        flag = true;
                    }
                }
                //修改  CN:[EK(主键)][C(车牌号)]            
            }
            return flag;
        }

        /// <summary>
        /// 获取串口
        /// </summary>
        /// <param name="ControlledId"></param>
        /// <returns></returns>
        public ISerialPort getSerialPort(string ControlledId)
        {
            ISerialPort _SerialPort1;
            GolCom.dictionarySerialPort.TryGetValue(ControlledId+ ThroughCom, out _SerialPort1);
            return _SerialPort1;
        }

    }
}
