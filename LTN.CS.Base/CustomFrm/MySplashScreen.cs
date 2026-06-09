using DevExpress.Utils;
using DevExpress.XtraSplashScreen;
using LTN.CS.Core.Helper;
using System;

/****************************************************************
*   Copyright (c) 2018 江苏金恒,All rights reserved.
*   命名空间: LTN.CS.Base.CustomFrm
*   模块名称: MySplashScreen 
*   作用：应用启动等待画面
*   作者：016523-kolio
*	创建时间：2018/2/5 15:39:34
*   修改历史：
*****************************************************************/
namespace LTN.CS.Base.CustomFrm
{
    public partial class MySplashScreen : SplashScreen
    {
        #region 实例变量
        #endregion

        #region 构造函数      
        public MySplashScreen()
        {
            InitializeComponent();
            pictureEdit2.Image = MySpringHelper.GetImageResource("DemoSplashScreen");   // ResourceImageHelper.CreateImageFromResources("LTN.CS.Base.DemoSplashScreen.png", typeof(MySplashScreen).Assembly);
            pictureEdit1.Image = MySpringHelper.GetImageResource("JHLogo"); 
        }
        #endregion

        #region 控件事件
        #endregion

        #region 自定义事件   
        #region Overrides SplashScreen
        /// <summary>
        /// 复写进度条方法
        /// </summary>
        /// <param name="cmd"></param>
        /// <param name="arg"></param>
        public override void ProcessCommand(Enum cmd, object arg)
        {
            base.ProcessCommand(cmd, arg);
        }
        public enum SplashScreenCommand
        {
        }
        #endregion
        #endregion
    }
}
