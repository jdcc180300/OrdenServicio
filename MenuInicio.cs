using OrdenServicio.DataAcces;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace OrdenServicio
{
    public partial class MenuInicio : Form
    {
        DA_OrderServ da_service = new DA_OrderServ();
        private Contador menucontador;
        DataTable HistorialOS;
        string UserId;
        public MenuInicio(string userId)
        {
            InitializeComponent();
            UserId = userId;
        }

        private void MenuInicio_Load(object sender, EventArgs e)
        {
            LoadContadorReg();
            LoadTableOS();
        }

        private void LoadContadorReg()
        {
            menucontador = da_service.GetConteo(UserId);
            lblTotal1.Text = menucontador.TotalHoy;
            lblTotal2.Text = menucontador.TotalSupp;
            lblTotal3.Text = menucontador.TotalComp;
        }

        private void LoadTableOS()
        {
            //throw new NotImplementedException();
            string datehoy = DateTime.Now.ToString("yyyy-MM-dd");
            string datelast = DateTime.Now.AddDays(-60).Date.ToString("yyyy-MM-dd");
            //MessageBox.Show(datehoy, datelast);
            if(HistorialOS != null) { HistorialOS.Clear(); }    
            HistorialOS = da_service.GetLastOS(datehoy,datelast, UserId);
            dgv1.DataSource = HistorialOS;
        }

        private void btnOS_Click(object sender, EventArgs e)
        {

        }

        private void btnSupp_Click(object sender, EventArgs e)
        {

        }

        private void btnComp_Click(object sender, EventArgs e)
        {

        }

        private void dgv1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            string OrderId;
            if (e.RowIndex >= 0)
            {
                OrderId = dgv1["OrderId", e.RowIndex].Value.ToString();

                AddOrderService add = new AddOrderService(UserId, OrderId);
                add.ShowDialog();
                LoadTableOS();
            }
        }

        private void MenuInicio_Shown(object sender, EventArgs e)
        {
            dgv1.ClearSelection();
        }
    }
}
