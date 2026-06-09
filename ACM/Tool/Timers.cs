using System;
using ACM.SerialPorts;
using ACM.BLL;
using ACM.DataAnalyse;
using System.IO;
namespace ACM.Tool
{
    class Timers
    {
		public static System.Timers.Timer mytimer ;
        /// <summary>
        /// 新建定时器Timer
        /// </summary>
        public static void Application_Start()
        {
            mytimer = new System.Timers.Timer(1000);
            mytimer.Elapsed += timer_UpdateTime;
            mytimer.Elapsed += timer_UpdateRecord;
            mytimer.Elapsed += timer_DataToPcb;
            mytimer.Elapsed += timer_Update_NewIssuingCard;
            mytimer.Enabled = true;
            mytimer.AutoReset = true;
        }

        /// <summary>
        /// 执行校准时间
        /// </summary>
        /// <param name="source"></param>
        /// <param name="e"></param>
        public static void timer_UpdateTime(object source, System.Timers.ElapsedEventArgs e)
        {
            try
            {
                DateTime time = e.SignalTime;
                const string data = "########"; //发送的数据
               
                //每天执行一次
                if (time.Hour == 23 && time.Minute == 30 && time.Second == 0)
                {
                    COM_DataHandle.Send_Data_PCB(data,"OUT");
                    COM_DataHandle.Send_Data_PCB(data, "IN");
                }
            }
            catch (Exception ex)
            {
                Log.WriteLogTxt(ex,"");
            }
        }

        /// <summary>
        /// 执行脱机刷卡记录更新
        /// </summary>
        /// <param name="source"></param>
        /// <param name="e"></param>
        public static void timer_UpdateRecord(object source, System.Timers.ElapsedEventArgs e)
        {
            try
            {
                DateTime time = e.SignalTime;
                const string data = "!!!!!!!!"; //发送的数据
                //每天执行一次
                if (time.Hour == 14 && time.Minute == 30 && time.Second == 0)
                {
                    COM_DataHandle.Send_Data_PCB(data, "OUT");
                    COM_DataHandle.Send_Data_PCB(data, "IN");

                    string PicBigPath = System.AppDomain.CurrentDomain.BaseDirectory + @"PicBig\";
                    if (Directory.Exists(PicBigPath))
                    {
                        Directory.Delete(PicBigPath,true);
                    } 
                    //Conversion.DeleteFolder(PicBigPath);
                    string PicSmallPath = System.AppDomain.CurrentDomain.BaseDirectory + @"PicSmall\";
                    if (Directory.Exists(PicSmallPath))
                    {
                        Directory.Delete(PicSmallPath,true);
                    }
                    //Conversion.DeleteFolder(PicSmallPath);
           
                }
            }
            catch (Exception ex)
            {
                Log.WriteLogTxt(ex, "");
            }
 		}


        /// <summary>
        /// 执行新卡同步到控制板
        /// </summary>
        /// <param name="source"></param>
        /// <param name="e"></param>
        public static void timer_DataToPcb(object source, System.Timers.ElapsedEventArgs e)
        {
            try
            {
                DateTime time = e.SignalTime;
                if ((time.Hour == 22 || time.Hour == 2 || time.Hour == 14 || time.Hour == 10) && time.Minute == 0 && time.Second == 0)
                {
                    COM_DataHandle.UpdateData();
                }
            }
            catch (Exception ex)
            {
                Log.WriteLogTxt(ex, "");
            }
        }
        /// <summary>
        /// 执行新发卡记录更新
        /// </summary>
        /// <param name="source"></param>
        /// <param name="e"></param>
        public static void timer_Update_NewIssuingCard(object source, System.Timers.ElapsedEventArgs e)
        {
            try
            {
                DateTime time = e.SignalTime;
                if (time.Hour == 0 && time.Minute == 10 && time.Second == 0)
                {
                    TimingFun.Update_NewIssuingCard();
                }
            }
            catch (Exception ex)
            {
                Log.WriteLogTxt(ex, "");
            }
        }

        /// <summary>
        /// 定时器停止
        /// </summary>
		public static void Application_Stop()
        {
            try
            {
                if(mytimer != null)
                {
                    mytimer.Close();
                    mytimer.Dispose();
                }
            }
            catch(Exception ex)
            {
                Log.WriteLogTxt(ex,"");
            }
        }
    }
}
