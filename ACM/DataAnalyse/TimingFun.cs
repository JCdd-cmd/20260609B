using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using ACM.BLL.Implement;
using ACM.BLL.Interface;
using ACM.Entity;
using ACM.SerialPorts;
using ACM.Tool;
namespace ACM.DataAnalyse
{
    class TimingFun
    {
        public static ICarCardDao cardao = new CarCardDaolmpl();
        /// <summary>
        /// 将服务器数据库的新卡记录更新到本系统数据库
        /// </summary>
        /// <returns></returns>
        public static void Update_NewIssuingCard()
        {
            try
            {
                IList<CarCardVO> list = cardao.selectNewRecord_Info();
                if (list.Count > 0)
                {
                    for (int i = 0; i < list.Count; i++)
                    {
                        IList<CarCardVO> cvoList = cardao.selectCardNO_Info(list[i]);
                        if (!(cvoList.Count > 0))  //判断卡号是否存在
                        {
                            cardao.insert_Info(list[i]);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Log.WriteLogTxt(ex, "");
            }
        }
    }
}
