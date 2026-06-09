using DevExpress.XtraSplashScreen;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace LTN.CS.BLCustomUI
{
    public partial class MySplashScreenForWait : SplashScreen
    {
        public MySplashScreenForWait()
        {
            InitializeComponent();
        }
        #region Overrides
        public override void ProcessCommand(Enum cmd, object arg)
        {
            base.ProcessCommand(cmd, arg);
        }
        #endregion
        public enum SplashScreenCommand
        {
        }
    }
}
