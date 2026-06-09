using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using LTN.CS.Base;
using System.Management;
using LTN.CS.BLService.GI.Interface;
using LTN.CS.BaseService.BM.Interface;
using LTN.CS.BLEntities.GI;
using LTN.CS.Core.Common;
using LTN.CS.Base.Helper;
using LTN.CS.BaseEntities.BM;


/****************************************************************
*   Copyright (c) 2018 江苏金恒,All rights reserved.
*   命名空间: LTN.CS.BLForm.GI
*   模块名称: GI_Cars_Guard_UpperPCReg_Form 
*   作用：上位机注册
*   作者：001289
*	创建时间：2018/9/8 15:39:34
*   修改历史：
*****************************************************************/
namespace LTN.CS.BLForm.GI
{
    public partial class GI_Cars_Guard_UpperPCReg_Form : CoreForm
    {
        public GI_Cars_Guard_UpperPCReg_Form()
        {
            InitializeComponent();
        }

        #region 注入变量

        /// <summary>
        /// 主业务服务
        /// </summary>
        private IGI_Cars_Guard_UpperPCService MainService { get; set; }

        /// <summary>
        /// 门岗
        /// </summary>
        private IGI_Cars_Guard_PastService GI_Cars_Guard_PastService { get; set; }

        /// <summary>
        /// 用户
        /// </summary>
        private IBM_UserService BM_UserService { get; set; }

        #endregion

        #region 本机信息

        /// <summary>
        /// 计算机名
        /// </summary>
        /// <returns></returns>
        public static string GetComputerName()
        {
            try
            {
                return System.Net.Dns.GetHostName();
            }
            catch
            {
                return "unknow";
            }
            finally
            {
            }
        }

        /// <summary>
        /// 获取网卡Mac
        /// </summary>
        /// <returns></returns>
        public static string GetNetCardMacAddress()
        {
            try
            {
                string mac = "";
                ManagementClass mc = new ManagementClass("Win32_NetworkAdapterConfiguration");
                ManagementObjectCollection moc;
                moc = mc.GetInstances();
                foreach (ManagementObject mo in moc)
                {
                    if ((bool)mo["IPEnabled"] == true)
                    {
                        mac = mo["MacAddress"].ToString();
                        break;
                    }
                }
                moc.Dispose();
                mc.Dispose();

                return mac;
            }
            catch
            {
                return "unknow";
            }
            finally
            {
            }
        }

        /// <summary>
        /// 获取IP地址
        /// </summary>
        /// <returns></returns>
        public static string GetIPAddress()
        {
            try
            {
                //获取IP地址 
                string st = "";
                ManagementClass mc = new ManagementClass("Win32_NetworkAdapterConfiguration");
                ManagementObjectCollection moc;
                moc = mc.GetInstances();
                foreach (ManagementObject mo in moc)
                {
                    if ((bool)mo["IPEnabled"] == true)
                    {
                        System.Array ar;
                        ar = (System.Array)(mo.Properties["IpAddress"].Value);
                        st = ar.GetValue(0).ToString();
                        break;
                    }
                }
                moc = null;
                mc = null;
                return st;
            }
            catch
            {
                return "unknow";
            }
            finally
            {
            }
        }

        #endregion

        /// <summary>
        /// 变量：用于选择的门岗
        /// </summary>
        IList<GI_Cars_Guard_Past> pastList;

        /// <summary>
        /// 变量：用于选择的默认用户
        /// </summary>
        IList<BM_User> userList;

        /// <summary>
        /// 变量：本设备
        /// </summary>
        private GI_Cars_Guard_UpperPC thisPC;

        private void GI_Cars_Guard_UpperPCReg_Form_Load(object sender, EventArgs e)
        {
            var rs = MainService.Affairs_QueryForListByIP("10.211.55.9");
            txt_UpperPCName.Text = GetComputerName();
            txt_UpperPCMAC.Text = GetNetCardMacAddress();
            txt_UpperPCIP.Text = GetIPAddress();

            pastList= GI_Cars_Guard_PastService.Affairs_QueryForList<GI_Cars_Guard_Past>(null);
            userList= BM_UserService.Execute_QueryForList();

            lue_Past.Properties.DataSource = pastList;
            lue_DefaultLogUser.Properties.DataSource = userList;
        }

