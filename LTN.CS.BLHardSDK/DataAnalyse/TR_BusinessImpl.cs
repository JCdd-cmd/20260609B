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
   public class TR_BusinessImpl:BaseBusiness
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
                    List<string> listStr = new List<string>();
                    string pattern1 = @"(?is)(?<=\{)(.*)(?=\})";
                    //   string pattern2 = @"(?is)(?<=\[)(.*)(?=\])";
                    string result1 = new Regex(pattern1).Match(strData).Value.Substring(0,3);                   
                    List<int> list = new List<int>();
                    for (int i = 0; i < strData.Length; i++)
                    {

                        if (strData[i] == '(')
                        {
                            list.Add(i);
                        }
                        if (strData[i] == ')')
                        {
                            list.Add(i);
                        }
                    }
                    string result2 = strData.Substring(list[0] + 1, list[ 1] - list[0] - 1);
                    string result3 = strData.Substring(list[2] + 1, list[3] - list[2] - 1);
                    string result4 = strData.Substring(list[4] + 1, list[5] - list[4] - 1);
                    string result5 = strData.Substring(list[6] + 1, list[7] - list[6] - 1);
                    string result6 = strData.Substring(list[8] + 1, list[9] - list[8] - 1);
                    TR_Data trdata = new TR_Data();
                    trdata.ControllerId = result1;
                    trdata.KeyId = result2;
                    trdata.AuthorimationId = result3;
                    trdata.InType = result4;
                    trdata.SendFlag = "S";
                    senddata(trdata);
                    //CA.Cars_Permissions_Rules_Detail 数据状态改成已下发
                    //根据ID改变数据库中数据权限是否下发，成功为true
                    flag = true;
                }
                //if (GolCom._SerialPort1 != null)
                //{
                //    GolCom._SerialPort1.SendCode(Conversion.getTRData("1", "1", "2", "S"));
                //}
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
            TR_Data trdata = new TR_Data();
            if (type.GetType() == typeof(TR_Data))
            {
                trdata = (TR_Data)type;
                serialport = getSerialPort(trdata.ControllerId);
                //TR:[K(主键)][Q(权限ID)][T(入厂方式)]:S
                if (serialport.SendCode(Conversion.getTRData(trdata.KeyId,trdata.AuthorimationId,trdata.InType,trdata.SendFlag)))
                {
                    flag = true;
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
            ISerialPort _SerialPort1;
            GolCom.dictionarySerialPort.TryGetValue(ControlledId+ ThroughCom, out _SerialPort1);
            return _SerialPort1;
        }

    }
}
