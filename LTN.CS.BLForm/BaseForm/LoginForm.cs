using DevExpress.XtraEditors;
using LTN.CS.Base.AdviceLog;
using LTN.CS.Base.ERPAPI;
using LTN.CS.Base.Helper;
using LTN.CS.BaseEntities.BM;
using LTN.CS.BaseService.BM.Interface;
using LTN.CS.Core.Common;
using LTN.CS.Core.Helper;
using System;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

namespace LTN.CS.BLForm.BaseForm
{
    //[LogAdvice]
    public partial class LoginForm : XtraForm
    {
        #region 实例变量
        private Point mouseOff;                          //鼠标移动位置变量
        private bool leftFlag;                               //标签是否为左键
        public bool isLogined;
        #endregion

        #region 注入变量
        private IBM_UserService UserService { get; set; }
        #endregion

        #region 构造函数
        public LoginForm()
        {
            InitializeComponent();
            simpleLabelItem1.Text = MyProjectConfiguration.ApplicationName;
        }
        #endregion

        #region 单击拖动
        private void NewLoginForm_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                mouseOff = new Point(-e.X, -e.Y); //得到变量的值
                leftFlag = true;                              //点击左键按下时标注为true;
            }

        }
        private void NewLoginForm_MouseMove(object sender, MouseEventArgs e)
        {
            if (leftFlag)
            {
                Point mouseSet = Control.MousePosition;
                mouseSet.Offset(mouseOff.X, mouseOff.Y); //设置移动后的位置
                Location = mouseSet;
            }
        }
        private void NewLoginForm_MouseUp(object sender, MouseEventArgs e)
        {
            if (leftFlag)
            {
                leftFlag = false;//释放鼠标后标注为false;
            }
        }
        #endregion

        #region 鼠标经过变色
        private void pictureEdit1_MouseMove(object sender, MouseEventArgs e)
        {
            pictureEdit1.BackColor = Color.DarkBlue;
        }

        private void pictureEdit1_MouseLeave(object sender, EventArgs e)
        {
            pictureEdit1.BackColor = Color.Transparent;
        }

        private void pictureEdit2_MouseMove(object sender, MouseEventArgs e)
        {
            pictureEdit2.BackColor = Color.DarkBlue;
        }

        private void pictureEdit2_MouseLeave(object sender, EventArgs e)
        {
            pictureEdit2.BackColor = Color.Transparent;
        }
        #endregion

        #region 最小化
        private void pictureEdit1_Click(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Minimized;
        }
        #endregion

        #region 关闭
        private void pictureEdit2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        #endregion

        #region 登录
        private void btn_login_Click(object sender, EventArgs e)
        {
            WaitCallback setStatuswc = (o) =>
            {
                Login(txtId.Text, Convert.ToString(txtPwd.EditValue));
            };
            ThreadPool.QueueUserWorkItem(setStatuswc);
        }

        private void TxtPwdCallBack()
        {
            Action ac = () =>
            {
                btn_login.Enabled = true;
                txtPwd.Text = string.Empty;
                txtId.Focus();
            };
            Invoke(ac);
        }

        private static bool ERPLogin(string username, string password, ref BM_User user)
        {
            string msg = string.Empty;
            string cname = string.Empty;
            string depname = string.Empty;
            bool rs = ERPAuthticationUtil.ErpLoginCheck(username, password, out msg, out cname, out depname);
            if (user == null)
            {
                user = new BM_User();
            }
            user.UserNickName = cname;
            user.UserName = username;
            user.DeptName = depname;
            user.CreateUser = new Base.BaseComm.BaseUserEntity() { IntId = 1, UserName = "系统管理员" };
            user.UpdateUser = new Base.BaseComm.BaseUserEntity() { IntId = 1, UserName = "系统管理员" };
            return rs;
        }

        /// <summary>
        /// 登陆方法
        /// </summary>
        /// <param name="username"></param>
        /// <param name="password"></param>
        //[LogPoint]
        public void AutoLogin(string username, string password)
        {
            Action ac_Btn = () =>
            {
                btn_login.Enabled = false;
            };
            Invoke(ac_Btn);
            try
            {
                object rs = UserService.Affairs_QueryByNameForLog(username, MyMD5Helper.MD5(password)); //查询对象并记录日志
                if (rs is CustomDBError)
                {
                    Action ac_Btn_Enable = () =>
                    {
                        btn_login.Enabled = true;
                    };
                    Invoke(ac_Btn_Enable);
                    MyMessageDxUtil.ShowError(((CustomDBError)rs).ErrorMsg);
                }
                else
                {
                    BM_User user = rs as BM_User;
                    BM_User userTemp = null;
                    bool rsERPLogin = ERPLogin(username, password == null ? string.Empty : password.ToString(), ref userTemp);
                    if (rsERPLogin && MyProjectConfiguration.UserERPLogin)
                    {
                        if (user == null)
                        {
                            user = userTemp;
                            var rsObj = UserService.Affairs_Insert(user);
                            if (rsObj is CustomDBError)
                            {
                                user = null;
                            }
                            else
                            {
                                rs = UserService.Affairs_QueryByNameForLog(username, MyMD5Helper.MD5(password));   //查询对象并记录日志
                                user = rs as BM_User;
                            }
                        }
                        Action ac = () =>
                        {
                            if (user != null && user.IntId > 0)
                            {
                                if (user.DataFlag != null && !user.DataFlag.Value)
                                {
                                    MyMessageDxUtil.ShowError("该账户已经禁用，请联系系统管理员");
                                    btn_login.Enabled = true;
                                }
                                else
                                {
                                    btn_login.Enabled = true;
                                    DialogResult = DialogResult.OK;
                                    MySessionHelper.ResetLoger(user.IntId, user.UserName, user.UserNickName, user.CustomSkin, new Base.BaseComm.BaseUserEntity()
                                    { IntId = user.IntId, UserName = user.UserName, UserNickName = user.UserNickName });
                                    txtPwd.Text = string.Empty;
                                    Hide();
                                }

                            }
                            else
                            {
                                MyMessageDxUtil.ShowError("系统本地用户新增失败，请联系系统管理员");
                            }
                        };
                        Invoke(ac);
                    }
                    else
                    {
                        if (user == null)
                        {
                            TxtPwdCallBack();
                            MyMessageDxUtil.ShowError("用户名不存在，请确认用户名！");
                        }
                        else if (user.DataFlag != null && !user.DataFlag.Value)
                        {
                            TxtPwdCallBack();
                            MyMessageDxUtil.ShowError("该用户已经禁用，请联系管理员！");
                        }
                        else  
                        {
                            Action ac = () =>
                            {
                                btn_login.Enabled = true;
                                DialogResult = DialogResult.OK;
                                MySessionHelper.ResetLoger(user.IntId, user.UserName, user.UserNickName, user.CustomSkin, new Base.BaseComm.BaseUserEntity()
                                { IntId = user.IntId, UserName = user.UserName, UserNickName = user.UserNickName });
                                txtPwd.Text = string.Empty;
                                Hide();
                            };
                            Invoke(ac);
                        }
                        //else if (!MyMD5Helper.MD5(password).Equals(user.Password))
                        //{
                        //    Action ac = () =>
                        //    {
                        //        btn_login.Enabled = true;
                        //        txtPwd.Text = string.Empty;
                        //        txtPwd.Focus();
                        //    };
                        //    Invoke(ac);
                        //    MyMessageDxUtil.ShowError("密码与用户名不匹配，请确认密码！");
                        //}
                    }
                }
            }
            catch (Exception ex)
            {
                Action ac_Btn_Enable = () =>
                {
                    btn_login.Enabled = true;
                };
                Invoke(ac_Btn_Enable);
                MyMessageDxUtil.ShowError(ex.Message);
            }
        }


        /// <summary>
        /// 登陆方法
        /// </summary>
        /// <param name="username"></param>
        /// <param name="password"></param>
        //[LogPoint]
        public void Login(string username, string password)
        {
            Action ac_Btn = () =>
            {
                btn_login.Enabled = false;
            };
            Invoke(ac_Btn);
            try
            {
                object rs = UserService.Affairs_QueryByNameForLog(username, MyMD5Helper.MD5(password)); //查询对象并记录日志
                if (rs is CustomDBError)
                {
                    Action ac_Btn_Enable = () =>
                    {
                        btn_login.Enabled = true;
                    };
                    Invoke(ac_Btn_Enable);
                    MyMessageDxUtil.ShowError(((CustomDBError)rs).ErrorMsg);
                }
                else
                {
                    BM_User user = rs as BM_User;
                    BM_User userTemp = null;
                    bool rsERPLogin = ERPLogin(username, password == null ? string.Empty : password.ToString(), ref userTemp);
                    if (rsERPLogin && MyProjectConfiguration.UserERPLogin)
                    {
                        if (user == null)
                        {
                            user = userTemp;
                            var rsObj = UserService.Affairs_Insert(user);
                            if (rsObj is CustomDBError)
                            {
                                user = null;
                            }
                            else
                            {
                                rs = UserService.Affairs_QueryByNameForLog(username, MyMD5Helper.MD5(password));   //查询对象并记录日志
                                user = rs as BM_User;
                            }
                        }
                        Action ac = () =>
                        {
                            if (user != null && user.IntId > 0)
                            {
                                if (user.DataFlag != null && !user.DataFlag.Value)
                                {
                                    MyMessageDxUtil.ShowError("该账户已经禁用，请联系系统管理员");
                                    btn_login.Enabled = true;
                                }
                                else
                                {
                                    btn_login.Enabled = true;
                                    DialogResult = DialogResult.OK;
                                    MySessionHelper.ResetLoger(user.IntId, user.UserName, user.UserNickName, user.CustomSkin, new Base.BaseComm.BaseUserEntity()
                                    { IntId = user.IntId, UserName = user.UserName, UserNickName = user.UserNickName });
                                    txtPwd.Text = string.Empty;
                                    Hide();
                                }

                            }
                            else
                            {
                                MyMessageDxUtil.ShowError("系统本地用户新增失败，请联系系统管理员");
                            }
                        };
                        Invoke(ac);
                    }
                    else
                    {
                        if (user == null)
                        {
                            TxtPwdCallBack();
                            MyMessageDxUtil.ShowError("用户名不存在，请确认用户名！");
                        }
                        else if (user.DataFlag != null && !user.DataFlag.Value)
                        {
                            TxtPwdCallBack();
                            MyMessageDxUtil.ShowError("该用户已经禁用，请联系管理员！");
                        }
                        else if (MyMD5Helper.MD5(password).Equals(user.Password))
                        {
                            Action ac = () =>
                            {
                                btn_login.Enabled = true;
                                DialogResult = DialogResult.OK;
                                MySessionHelper.ResetLoger(user.IntId, user.UserName, user.UserNickName, user.CustomSkin, new Base.BaseComm.BaseUserEntity()
                                { IntId = user.IntId, UserName = user.UserName, UserNickName = user.UserNickName });
                                txtPwd.Text = string.Empty;
                                Hide();
                            };
                            Invoke(ac);
                        }
                        else if (!MyMD5Helper.MD5(password).Equals(user.Password))
                        {
                            Action ac = () =>
                            {
                                btn_login.Enabled = true;
                                txtPwd.Text = string.Empty;
                                txtPwd.Focus();
                            };
                            Invoke(ac);
                            MyMessageDxUtil.ShowError("密码与用户名不匹配，请确认密码！");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Action ac_Btn_Enable = () =>
                {
                    btn_login.Enabled = true;
                };
                Invoke(ac_Btn_Enable);
                MyMessageDxUtil.ShowError(ex.Message);
            }
        }
        #endregion

        #region 回车事件

        private void txtId_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtPwd.Focus();
            }
        }
        private void txtPwd_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btn_login.Focus();
            }
        }
        #endregion

        private void LoginForm_Load(object sender, EventArgs e)
        {
            //Thread.Sleep(8000);
            AutoLogin("admin", "1@23456");
            //btn_login_Click(null,null);
        }
    }
}