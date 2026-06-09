using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace LTN.CS.BLHardSDK.SDKInterface
{
    public interface IVideoOperate
    {
        /// <summary>
        /// 登陆
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="port"></param>
        /// <param name="userName"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        bool Login(string ip, int port, string userName, string password);

        /// <summary>
        /// 关闭
        /// </summary>
        /// <returns></returns>
        bool Logout();

        bool LogoutWithUserId(int UserId);


        int play( PictureBox pb, int i);
        /// <summary>
        /// 抓拍图片
        /// </summary>
        /// <param name="iChannelNum"></param>
        /// <param name="ipSavePath"></param>
        /// <returns></returns>
        bool JPEGCapturePicture(int iChannelNum, string ipSavePath);
        /// <summary>
        /// 抓拍图片缓存
        /// </summary>
        /// <param name="iChannelNum"></param>
        /// <param name="ipSavePath"></param>
        /// <returns></returns>
        bool JPEGCapturePictureNEW(int iChannelNum, string ipSavePath);

        bool JPEGCapturePictureWithOutLogin(int iChannelNum, string ipSavePath, int _UserId,out string failMsg);

    }
}
