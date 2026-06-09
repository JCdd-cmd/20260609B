using DevExpress.XtraSplashScreen;
using System;

/****************************************************************
*   Copyright (c) 2018 江苏金恒,All rights reserved.
*   命名空间: LTN.CS.Base.CustomFrm
*   模块名称: MySplashScreenForWait 
*   作用：画面加载等待画面
*   作者：016523-kolio
*	创建时间：2018/2/5 15:39:34
*   修改历史：
*****************************************************************/
namespace LTN.CS.Base.CustomFrm
{
    public partial class MySplashScreenForDataWait : SplashScreen
    {
        #region 实例变量
        #endregion

        #region 构造函数      
        public MySplashScreenForDataWait()
        {
            InitializeComponent();
        }
        #endregion

        #region 控件事件
        #endregion

        #region 自定义事件   
        #region Overrides SplashScreen
        public override void ProcessCommand(Enum cmd, object arg)
        {
            base.ProcessCommand(cmd, arg);
        }
        #endregion
        public enum SplashScreenCommand
        {
        }
        #endregion
    }
}
