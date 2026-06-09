using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace LTN.CS.BLHardSDK.ICSDK
{
    public class ICSDK
    {
        #region 公用部分
        /// <summary>
        /// 打开设备
        /// </summary>
        /// <param name="nPort">usb为0</param>
        /// <param name="ulBaud">9600</param>
        /// <returns>>0为读取成功</returns>
        [DllImport(@"\ICSDK\mtx_32.dll", EntryPoint = "device_open", SetLastError = true, CharSet = CharSet.Auto, ExactSpelling = false, CallingConvention = CallingConvention.StdCall)]
        public static extern int device_open(int nPort, int ulBaud);

        /// <summary>
        /// 关闭设备
        /// </summary>
        /// <param name="icdev">设备id</param>
        /// <returns>0为成功</returns>
        [DllImport(@"\ICSDK\mtx_32.dll", EntryPoint = "device_close", SetLastError = true, CharSet = CharSet.Auto, ExactSpelling = false, CallingConvention = CallingConvention.StdCall)]
        public static extern Int16 device_close(int icdev);

        /// <summary>
        /// 控制读写器蜂鸣器的单声鸣叫延迟时间和鸣叫次数
        /// </summary>
        /// <param name="icdev">设备id</param>
        /// <param name="delaytime">蜂鸣器鸣叫时间,单位为100毫秒。其中，第一字节是一次鸣叫持续时间，第二字节是一次鸣叫停止时间(多次蜂鸣时的蜂鸣间隔时间)</param>
        /// <param name="times">蜂鸣器鸣叫次数</param>
        /// <returns>0 正确</returns>
        [DllImport(@"\ICSDK\mtx_32.dll", EntryPoint = "device_beep", SetLastError = true, CharSet = CharSet.Auto, ExactSpelling = false, CallingConvention = CallingConvention.StdCall)]
        public static extern int device_beep(int icdev, int delaytime, int times);

        #endregion

        #region  16进制和ASCII字符转换
        /// <summary>
        /// 将16进制数转换为ASCII字符
        /// </summary>
        /// <param name="sHex">输入要转换的字符串</param>
        /// <param name="sAsc">存放转换后的字符串</param>
        /// <param name="ulLength">16进制数据的字节长度</param>
        /// <returns>0 正确</returns>
        [DllImport(@"\ICSDK\mtx_32.dll", EntryPoint = "hex_asc", SetLastError = true, CharSet = CharSet.Auto, ExactSpelling = false, CallingConvention = CallingConvention.StdCall)]
        public static extern Int16 hex_asc([MarshalAs(UnmanagedType.LPArray)]byte[] sHex, [MarshalAs(UnmanagedType.LPArray)]byte[] sAsc, ulong ulLength);

        /// <summary>
        /// 将ASCII字符转换为16进制数
        /// </summary>
        /// <param name="sAsc">ASCII 字符</param>
        /// <param name="sHex">存放转换后的字符串</param>
        /// <param name="ulLength">十六进制字符的字节长度</param>
        /// <returns>0 正确</returns>
        [DllImport(@"\ICSDK\mtx_32.dll", EntryPoint = "asc_hex", SetLastError = true, CharSet = CharSet.Auto, ExactSpelling = false, CallingConvention = CallingConvention.StdCall)]
        public static extern Int16 asc_hex([MarshalAs(UnmanagedType.LPArray)]byte[] sAsc, [MarshalAs(UnmanagedType.LPArray)]byte[] sHex, ulong ulLength);
        #endregion

        #region  身份证操作

        /// <summary>
        /// 获取设备与PC机的通讯方式
        /// </summary>
        /// <param name="devicetype">设备与PC机的通讯方式，1--HID，0--串口</param>
        /// <returns></returns>
        [DllImport(@"\ICSDK\mtx_32.dll", EntryPoint = "device_gettype", SetLastError = true, CharSet = CharSet.Auto, ExactSpelling = false, CallingConvention = CallingConvention.StdCall)]
        public static extern Int16 device_gettype(byte[] devicetype);

        /// <summary>
        /// 获取设备状态
        /// </summary>
        /// <param name="icdev">设备id</param>
        /// <param name="ndev_status">0 正常;1 接触卡通道异常;2 非接卡通道异常;3 接触卡和非接卡通道异常;4 安全模块通道异常;5 接触卡和安全模块通道异常;6 非接卡和安全模块通道异常;7 接触卡、非接卡和安全模块通道异常;</param>
        /// <returns>0 正确</returns>
        [DllImport(@"\ICSDK\mtx_32.dll", EntryPoint = "get_device_status", SetLastError = true, CharSet = CharSet.Auto, ExactSpelling = false, CallingConvention = CallingConvention.StdCall)]
        public static extern int get_device_status(int icdev, byte[] ndev_status);

        /// <summary>
        /// 开始读取身份证
        /// </summary>
        /// <param name="icdev">设备id</param>
        /// <param name="message">错误信息</param>
        /// <returns>0为成功</returns>
        [DllImport(@"\ICSDK\mtx_32.dll", EntryPoint = "IDCard_ReadCard", SetLastError = true, CharSet = CharSet.Auto, ExactSpelling = false, CallingConvention = CallingConvention.StdCall)]
        public static extern Int16 IDCard_ReadCard(int icdev, [MarshalAs(UnmanagedType.LPArray)]byte[] message);

        /// <summary>
        /// 获取身份证信息
        /// </summary>
        /// <param name="icdev">设备id</param>
        /// <param name="index">0--姓名，1--性别，2--民族，3--出生日期，4--住址，5--公民身份号码，6--签发机关，7--有效期起始日期，8--有效期截止日期，9--预留区，10--照片文件名。</param>
        /// <param name="infodata">该索引对应的数据（长度在4到70之间，定义时字节长度要大于70）</param>
        /// <returns>0 正确</returns>
        [DllImport(@"\ICSDK\mtx_32.dll", EntryPoint = "IDCard_GetCardInfo", SetLastError = true, CharSet = CharSet.Auto, ExactSpelling = false, CallingConvention = CallingConvention.StdCall)]
        public static extern Int16 IDCard_GetCardInfo(int icdev, int index, [MarshalAs(UnmanagedType.LPArray)]byte[] infodata);

        /// <summary>
        /// 获取身份证卡ID号
        /// </summary>
        /// <param name="icdev">设备id</param>
        /// <param name="rlen">ID卡号长度</param>
        /// <param name="receivedata">ID卡号</param>
        /// <returns></returns>
        [DllImport(@"\ICSDK\mtx_32.dll", EntryPoint = "IDCard_Read_IDNUM", SetLastError = true, CharSet = CharSet.Auto, ExactSpelling = false, CallingConvention = CallingConvention.StdCall)]
        static extern public Int16 IDCard_Read_IDNUM(int icdev, byte[] rlen, [MarshalAs(UnmanagedType.LPArray)]byte[] receivedata);

        /// <summary>
        /// 读取身份证上的数据，同时可以设置照片保存路径。
        /// </summary>
        /// <param name="icdev">设备id</param>
        /// <param name="lpInPhoneSaveFile">照片路径</param>
        /// <param name="message">返回错误信息</param>
        /// <returns>0为正确</returns>
        [DllImport(@"\ICSDK\mtx_32.dll", EntryPoint = "IDCard_ReadCard_Extra", SetLastError = true, CharSet = CharSet.Auto, ExactSpelling = false, CallingConvention = CallingConvention.StdCall)]
        public static extern int IDCard_ReadCard_Extra(int icdev, [MarshalAs(UnmanagedType.LPArray)]byte[] lpInPhoneSaveFile, [MarshalAs(UnmanagedType.LPArray)]byte[] message);

        /// <summary>
        /// 设置二代证照片存储路径，不加照片名称
        /// </summary>
        /// <param name="photoPath">存储绝对路径，结尾不加照片名称</param>
        /// <returns>0 正确</returns>
        [DllImport(@"\ICSDK\mtx_32.dll", EntryPoint = "IDCard_SetPhotoPath", SetLastError = true, CharSet = CharSet.Auto, ExactSpelling = false, CallingConvention = CallingConvention.StdCall)]
        public static extern int IDCard_SetPhotoPath([MarshalAs(UnmanagedType.LPArray)]byte[] photoPath);

        /// <summary>
        /// 获取卡ID号
        /// </summary>
        /// <param name="icdev">设备id</param>
        /// <param name="rlen">ID卡号长度</param>
        /// <param name="receivedata">ID卡号</param>
        /// <returns>0 正确</returns>
        [DllImport(@"\ICSDK\mtx_32.dll", EntryPoint = "IDCard_Read_IDNUM", SetLastError = true, CharSet = CharSet.Auto, ExactSpelling = false, CallingConvention = CallingConvention.StdCall)]
        public static extern int IDCard_Read_IDNUM(int icdev, int rlen, [MarshalAs(UnmanagedType.LPArray)]byte[] receivedata);



        #endregion

        #region 非接触式IC卡
        /// <summary>
        /// 激活非接触式存储卡
        /// </summary>
        /// <param name="icdev"></param>
        /// <param name="delaytime"></param>
        /// <param name="cardtype"></param>
        /// <param name="cardID"></param>
        /// <returns></returns>
        [DllImport(@"\ICSDK\mtx_32.dll", EntryPoint = "rf_card", SetLastError = true, CharSet = CharSet.Auto, ExactSpelling = false, CallingConvention = CallingConvention.StdCall)]
        public static extern Int16 rf_card(int icdev, int delaytime, [MarshalAs(UnmanagedType.LPArray)]byte[] cardType, [MarshalAs(UnmanagedType.LPArray)]byte[] cardID);





        /// <summary>
        /// 对非接触式存储卡的某一个扇区进行认证
        /// </summary>
        /// <param name="icdev"></param>
        /// <param name="mode"></param>
        /// <param name="addr"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        [DllImport(@"\ICSDK\mtx_32.dll", EntryPoint = "rf_authentication", SetLastError = true, CharSet = CharSet.Auto, ExactSpelling = false, CallingConvention = CallingConvention.StdCall)]
        public static extern Int16 rf_authentication(int icdev, byte mode, byte addr, [MarshalAs(UnmanagedType.LPArray)]byte[] key);

        /// <summary>
        /// 获取非接触存储卡指定块地址的数据
        /// </summary>
        /// <param name="icdev"></param>
        /// <param name="addr"></param>
        /// <param name="readdata"></param>
        /// <returns></returns>
        [DllImport(@"\ICSDK\mtx_32.dll", EntryPoint = "rf_read", SetLastError = true, CharSet = CharSet.Auto, ExactSpelling = false, CallingConvention = CallingConvention.StdCall)]
        public static extern Int16 rf_read(int icdev, UInt32 addr, [MarshalAs(UnmanagedType.LPArray)]byte[] readdata);

        /// <summary>
        /// 设置非接触存储卡指定块地址的数据
        /// </summary>
        /// <param name="icdev"></param>
        /// <param name="addr"></param>
        /// <param name="writedata"></param>
        /// <returns></returns>
        [DllImport(@"\ICSDK\mtx_32.dll", EntryPoint = "rf_write", SetLastError = true, CharSet = CharSet.Auto, ExactSpelling = false, CallingConvention = CallingConvention.StdCall)]
        public static extern Int16 rf_write(int icdev, UInt32 addr, [MarshalAs(UnmanagedType.LPArray)]byte[] writedata);

        /// <summary>
        /// 获取非接触存储卡指定块地址的数值
        /// </summary>
        /// <param name="icdev"></param>
        /// <param name="addr"></param>
        /// <param name="readvalue"></param>
        /// <returns></returns>
        [DllImport(@"\ICSDK\mtx_32.dll", EntryPoint = "rf_readval", SetLastError = true, CharSet = CharSet.Auto, ExactSpelling = false, CallingConvention = CallingConvention.StdCall)]
        public static extern Int16 rf_readval(int icdev, int addr, [MarshalAs(UnmanagedType.LPArray)]byte[] readvalue);

        /// <summary>
        /// 设置非接触存储卡指定块地址的数值
        /// </summary>
        /// <param name="icdev"></param>
        /// <param name="addr"></param>
        /// <param name="writevalue"></param>
        /// <returns></returns>
        [DllImport(@"\ICSDK\mtx_32.dll", EntryPoint = "rf_initval", SetLastError = true, CharSet = CharSet.Auto, ExactSpelling = false, CallingConvention = CallingConvention.StdCall)]
        public static extern Int16 rf_initval(int icdev, int addr, uint writevalue);

        /// <summary>
        /// 非接触式存储卡值传送
        /// </summary>
        /// <param name="icdev"></param>
        /// <param name="nAdr"></param>
        /// <returns></returns>
        [DllImport(@"\ICSDK\mtx_32.dll", EntryPoint = "rf_transfer", SetLastError = true, CharSet = CharSet.Auto, ExactSpelling = false, CallingConvention = CallingConvention.StdCall)]
        public static extern Int16 rf_transfer(int icdev, int nAdr);



        /// <summary>
        /// 获取接触式CPU卡到位状态
        /// </summary>
        /// <param name="icdev"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        [DllImport(@"\ICSDK\mtx_32.dll", EntryPoint = "dev_cardstate", SetLastError = true, CharSet = CharSet.Auto, ExactSpelling = false, CallingConvention = CallingConvention.StdCall)]
        public static extern Int16 dev_cardstate(int icdev, ref int ndev_cardstate);



        [DllImport(@"\ICSDK\mtx_32.dll", EntryPoint = "CLCard_Open", SetLastError = true, CharSet = CharSet.Auto, ExactSpelling = false, CallingConvention = CallingConvention.StdCall)]
        public static extern Int16 CLCard_Open(int icdev, short delaytime, ref int cardtype, ref int snrlen, ref byte[] snr, ref int rlen, ref byte[] recdata);
        #endregion
    }
}