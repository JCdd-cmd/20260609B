using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Web;

namespace LTN.CS.Base.Helper
{
    public class MyHttpHelper
    {
        private readonly static CookieContainer CC = new CookieContainer();
        private const String DefaultUserAgent = "Mozilla/5.0 (compatible; MSIE 9.0; Windows NT 6.1; WOW64; Trident/5.0)";
        private const String _proxy = "";

        /// <summary>
        /// 转码-HTML
        /// </summary>
        /// <param name="oldStr"></param>
        /// <returns></returns>
        public static String HtmlEncode(string oldStr)
        {
            oldStr = oldStr ?? string.Empty;
            return HttpUtility.HtmlEncode(oldStr);
        }

        /// <summary>
        /// Get方式提交请求
        /// </summary>
        /// <param name="url"></param>
        /// <param name="encoding"></param>
        /// <returns></returns>
        public static String DoGet(String url, Encoding encoding)
        {
           String data = string.Empty;
            HttpWebRequest webReqst = (HttpWebRequest)WebRequest.Create(url);
            webReqst.Method = "GET";
            webReqst.UserAgent = DefaultUserAgent;
            webReqst.KeepAlive = true;
            //如果在接收后想保存CookieContainer并再次提交（比如登录后操作）
            //必须保证url的域名前面有www，比如http://www.a.com，
            //而http://a.com是不行的，感觉是微软的bug
            webReqst.CookieContainer = CC;
            if (_proxy != string.Empty)
            {
                //webReqst.Proxy =;
            }
            webReqst.Timeout = 30000;

            try
            {
                HttpWebResponse webResponse = (HttpWebResponse)webReqst.GetResponse();

                if (webResponse.StatusCode == HttpStatusCode.OK && webResponse.ContentLength < 1024 * 1024)
                {
                    StreamReader reader = new StreamReader(webResponse.GetResponseStream(), encoding);
                    data = reader.ReadToEnd();
                }
            }
            catch (Exception)
            {

            }
            return data;
        }

        /// <summary>
        /// 把HTTP请求获得的数据保存成文件，比如图片
        /// </summary>
        /// <param name="url"></param>
        /// <param name="filename"></param>
        /// <returns></returns>
        public static bool DoGet2File(String url, String filename)
        {
            HttpWebRequest webReqst = (HttpWebRequest)WebRequest.Create(url);
            webReqst.Method = "GET";
            webReqst.UserAgent = DefaultUserAgent;
            webReqst.KeepAlive = true;
            webReqst.CookieContainer = CC;
            if (_proxy != string.Empty)
            {
                //webReqst.Proxy =;
            }
            webReqst.Timeout = 30000;

            try
            {
                HttpWebResponse webResponse = (HttpWebResponse)webReqst.GetResponse();

                if (webResponse.StatusCode == HttpStatusCode.OK && webResponse.ContentLength < 1024 * 1024)
                {
                    FileInfo fi = new FileInfo(filename);
                    FileStream sw = fi.Create();
                    Stream sm = webResponse.GetResponseStream();
                    byte[] buffer = new byte[1024];
                    int size = sm.Read(buffer, 0, buffer.Length);
                    while (size > 0)
                    {
                        sw.Write(buffer, 0, size);
                        size = sm.Read(buffer, 0, buffer.Length);
                    }
                    sm.Close();
                    sw.Close();
                    return true;
                }
                else
                    return false;
            }
            catch
            {
                return false;
            }
        }


        /// <summary>
        /// 把HTTP请求获得的数据保存成文件，比如图片
        /// </summary>
        /// <param name="url"></param>
        /// <param name="filename"></param>
        /// <returns></returns>
        public static bool DoGet2Stream(String url, Stream stream)
        {
            HttpWebRequest webReqst = (HttpWebRequest)WebRequest.Create(url);
            webReqst.Method = "GET";
            webReqst.UserAgent = DefaultUserAgent;
            webReqst.KeepAlive = true;
            webReqst.CookieContainer = CC;
            if (_proxy != string.Empty)
            {
                //webReqst.Proxy =;
            }
            webReqst.Timeout = 30000;

            try
            {
                HttpWebResponse webResponse = (HttpWebResponse)webReqst.GetResponse();

                if (webResponse.StatusCode == HttpStatusCode.OK && webResponse.ContentLength < 1024 * 1024)
                {
                    Stream sw = stream;
                    Stream sm = webResponse.GetResponseStream();
                    byte[] buffer = new byte[1024];
                    int size = sm.Read(buffer, 0, buffer.Length);
                    while (size > 0)
                    {
                        sw.Write(buffer, 0, size);
                        size = sm.Read(buffer, 0, buffer.Length);
                    }
                    sm.Close();
                    //sw.Close();
                    stream = sw;
                    return true;
                }
                else
                    return false;
            }
            catch
            {
                return false;
            }
        }


        /// <summary>
        /// 提交请求-POST
        /// </summary>
        /// <param name="url"></param>
        /// <param name="Content"></param>
        /// <param name="encoding"></param>
        /// <returns></returns>
        public static String DoPost(String url, String Content, Encoding encoding)
        {
            String html = string.Empty;
            HttpWebRequest webReqst = (HttpWebRequest)WebRequest.Create(url);
            webReqst.Method = "POST";
            webReqst.UserAgent = DefaultUserAgent;
            webReqst.ContentType = "application/x-www-form-urlencoded;charset=gb2312";
            webReqst.CookieContainer = CC;
            if (_proxy != string.Empty)
            {
                //webReqst.Proxy =;
            }
            webReqst.Timeout = 30000;

            try
            {
                Stream myStream = new MemoryStream();
                StreamWriter sw = new StreamWriter(myStream, Encoding.ASCII);
                sw.Write(Content);
                sw.Flush();
                webReqst.ContentLength = myStream.Length;
                sw.Close();
                Stream stream = webReqst.GetRequestStream();
                sw = new StreamWriter(stream, Encoding.ASCII);
                sw.Write(Content);
                sw.Close();

                HttpWebResponse webResponse = (HttpWebResponse)webReqst.GetResponse();
                if (webResponse.StatusCode == HttpStatusCode.OK && webResponse.ContentLength < 1024 * 1024)
                {
                    using (StreamReader reader = new StreamReader(webResponse.GetResponseStream(), encoding))
                    {
                        html = reader.ReadToEnd();
                    }
                }
            }
            catch (Exception e)
            {
                throw e;
            }
            return html;
        }


        public static bool error = false;

        public static string TcpSend(string ip, int port, string data)
        {
            ping(ip);
            if (error == true)
            {
                try
                {
                    TcpClient Myclient = new TcpClient();
                    Myclient.Connect(ip, port);
                    Stream stream = Myclient.GetStream();
                    byte[] dat = System.Text.Encoding.Default.GetBytes(data);
                    stream.Write(dat, 0, dat.Length);
                    Thread.Sleep(200);
                    Myclient.Close();
                    return "Sucess";
                }
                catch (Exception ex)
                {
                    return ex.Message.ToString();

                }
            }
            else
            {
                return "网络通信断开";
            }
        }

        public static void ping(string ip)
        {
            Ping pingSender = new Ping();
            PingReply reply = pingSender.Send(ip, 200);
            if (reply.Status == IPStatus.Success)
            {
                error = true;
            }
            else
            {
                error = false;
            }
        }
    }
}
