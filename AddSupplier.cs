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
    public partial class AddSupplier : Form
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

        string NameSupp, AddresSupp, LocationSupp, EntitySupp, Attention, Phone;

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (validateForm())
            {
                NameSupp = tbNameSupp.Texts; AddresSupp = tbAddresSupp.Texts; LocationSupp = tbLocationSupp.Texts;
                EntitySupp = tbEntitySupp.Texts; Attention = tbAttention.Texts; Phone = tbPhone.Texts;
                if (da_order.saveNewSupplier(NameSupp, AddresSupp, LocationSupp, EntitySupp, Attention, Phone))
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

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnMinimize_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        public AddSupplier()
        {
            InitializeComponent();
        }

        private void AddSupplier_Load(object sender, EventArgs e)
        {
            //
        }
        private bool validateForm()
        {
            bool _isValid = true;

            if (string.IsNullOrEmpty(tbEntitySupp.Texts))
            {
                _isValid = false;
                lblad4.Visible = true;
                tbEntitySupp.Focus();
            }
            else
            {
                lblad4.Visible = false;
            }
            if (string.IsNullOrEmpty(tbLocationSupp.Texts))
            {
                _isValid = false;
                lblad3.Visible = true;
                tbLocationSupp.Focus();
            }
            else
            {
                lblad3.Visible = false;
            }
            if (string.IsNullOrEmpty(tbAddresSupp.Texts))
            {
                _isValid |= false;
                lblad2.Visible = true;
                tbAddresSupp.Focus();
            }
            else
            {
                lblad2.Visible = false;
            }
            if (string.IsNullOrEmpty(tbNameSupp.Texts))
            {
                _isValid |= false;
                lblad1.Visible = true;
                tbNameSupp.Focus();
            }
            else
            {
                lblad1.Visible = false;
            }
            return _isValid;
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

    }
}
