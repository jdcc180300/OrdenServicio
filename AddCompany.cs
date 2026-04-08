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
    public partial class AddCompany : Form
    {
        // Declaraciones del API
        [System.Runtime.InteropServices.DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();
        //
        [System.Runtime.InteropServices.DllImport("user32.DLL", EntryPoint = "SendMessage")]
        private extern static void SendMessage(System.IntPtr hWnd, int wMsg, int wParam, int lParam);
        const int WM_SYSCOMMAND = 0x112;
        const int MOUSE_MOVE = 0xF012;
        DataAcces.DA_OrderServ da_order = new DataAcces.DA_OrderServ();

        string NameComp, AddresComp, LocalComp, EntityComp, CpComp, RfcComp, AttentionComp, PhoneComp;
        public AddCompany()
        {
            InitializeComponent();
        }

        private void AddCompany_Load(object sender, EventArgs e)
        {

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnMinimize_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void lblTitle_MouseMove(object sender, MouseEventArgs e)
        {
            moverForm();
        }
        private void moverForm()
        {
            ReleaseCapture();
            SendMessage(this.Handle, WM_SYSCOMMAND, MOUSE_MOVE, 0);
        }

        private void btnAdd_Click_1(object sender, EventArgs e)
        {
            if (validateForm())
            {
                NameComp = tbNameComp.Texts; AddresComp = tbAddresComp.Texts; LocalComp = tbLocationComp.Texts;
                EntityComp = tbEntityComp.Texts; CpComp = tbCPComp.Texts; RfcComp = tbRFCComp.Texts; 
                AttentionComp = tbAttentionComp.Texts; PhoneComp = tbPhoneComp.Texts;
                if (da_order.saveNewCompany(NameComp, AddresComp, LocalComp, EntityComp, CpComp, RfcComp, AttentionComp, PhoneComp))
                {
                    MessageBox.Show("Agregado con éxito");
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Ocurrio un error inesperado, intente mas tarde", "Error");
                }
            }

        }

        private bool validateForm()
        {
            bool _isValid = true;

            if (string.IsNullOrEmpty(tbRFCComp.Texts))
            {
                _isValid = false;
                lblad6.Visible = true;
                tbRFCComp.Focus();
            }
            else
            {
                lblad6.Visible = false;
            }

            if (string.IsNullOrEmpty(tbCPComp.Texts))
            {
                _isValid = false;
                lblad5.Visible = true;
                tbCPComp.Focus();
            }
            else
            {
                lblad5.Visible = false;
            }
            if (string.IsNullOrEmpty(tbEntityComp.Texts))
            {
                _isValid = false;
                lblad4.Visible = true;
                tbEntityComp.Focus();
            }
            else
            {
                lblad4.Visible = false;
            }
            if (string.IsNullOrEmpty(tbLocationComp.Texts))
            {
                _isValid = false;
                lblad3.Visible = true;
                tbLocationComp.Focus();
            }
            else
            {
                lblad3.Visible = false;
            }
            if (string.IsNullOrEmpty(tbAddresComp.Texts))
            {
                _isValid |= false;
                lblad2.Visible = true;
                tbAddresComp.Focus();
            }
            else
            {
                lblad2.Visible = false;
            }
            if (string.IsNullOrEmpty(tbNameComp.Texts))
            {
                _isValid |= false;
                lblad1.Visible = true;
                tbNameComp.Focus();
            }
            else
            {
                lblad1.Visible = false;
            }
            return _isValid;
        }
    }
}
