/*
 * 文件名：HvDeviceVideoSDK.cs
 * 创建日期：20161103修改     //20151022 
 * 文件功能：视频解码
 * 关联动态库：HvDeviceVideo.dll
 */
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.InteropServices;
using System.Threading;

namespace LTN.CS.BLHardSDK.HvDevSDK
{
    public enum player_state
    {
        PLAYER_CONNECTING = 0,
        PLAYER_PLAYING,
        PLAYER_OFF
    }

    public class VideoPlayerInfo
    {
        public IntPtr _handle;
        public string _strIP;
        public string _strURL;
    }

    public class HvDeviceVideoSDK
    {
        
        #region hvplayer部分接口定义

        [DllImport(@"\HvDevSDK\HvDeviceVideo", CallingConvention = CallingConvention.Cdecl)]
        static extern int hvdevicevideo_init();

        [DllImport(@"\HvDevSDK\HvDeviceVideo", CallingConvention = CallingConvention.Cdecl)]
        static extern IntPtr hvplayer_new(Int32 Videohwnd, [MarshalAs(UnmanagedType.AnsiBStr)]string url);

        [DllImport(@"\HvDevSDK\HvDeviceVideo", CallingConvention = CallingConvention.Cdecl)]
        static extern int hvplayer_play(IntPtr h);

        [DllImport(@"\HvDevSDK\HvDeviceVideo", CallingConvention = CallingConvention.Cdecl)]
        static extern int hvplayer_getstate(IntPtr h);

        [DllImport(@"\HvDevSDK\HvDeviceVideo", CallingConvention = CallingConvention.Cdecl)]
        static extern void hvplayer_close(IntPtr h);

        [DllImport(@"\HvDevSDK\HvDeviceVideo", CallingConvention = CallingConvention.Cdecl)]
        static extern int hvplayer_ReDraw(Int32 Videohwnd,IntPtr h);

        #endregion

        VideoPlayerInfo[] Arry_VideoPlayer = new VideoPlayerInfo[6];
        int VideoCount = 0;
        IntPtr _handle;

        public HvDeviceVideoSDK()
        {
            for (int i = 0; i < Arry_VideoPlayer.Length; i++)
            {
                Arry_VideoPlayer[i] = new VideoPlayerInfo();
            }
        }

        ~HvDeviceVideoSDK()
        {

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="showTarget"></param>
        /// <param name="ip"></param>
        /// <returns></returns>
        public bool Play(IntPtr showTarget,string ip)
        {
            string URL;
            int i;

            //初始检测设备IP
            if ((i = Arr_GetIndex(ip)) != -1)
            {
                Stop(ip);
            }

            URL = "rtsp://" + ip + ":554/h264ESVideoTest";//播放 从185取视频

            hvdevicevideo_init();

            _handle = hvplayer_new(showTarget.ToInt32(),URL);

            hvplayer_play(_handle);

            Arry_VideoPlayer[VideoCount]._handle = _handle;
            Arry_VideoPlayer[VideoCount]._strIP = ip;
            Arry_VideoPlayer[VideoCount]._strURL = URL;
            VideoCount++;

            return true;
        }

        public void Stop(string ip)
        {
            int i;
            int Count = Arr_GetIndex(ip);

            if (Count != -1)
            {
                if (Arry_VideoPlayer[Count]._handle != IntPtr.Zero)
                {
                    hvplayer_close(Arry_VideoPlayer[Count]._handle);
                    for (i = Count; i < VideoCount; i++)
                    {
                        Arry_VideoPlayer[i] = Arry_VideoPlayer[i + 1];
                    }
                    VideoCount--;
                }
            }
        }
        //视频重绘功能
        public int VideoRedraw(IntPtr showTarget,string ip)
        {
            int Count = Arr_GetIndex(ip);
            int state = 2;
            
            if (Count != -1)
            {
                if (Arry_VideoPlayer[Count]._handle != IntPtr.Zero)
                {
                    state = hvplayer_ReDraw(showTarget.ToInt32(), Arry_VideoPlayer[Count]._handle);
                }
            }
            return 0;
        }

        public player_state GetVideoState(string ip)
        {
            int Count = Arr_GetIndex(ip);
            int state = 2;
            
            if (Count != -1)
            {
                if (Arry_VideoPlayer[Count]._handle != IntPtr.Zero)
                {
                    state = hvplayer_getstate(_handle);
                }
            }

            return (player_state)state;
        }

        private int Arr_GetIndex(string IP)
        {
            int i,Index = -1;

            if (IP != "")
            {
                for (i = 0; i < VideoCount; i++)
                {
                    if (IP == Arry_VideoPlayer[i]._strIP)
                    {
                        Index = i;
                        break;
                    }
                }
            }

            return Index;
        }
    }
}
