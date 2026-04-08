using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace OrdenServicio
{
    public partial class MainMenu : Form
    { 
        // Declaraciones del API
        [System.Runtime.InteropServices.DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();
        //
        [System.Runtime.InteropServices.DllImport("user32.DLL", EntryPoint = "SendMessage")]
        private extern static void SendMessage(System.IntPtr hWnd, int wMsg, int wParam, int lParam);
        const int WM_SYSCOMMAND = 0x112;
        const int MOUSE_MOVE = 0xF012;
        string UserId;
        public MainMenu(string userId)
        {
            InitializeComponent();
            UserId = userId;
        }

        private void MenuOrdenServ_Load(object sender, EventArgs e)
        {
            //this.Cursor = Cursors.WaitCursor;
            pnlData.Controls.Clear();
            MenuInicio MainLoad = new MenuInicio(UserId); //Load into the panel the main menu and show it
            MainLoad.TopLevel = false;
            MainLoad.FormBorderStyle = FormBorderStyle.None;
            MainLoad.Dock = DockStyle.Fill;
            pnlData.Controls.Add(MainLoad);
            MainLoad.Show();
            //this.Cursor = Cursors.Default;
        }

        private void pnlTop_MouseMove(object sender, MouseEventArgs e)
        {
            moverForm();
        }
        private void moverForm()
        {
            ReleaseCapture();
            SendMessage(this.Handle, WM_SYSCOMMAND, MOUSE_MOVE, 0);
        }
        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnMinimize_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void btnRestore_Click(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Normal)
            {
                this.WindowState = FormWindowState.Maximized;
                btnRestore.Image = Properties.Resources.Restore;
            }
            else
            {
                this.WindowState = FormWindowState.Normal;
                btnRestore.Image = Properties.Resources.Maximize;
            }

            this.Refresh();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            pnlData.Controls.Clear();
            MenuInicio MainLoad = new MenuInicio(UserId); //Load into the panel the main menu and show it
            MainLoad.TopLevel = false;
            MainLoad.FormBorderStyle = FormBorderStyle.None;
            MainLoad.Dock = DockStyle.Fill;
            pnlData.Controls.Add(MainLoad);
            MainLoad.Show();
            this.Cursor = Cursors.Default;
        }

        private void btnOrders_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            pnlData.Controls.Clear();
            //MessageBox.Show(UserId);
            MenuOrderService OSLoad = new MenuOrderService(UserId); //Load into the panel the main menu and show it
            OSLoad.TopLevel = false;
            OSLoad.FormBorderStyle = FormBorderStyle.None;
            OSLoad.Dock = DockStyle.Fill;
            pnlData.Controls.Add(OSLoad);
            OSLoad.Show();
            this.Cursor = Cursors.Default;
        }

        private void btnSupplier_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            pnlData.Controls.Clear();
            MenuSupplier SuppLoad = new MenuSupplier(UserId); //Load into the panel the main menu and show it
            SuppLoad.TopLevel = false;
            SuppLoad.FormBorderStyle = FormBorderStyle.None;
            SuppLoad.Dock = DockStyle.Fill;
            pnlData.Controls.Add(SuppLoad);
            SuppLoad.Show();
            this.Cursor = Cursors.Default;
        }

        private void btnCompany_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            pnlData.Controls.Clear();
            MenuCompany CompLoad = new MenuCompany(UserId); //Load into the panel the main menu and show it
            CompLoad.TopLevel = false;
            CompLoad.FormBorderStyle = FormBorderStyle.None;
            CompLoad.Dock = DockStyle.Fill;
            pnlData.Controls.Add(CompLoad);
            CompLoad.Show();
            this.Cursor = Cursors.Default;
        }

        private void btnTerm_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            pnlData.Controls.Clear();
            OSTerminos Osterm = new OSTerminos(UserId); //Load into the panel the main menu and show it
            Osterm.TopLevel = false;
            Osterm.FormBorderStyle = FormBorderStyle.None;
            Osterm.Dock = DockStyle.Fill;
            pnlData.Controls.Add(Osterm);
            Osterm.Show();
            this.Cursor = Cursors.Default;
        }
    }
}
