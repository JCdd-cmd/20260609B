using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LTN.CS.BLHardSDK.DataAnalyse
{
    public abstract class BaseBusiness
    {


        public BaseBusiness()
        {

        }

        //设置串口
        public abstract string ThroughCom { get; }
        //是否重复下发

        public abstract bool sendagain { get;} 

        //重复下发间隔秒
        public abstract int sendagaintime { get;  } //抽象属性必须是公有的

        //下发次数                                
        public abstract int sendagainnum { get;  } //抽象属性必须是公有的

        //时间
        public abstract int timenum { get; } //抽象属性必须是公有的
        /// <summary>
        /// 操作传进来的btye数组，并返回成功与否和错误信息
        /// </summary>
        /// <param name="dateByte"></param>
        /// <param name="msg"></param>
        /// <returns></returns>
        public abstract  bool getdata(string strData, out string msg); //抽象方法必须是公有的 

        public abstract bool senddata(object  type); 
    }
}
