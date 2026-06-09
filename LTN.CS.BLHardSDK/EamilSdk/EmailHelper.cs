using Common.Logging;
using MailKit.Security;
using MimeKit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LTN.CS.BLHardSDK.EamilSdk
{
    public static class EmailHelper
    {

        public enum VideoLoginStatus
        {
            Success,   // 成功
            Failure    // 失败
        }

        public enum CaptureInPhotoStatus
        {
            Success,   // 成功
            Failure    // 失败
        }

        public enum VideoLoginEmailStatus
        {
            Send,   // 已发送
            UnSend    // 未发送
        }

        public enum CaptureInPhotoEmailStatus
        {
            Send,   // 已发送
            UnSend    // 未发送
        }



        public static string toName = "视频信号通知邮件";
        public static string toAddress = "417010483@qq.com";
        //public static string toAddress = "517586749@qq.com";
        public static string subject = "视频信号通知邮件";
        public  static string body = "";
        //发送者邮箱
        
        private const string SmtpHost = "smtp.163.com";
        private const int SmtpPort = 465;
        private static readonly string SmtpUsername = Environment.GetEnvironmentVariable("SMTP_USERNAME") ?? string.Empty;
        private static readonly string SmtpPassword = Environment.GetEnvironmentVariable("SMTP_PASSWORD") ?? string.Empty; // 授权码，不是邮箱密码
        static readonly SecureSocketOptions SocketOptions = SecureSocketOptions.Auto;
        public static void SendEmail(string body)
        {
            // 对于 .NET Framework，可能需要设置安全协议（特别是旧版本）
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;

            var message = new MimeMessage();

            // 设置发件人
            message.From.Add(new MailboxAddress("金恒", SmtpUsername));

            // 设置收件人
            message.To.Add(new MailboxAddress(toName, toAddress));

            // 设置主题
            message.Subject = subject;

            // 创建邮件正文
            var bodyBuilder = new BodyBuilder();
             bodyBuilder.TextBody = body;
            message.Body = bodyBuilder.ToMessageBody();
            // 使用SMTP客户端发送
            using (var client = new MailKit.Net.Smtp.SmtpClient())
            {
                try
                {
                    // 连接SMTP服务器 - 使用同步方法（适合.NET Framework）
                    client.Connect(SmtpHost, SmtpPort, SocketOptions);

                    // 身份认证
                    client.Authenticate(SmtpUsername, SmtpPassword);

                    // 发送邮件
                    client.Send(message);        
                }
                catch (Exception ex)
                {
                   
                }
                finally
                {
                    // 断开连接
                    if (client.IsConnected)
                    {
                        client.Disconnect(true);
                    }
                }
            }
        }
    }
}