using AutoUpdaterDotNET;
using Common.Logging;
using DevExpress.LookAndFeel;
using DevExpress.XtraSplashScreen;
using LTN.CS.Base.Helper;
using LTN.CS.BLForm.BaseForm;
using LTN.CS.Core.Helper;
using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace LTN.CS.Entrance
{
    static class Program
    {

        #region Setting from ini document 
        [DllImport("kernel32")]
        private static extern long WritePrivateProfileString(string Section, string key, string val, string filePath);
        [DllImport("kernel32")]
        private static extern int GetPrivateProfileString(string Section, string key, string def, /*StringBuilder reVal原来用StringBuilder*/byte[] buffer/*现在使用byte串*/, int Usize, string filePath);
        [DllImport("kernel32")]
        private static extern int GetPrivateProfileString(string section, string key, string def, StringBuilder retVal, int size, string filePath);
        #endregion

        /// <summary>
        /// 更新程序
        /// </summary>
        /// <param name="downloadPath"></param>
        private static void UpdateApp(ref string downloadPath)
        {
            try
            {
                downloadPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                string dir = MySpringHelper.GetSpringResource("DownloadPath");
                string AppCastUrl = MySpringHelper.GetSpringResource("AppCastUrl");
                if (!string.IsNullOrEmpty(dir))
                {
                    downloadPath += "\\" + dir;
                    if (Directory.Exists(downloadPath))
                    {
                        Directory.Delete(downloadPath, true);
                    }
                }
                if (!Directory.Exists(downloadPath))
                {
                    Directory.CreateDirectory(downloadPath);
                }
                AutoUpdater.DownloadPath = downloadPath;
                AutoUpdater.Mandatory = true;
                AutoUpdater.RunUpdateAsAdmin = true;
                AutoUpdater.UpdateNoAsk = true;
                AutoUpdater.AppTitle = "【东方特钢门禁车辆终端】";
                AutoUpdater.Start(AppCastUrl);
            }
            catch (Exception ex)
            {

            }
        }
        static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            try
            {
                //ILog logObj = LogManager.GetLogger("异常捕获");
                string strException = string.Format("{0}发生系统异常。\r\n{1}\r\n\r\n\r\n", DateTime.Now, e.ExceptionObject);
                File.AppendAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "SystemException.log"), strException);
                //logObj.Error(logObj);
            }
            catch (Exception ex)
            {
                
            }
        }
        /// <summary>
        /// 启动程序
        /// </summary>
        private static void StartApp(string downloadPath)
        {
            using (Process instance = MyProcessHelper.RunningInstance()) //检查进程中只有一个应用程序在运行
            {
                if (instance == null)
                {
                    //启动控件视觉样式
                    Application.EnableVisualStyles();

                    //在应用程序范围内设置控件显示文本的默认方式(可以设为使用新的GDI+ ,还是旧的GDI) true-GDI+ false-GDI
                    Application.SetCompatibleTextRenderingDefault(false);

                    //显示等待画面
                    SplashScreenManager.ShowForm(typeof(LTN.CS.Base.CustomFrm.MySplashScreen), true, false);
                    //SkinManager.EnableFormSkins();
                    //BonusSkins.Register();

                    //factory.m_targetSource.GetTarget()  获取代理源对象
                    MainForm mainform = MySpringHelper.GetObject<MainForm>("MainForm");


                    //获取登陆界面
                    //using (LoginForm lfrm = MySpringHelper.GetObject<LoginForm>("LoginForm"))
                    //{
                        //关闭等待画面
                        SplashScreenManager.CloseForm();
                        //登陆成功
                        if (true)  //lfrm.ShowDialog() == DialogResult.OK
                        {
                            MySessionHelper.IsLogIn = true;
                            DevExpress.Skins.SkinManager.EnableFormSkins();
                            DevExpress.UserSkins.BonusSkins.Register();
                            UserLookAndFeel.Default.SetSkinStyle("Office 2016 Colorful");
                            //获取系统信息
                            System.OperatingSystem osInfo = System.Environment.OSVersion;
                            //获取操作系统ID
                            System.PlatformID platformID = osInfo.Platform;
                            //获取主版本号
                            int versionMajor = osInfo.Version.Major;
                            if (versionMajor == 6)
                            {
                                //DEV 11.2 版本中如果出现乱码则修改字体为 新宋体
                                //DevExpress.Utils.AppearanceObject.DefaultFont = new System.Drawing.Font("新宋体", 9);
                            }
                            //设定当前线程的语言域
                            Thread.CurrentThread.CurrentCulture = new CultureInfo("zh-CN");
                            Thread.CurrentThread.CurrentUICulture = new CultureInfo("zh-CN");
                            if (Directory.Exists(downloadPath))
                            {
                                DirectoryInfo directoryInfo = new DirectoryInfo(downloadPath);
                                if (directoryInfo.GetFiles().Count() == 0)
                                {
                                    Directory.Delete(downloadPath, true);
                                }
                            }
                            Application.Run(mainform);
                        }
                        //else
                        //{
                        //    mainform.Dispose();
                        //    Application.Exit();
                        //}
                    //}
                }
                else
                {
                    MyProcessHelper.HandleRunningInstance(instance); //如果进程中已经存在则激活程序
                }
            }
        }

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ServicePointManager.ServerCertificateValidationCallback +=
             (sender, certificate, chain, sslPolicyErrors) => true;
            var ae = MyDateTimeHelper.ConvertToDateTimeDefaultNow("20181218171343", "yyyyMMddHHmmss");
            //获取当前登录的Windows用户的标识 
            System.Security.Principal.WindowsIdentity wid = System.Security.Principal.WindowsIdentity.GetCurrent();
            System.Security.Principal.WindowsPrincipal principal = new System.Security.Principal.WindowsPrincipal(wid);
            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
            string downloadPath = string.Empty;
            UpdateApp(ref downloadPath);
            StartApp(downloadPath);
        }
    }
}
