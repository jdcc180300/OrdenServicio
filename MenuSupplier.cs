using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace OrdenServicio
{
    public partial class MenuSupplier : Form
    {
        DataAcces.DA_OrderServ da_order = new DataAcces.DA_OrderServ();
        DataTable SuppliersDT;
        string UserId, SuppId;
        public MenuSupplier(string userId)
        {
            InitializeComponent();
            UserId = userId;
        }

        private void MenuSupplier_Load(object sender, EventArgs e)
        {
            btnUpdate.Enabled = false;
            LoadOsSupplier();
        }

        private void LoadOsSupplier()
        {
            if (SuppliersDT != null) { SuppliersDT.Clear(); }
            SuppliersDT = da_order.GetListSupplier();
            dgv1.DataSource = SuppliersDT;
            foreach (DataGridViewColumn dr in dgv1.Columns)
            {
                dr.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
            dgv1.ClearSelection();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            AddSupplier addsupp = new AddSupplier();
            addsupp.ShowDialog();
            LoadOsSupplier();
            this.Cursor = Cursors.Default;
        }

        private void tbSearch__TextChanged(object sender, EventArgs e)
        {
            var bd = (DataTable)dgv1.DataSource;
            var dt = (DataTable)bd;
            dt.DefaultView.RowFilter = string.Format("NameSupp like '%{0}%' OR LocationSupp like '%{0}%' OR EntitySupp like '%{0}%'", tbSearch.Texts.Trim());
            dgv1.Refresh();
            dgv1.ClearSelection();
            ClearTexts();
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            DialogResult dialogResult = MessageBox.Show("¿Desea eliminar el proveedor?", "Eliminar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dialogResult == DialogResult.Yes)
            {
                //MessageBox.Show(dgv1.SelectedRows.Count.ToString());
                if (dgv1.SelectedRows.Count > 0)
                {
                    foreach (DataGridViewRow rowSel in dgv1.SelectedRows)
                    {
                        string SuppId = dgv1.SelectedRows[0].Cells["SupplierId"].Value.ToString();
                        if (da_order.DeleteSupplierOS(SuppId))
                        {
                            LoadOsSupplier();
                            ClearTexts();
                            MessageBox.Show("Registro eliminado con exito");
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

        private void dgv1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            pbcheck.Visible = false;
            if (e.RowIndex >= 0)
            {
                if (dgv1.SelectedRows.Count > 0)
                {
                    btnUpdate.Enabled = true;
                    string SpId = dgv1.SelectedRows[0].Cells["SupplierId"].Value.ToString();
                    string NameComp = dgv1.SelectedRows[0].Cells["NameSupp"].Value.ToString();
                    string AddresComp = dgv1.SelectedRows[0].Cells["AddresSupp"].Value.ToString();
                    string LocationComp = dgv1.SelectedRows[0].Cells["LocationSupp"].Value.ToString();
                    string EntityComp = dgv1.SelectedRows[0].Cells["EntitySupp"].Value.ToString();
                    string Attention = dgv1.SelectedRows[0].Cells["Attention"].Value.ToString();
                    string PhoneComp = dgv1.SelectedRows[0].Cells["Phone"].Value.ToString();
                    string Created = dgv1.SelectedRows[0].Cells["Created_at"].Value.ToString();
                    string Updated = dgv1.SelectedRows[0].Cells["Updated_at"].Value.ToString();
                    SuppId = SpId;
                    tbNameComp.Texts = NameComp;
                    tbAddresComp.Texts = AddresComp;
                    tbLocationComp.Texts = LocationComp;
                    tbEntityComp.Texts = EntityComp;
                    tbAttention.Texts = Attention;
                    tbPhoneComp.Texts = PhoneComp;
                    tbCreated.Texts = Created;
                    tbUpdated.Texts = Updated;
                }
                else
                {
                    ClearTexts();
                }

            }
            else
            {
                //ClearTexts();
            }
        }

        private void MenuSupplier_Shown(object sender, EventArgs e)
        {
            dgv1.ClearSelection();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            string NameSupp = tbNameComp.Texts;
            string AddresSupp = tbAddresComp.Texts;
            string LocationSupp = tbLocationComp.Texts;
            string EntitySupp = tbEntityComp.Texts;
            string Attention = tbAttention.Texts;
            string Phone = tbPhoneComp.Texts;
            string fechahoy = DateTime.Now.ToString();
            if (da_order.UpdateSupplierOS(SuppId, NameSupp, AddresSupp, LocationSupp, EntitySupp, Attention, Phone, fechahoy))
            {
                pbcheck.Visible = true;
                tbUpdated.Texts = fechahoy;
                btnUpdate.Enabled = false;
                LoadOsSupplier();
                ClearTexts();
            }
            else
            {
                MessageBox.Show("Ocurrio un error inesperado, intente mas tarde");
            }
        }
        private void ClearTexts()
        {
            btnUpdate.Enabled = false;
            SuppId = string.Empty;
            tbNameComp.Texts = string.Empty;
            tbAddresComp.Texts = string.Empty;
            tbLocationComp.Texts = string.Empty;
            tbEntityComp.Texts = string.Empty;
            tbAttention.Texts = string.Empty;
            tbPhoneComp.Texts = string.Empty;
            tbCreated.Texts = string.Empty;
            tbUpdated.Texts = string.Empty;
        }
    }
}
