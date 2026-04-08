using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Deployment.Application;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace OrdenServicio
{
    public partial class InicioSesion : Form
    {
        // Declaraciones del API
        [System.Runtime.InteropServices.DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();
        //
        [System.Runtime.InteropServices.DllImport("user32.DLL", EntryPoint = "SendMessage")]
        private extern static void SendMessage(System.IntPtr hWnd, int wMsg, int wParam, int lParam);
        const int WM_SYSCOMMAND = 0x112;
        const int MOUSE_MOVE = 0xF012;
        bool viewPass = false;


        DataAcces.DA_User da_user = new DataAcces.DA_User();
        public InicioSesion()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }


        private void btnViewPass_Click(object sender, EventArgs e)
        {
            if (viewPass)
            {
                tbPass.PasswordChar = true;
                this.btnViewPass.Image = Properties.Resources.eye;
                viewPass = false;
            }
            else
            {
                tbPass.PasswordChar = false;
                this.btnViewPass.Image = Properties.Resources.hidden;
                viewPass = true;
            }
        }

        private void tbPass_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                if (!string.IsNullOrEmpty(tbUser.Texts.Trim()) )
                {
                    if (!string.IsNullOrEmpty(tbPass.Texts.Trim()))
                    {
                        login();
                    }
                    else
                    {
                        MessageBox.Show("Ingrese su contraseña");
                    }
                }
                else
                {
                    MessageBox.Show("Ingrese su nombre de usuario");
                }
            }
        }

        private void login()
        {
            try
            {
                this.Cursor = Cursors.WaitCursor;
                //Remove Space and Validate Text Spacing
                string user = tbUser.Texts.Trim();
                string pass = tbPass.Texts.Trim();

                DataAcces.Users User = da_user.Login(user, pass);

                if (User.success)
                {
                    //Save Propeties on Default Settings project
                    Properties.Settings.Default.UserName = user;
                    Properties.Settings.Default.Save();
                    string userId = User.userId;
                    //MessageBox.Show(userId);
                    MainMenu dashboardMan = new MainMenu(userId);
                    dashboardMan.Show();
                    this.Cursor = Cursors.Default;
                    this.Hide();
                }
                else
                {
                    this.Cursor = Cursors.Default;
                    MessageBox.Show(User.message);

                }
            }
            catch (Exception ex)
            {
                this.Cursor = Cursors.Default;
                MessageBox.Show(ex.ToString());
            }
        }

        private void moverForm()
        {
            ReleaseCapture();
            SendMessage(this.Handle, WM_SYSCOMMAND, MOUSE_MOVE, 0);
        }

        private void pnlMain_MouseMove(object sender, MouseEventArgs e)
        {
            moverForm();
        }

        private void InicioSesion_Load(object sender, EventArgs e)
        {
            InstallUpdateSyncWithInfo();
            

            tbUser.Texts = Properties.Settings.Default.UserName;
            if (!string.IsNullOrWhiteSpace(tbUser.Texts))
            {
                this.SelectNextControl(this.ActiveControl, true, true, true, true);
                tbPass.Focus();
            }
        }

        private void InstallUpdateSyncWithInfo()
        {
            if (ApplicationDeployment.IsNetworkDeployed)
            {
                ApplicationDeployment ad = ApplicationDeployment.CurrentDeployment;
                lblVersion.Text = "V." + ad.CurrentVersion.ToString();
            }
            else
            {
                lblVersion.Text = "V." + ProductVersion;
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            login();
        }
    }
}
