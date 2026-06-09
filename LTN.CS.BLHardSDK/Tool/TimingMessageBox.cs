using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace LTN.CS.BLHardSDK.Tool
{
    public class TimingMessageBox
    {
        System.Threading.Timer _timeoutTimer;
        string _caption;
        static MessageBoxButtons boxBtn = MessageBoxButtons.OK;
        static MessageBoxIcon boxIcon = MessageBoxIcon.None;


        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="text"></param>
        /// <param name="caption"></param>
        /// <param name="timeout"></param>
        TimingMessageBox(string text, string caption, int timeout)
        {
            _caption = caption;
            _timeoutTimer = new System.Threading.Timer(OnTimerElapsed,
                null, timeout, System.Threading.Timeout.Infinite);
            MessageBox.Show(text, caption, boxBtn, boxIcon);
        }

        /// <summary>
        /// 显示信息
        /// </summary>
        /// <param name="text"></param>
        /// <param name="caption"></param>
        /// <param name="timeout"></param>
        /// <param name="messageBoxButtons"></param>
        public static void Show(string text, string caption, MessageBoxButtons messageBoxBtn, MessageBoxIcon messageBoxIcon)
        {
            boxBtn = messageBoxBtn;
            boxIcon = messageBoxIcon;
            new TimingMessageBox(text, caption, 2000);
        }
        /// <summary>
        /// 延时函数
        /// </summary>
        /// <param name="state"></param>
        void OnTimerElapsed(object state)
        {
            IntPtr mbWnd = FindWindow(null, _caption);
            if (mbWnd != IntPtr.Zero)
                SendMessage(mbWnd, WM_CLOSE, IntPtr.Zero, IntPtr.Zero);
            _timeoutTimer.Dispose();
        }
        const int WM_CLOSE = 0x0010;
        [System.Runtime.InteropServices.DllImport("user32.dll", SetLastError = true)]
        static extern IntPtr FindWindow(string lpClassName, string lpWindowName);
        [System.Runtime.InteropServices.DllImport("user32.dll", CharSet = System.Runtime.InteropServices.CharSet.Auto)]
        static extern IntPtr SendMessage(IntPtr hWnd, UInt32 Msg, IntPtr wParam, IntPtr lParam);

    }
}