        private void gToolStripButton1_Click(object sender, EventArgs e)
        {
            thisPC = MainService.Execute_QueryByMac(txt_UpperPCMAC.Text);

            if (thisPC == null)
            {
                XtraMessageBox.Show("没有注册：" + txt_UpperPCMAC.Text);
            }
            else
            {
                XtraMessageBox.Show("已注册，设备编号为：" + thisPC.UpperPCNo);

                txt_UpperPCName.Text = thisPC.UpperPCName;
                txt_UpperPCIP.Text = thisPC.UpperPCIP;
                txt_UpperPCNo.Text = thisPC.UpperPCNo;
                lue_Past.EditValue = thisPC.Past.IntId;
                chk_DataFlag.Checked = (thisPC.DataFlag == true) ? true : false;
                lue_DefaultLogUser.EditValue = thisPC.DefaultLogUser.IntId;
                mem_UpperPCDesc.EditValue = thisPC.UpperPCDesc;
            }
        }

        private void gToolStripButton2_Click(object sender, EventArgs e)
        {
            if (notPassDataCheck()) return;

            thisPC = MainService.Execute_QueryByMac(txt_UpperPCMAC.Text);
            if (thisPC == null)
            {
                thisPC = new GI_Cars_Guard_UpperPC();
                thisPC.Past = pastList.First(o => o.IntId == (int)lue_Past.EditValue);
                //thisPC.UpperPCNo
                thisPC.UpperPCName = txt_UpperPCName.Text;
                thisPC.UpperPCDesc = mem_UpperPCDesc.Text;
                thisPC.UpperPCIP = txt_UpperPCIP.Text;
                thisPC.UpperPCMAC = txt_UpperPCMAC.Text;
                thisPC.DefaultLogUser = userList.First(o => o.IntId == (int)lue_DefaultLogUser.EditValue);
                thisPC.DataFlag = chk_DataFlag.Checked;
                thisPC.UpdateUser = MySessionHelper.LogUser;
                thisPC.CreateUser = MySessionHelper.LogUser;

                Execute_Insert();
            }
            else
            {
                thisPC.Past= pastList.First(o => o.IntId == (int)lue_Past.EditValue);
                //thisPC.UpperPCNo
                thisPC.UpperPCName = txt_UpperPCName.Text;
                thisPC.UpperPCDesc = mem_UpperPCDesc.Text;
                thisPC.UpperPCIP = txt_UpperPCIP.Text;
                //thisPC.UpperPCMAC = textEdit2.Text;
                thisPC.DefaultLogUser = userList.First(o => o.IntId == (int)lue_DefaultLogUser.EditValue);
                thisPC.DataFlag = chk_DataFlag.Checked;
                thisPC.UpdateUser = MySessionHelper.LogUser;
                //thisPC.CreateUser = MySessionHelper.LogUser;

                Execute_Update();
            }
        }

        /// <summary>
        /// 数据检查不通过
        /// </summary>
        /// <returns></returns>
        private bool notPassDataCheck()
        {
            if (txt_UpperPCName.Text.Trim() == "")
            {
                XtraMessageBox.Show("请输入设备名称！");
                txt_UpperPCName.Focus();
                return true;
            }

            if (mem_UpperPCDesc.Text.Trim()=="")
            {
                XtraMessageBox.Show("请输入设备描述！");
                mem_UpperPCDesc.Focus();
                return true;
            }

            try
            {
                pastList.First(o => o.IntId == (int)lue_Past.EditValue);
            }
            catch
            {
                XtraMessageBox.Show("请选择门岗！");
                lue_Past.Focus();
                return true;
            }

            try
            {
                userList.First(o => o.IntId == (int)lue_DefaultLogUser.EditValue);
            }
            catch
            {
                XtraMessageBox.Show("请选择默认用户！");
                lue_DefaultLogUser.Focus();
                return true;
            }
            return false;
        }

        /// <summary>
        /// 执行修改
        /// </summary>
        private void Execute_Update()
        {
            var rs = MainService.Affairs_Update(thisPC);
            if (rs is CustomDBError)
            {
                MyMessageDxUtil.ShowError($"操作失败：{((CustomDBError)rs).ErrorMsg}{Environment.NewLine}{((CustomDBError)rs).ErrorDetailMsg}");
            }
            else
            {

                XtraMessageBox.Show("修改注册成功！");
            }
        }

        /// <summary>
        /// 执行新增
        /// </summary>
        private void Execute_Insert()
        {
            var rs = MainService.Affairs_Insert(thisPC);
            if (rs is CustomDBError)
            {
                MyMessageDxUtil.ShowError($"操作失败：{((CustomDBError)rs).ErrorMsg}{Environment.NewLine}{((CustomDBError)rs).ErrorDetailMsg}");
            }
            else
            {

                XtraMessageBox.Show("新增注册成功！");
            }
        }
    }
}