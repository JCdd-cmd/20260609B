using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using LTN.CS.BLHardSDK.ICSDK;

namespace LTN.CS.BLHardSDK.SDKInterface
{
    public interface IICOperate
    {
        /// <summary>
        /// 初始化连接读卡器
        /// </summary>
        /// <param name="port">实际串口号减1</param>
        /// <returns></returns>
        bool ICInit(int port);

        /// <summary>
        /// 控制蜂鸣
        /// </summary>
        /// <param name="delaytime">第一字节 蜂鸣时长，第二字节多次鸣叫时间间隔，100ms为单位</param>
        /// <param name="time">鸣叫几次</param>
        void ICBeep(int port, int delaytime, int times);

        void closeicreader();
        string ICIDNOReadThedrd(int port);

        //#region 读身份证 

        ///// <summary>
        ///// 获取身份证号码
        ///// </summary>
        ///// <param name="port"></param>
        ///// <returns></returns>
        //string GetIDNumber(int port);

        ///// <summary>
        ///// 获取身份证全部信息(除照片)
        ///// </summary>
        ///// <param name="port"></param>
        ///// <returns></returns>
        //CA_IdentityBasic_Info GetIDCardInfoAll(int port);


        //CA_IdentityBasic_Info GetIDCardInfoAllAndPhoto(int port);
        //#endregion

        //#region 读写IC卡
        ///// <summary>
        ///// 读IC卡
        ///// </summary>
        ///// <param name="port"></param>
        ///// <returns></returns>
        //string ICIDNORead(int port);

        ///// <summary>
        ///// 写IC卡
        ///// </summary>
        ///// <param name="port"></param>
        ///// <returns></returns>
        //int ICWrite(int port, UInt32 addr, string message);
        //#endregion

        
    }
}