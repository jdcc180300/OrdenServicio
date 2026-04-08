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
    public partial class MenuOrderService : Form
    {
        DataAcces.DA_OrderServ da_order = new DataAcces.DA_OrderServ();
        string UserId;
        bool loadcb = false;
        DataTable DataOrder;
        public MenuOrderService(string userId)
        {
            InitializeComponent();
            UserId = userId;
        }

        private void MenuOrderService_Load(object sender, EventArgs e)
        {
            LoadMultiCombos();
            dtpIni.Value = DateTime.Now.AddDays(-90);
            dtpFin.Value = DateTime.Now;
            LoadTableWithFilters();
        }

        private void LoadTableWithFilters()
        {
            //Buscar por filtro seleccionado actualmente
            try
            {
                string CompId = cb1.SelectedValue.ToString();
                string SuppId = cbSupp.SelectedValue.ToString();
                string filter = string.Empty;
                string fechaini = dtpIni.Value.ToString("yyyy-MM-dd");
                string fechafin = dtpFin.Value.ToString("yyyy-MM-dd");
                if (string.IsNullOrEmpty(filter))
                {
                    filter = filter + " WHERE ";
                }
                else
                {
                    filter = filter + " AND ";
                }
                filter = filter + " os.UserId_FK = " + UserId + " ";
                if (cb1.SelectedIndex > 0)
                {
                    if (string.IsNullOrEmpty(filter))
                    {
                        filter = filter + " WHERE ";
                    }
                    else
                    {
                        filter = filter + " AND ";
                    }
                    filter = filter + " os.CompanyId_FK = "+CompId+" ";
                }
                if (cbSupp.SelectedIndex > 0) 
                { 
                    if (string.IsNullOrEmpty(filter))
                    {
                        filter = filter + " WHERE ";
                    }
                    else
                    {
                        filter = filter + " AND ";
                    }
                    filter = filter + " os.SupplierId_FK = " + SuppId + " ";
                }
                if (cbFecha.Checked)
                {
                    if (string.IsNullOrEmpty(filter))
                    {
                        filter = filter + " WHERE ";
                    }
                    else
                    {
                        filter = filter + " AND ";
                    }
                    filter = filter + " os.DateOS BETWEEN '" + fechaini + "' AND '"+ fechafin +"'";
                }
                filter = filter + " ORDER BY OrderId DESC";
                if (DataOrder != null) { DataOrder.Clear(); }
                //MessageBox.Show(filter);
                DataOrder = da_order.LoadOrderServicesMenu(filter);
                lblTotal.Text = DataOrder.Rows.Count.ToString();
                dgv1.DataSource = DataOrder;
                dgv1.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void LoadMultiCombos()
        {
            //Combo Company
            cb1.DataSource = da_order.getCompSearch(); ;
            cb1.ValueMember = "CompId";
            cb1.DisplayMember = "NameComp";
            //Combo Supplier
            cbSupp.DataSource = da_order.get_SuppSearch(); ;
            cbSupp.ValueMember = "SupplierId";
            cbSupp.DisplayMember = "NameSupp";
            loadcb = true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            string orderId = "0";
            //MessageBox.Show(UserId);
            AddOrderService addOS = new AddOrderService(UserId,orderId);
            addOS.ShowDialog();
            LoadTableWithFilters();
            this.Cursor = Cursors.Default;
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            DialogResult dialogResult = MessageBox.Show("¿Desea eliminar esta orden de servicio?", "Eliminar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dialogResult == DialogResult.Yes)
            {
                //MessageBox.Show(dgv1.SelectedRows.Count.ToString());
                if (dgv1.SelectedRows.Count > 0)
                {
                    foreach (DataGridViewRow rowSel in dgv1.SelectedRows)
                    {
                        string OrderId = dgv1.SelectedRows[0].Cells["OrderId"].Value.ToString();
                        if (da_order.DeleteOrderService(OrderId))
                        {
                            LoadTableWithFilters();
                            MessageBox.Show("Orden de servicio eliminado");
                        }
                        else
                        {
                            MessageBox.Show("Ocurrio un error inesperado, intente mas tarde", "Error al borrar", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Seleccione una fila en la tabla primero");
                }

            }
        }

        private void tbSearch__TextChanged(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            tbSearch.Texts = string.Empty;
            LoadTableWithFilters();
        }

        private void cb1_SelectedIndexChanged(object sender, EventArgs e)
        {
            tbSearch.Texts = string.Empty;
            if (loadcb)
            {
                LoadTableWithFilters();
            }
        }

       
        private void cbSupp_SelectedIndexChanged(object sender, EventArgs e)
        {
            tbSearch.Texts = string.Empty;
            if (loadcb)
            {
                LoadTableWithFilters();
            }
        }

        private void MenuOrderService_Shown(object sender, EventArgs e)
        {
            dgv1.ClearSelection();
        }

        private void dgv1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            string OrderId;
            if (e.RowIndex >= 0)
            {
                OrderId = dgv1["OrderId", e.RowIndex].Value.ToString();
                //MessageBox.Show(OrderId);
                AddOrderService add = new AddOrderService(UserId, OrderId);
                add.ShowDialog();
                LoadTableWithFilters();
            }
        }

        private void dtpIni_CloseUp(object sender, EventArgs e)
        {
            LoadTableWithFilters();
        }

        private void dtpFin_CloseUp(object sender, EventArgs e)
        {
            LoadTableWithFilters();
        }
    }
}
