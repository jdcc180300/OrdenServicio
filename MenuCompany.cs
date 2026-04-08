using OrdenServicio.DataAcces;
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
    public partial class MenuCompany : Form
    {
        DA_OrderServ da_order = new DA_OrderServ();
        DataTable SuppliersDT;
        string UserId,CompanyId;

        public MenuCompany(string userId)
        {
            InitializeComponent();
            UserId = userId;
        }

        private void MenuCompany_Load(object sender, EventArgs e)
        {
            btnUpdate.Enabled = false;
            LoadOSCompany();
        }

        private void LoadOSCompany()
        {
            if (SuppliersDT != null) { SuppliersDT.Clear(); }
            SuppliersDT = da_order.GetListCompany();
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
            AddCompany add = new AddCompany();
            add.ShowDialog();
            LoadOSCompany();
            this.Cursor = Cursors.WaitCursor;
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            DialogResult dialogResult = MessageBox.Show("¿Desea eliminar esta compañia?", "Eliminar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dialogResult == DialogResult.Yes)
            {
                //MessageBox.Show(dgv1.SelectedRows.Count.ToString());
                if(dgv1.SelectedRows.Count > 0)
                {
                    foreach (DataGridViewRow rowSel in dgv1.SelectedRows)
                    {
                        string CompId = dgv1.SelectedRows[0].Cells["CompId"].Value.ToString();
                        if (da_order.DeleteCompanyOS(CompId))
                        {
                            LoadOSCompany();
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
                    MessageBox.Show("Seleccione una compañia en la tabla primero");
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
                    string comp = dgv1.SelectedRows[0].Cells["CompId"].Value.ToString();
                    string NameComp = dgv1.SelectedRows[0].Cells["NameComp"].Value.ToString();
                    string AddresComp = dgv1.SelectedRows[0].Cells["AddresComp"].Value.ToString();
                    string LocationComp = dgv1.SelectedRows[0].Cells["LocationComp"].Value.ToString();
                    string EntityComp = dgv1.SelectedRows[0].Cells["EntityComp"].Value.ToString();
                    string CPComp = dgv1.SelectedRows[0].Cells["CPComp"].Value.ToString();
                    string RFCComp = dgv1.SelectedRows[0].Cells["RFCComp"].Value.ToString();
                    string Attention = dgv1.SelectedRows[0].Cells["Attention"].Value.ToString();
                    string PhoneComp = dgv1.SelectedRows[0].Cells["PhoneComp"].Value.ToString();
                    string Created = dgv1.SelectedRows[0].Cells["Created_at"].Value.ToString();
                    string Updated = dgv1.SelectedRows[0].Cells["Updated_at"].Value.ToString();
                    CompanyId = comp;
                    tbNameComp.Texts = NameComp;
                    tbAddresComp.Texts = AddresComp;
                    tbLocationComp.Texts = LocationComp;
                    tbEntityComp.Texts = EntityComp;
                    tbCPComp.Texts = CPComp;
                    tbRFCComp.Texts = RFCComp;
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

        private void tbSearch__TextChanged(object sender, EventArgs e)
        {
            var bd = (DataTable)dgv1.DataSource;
            var dt = (DataTable)bd;
            dt.DefaultView.RowFilter = string.Format("NameComp like '%{0}%' OR LocationComp like '%{0}%' OR CPComp like '%{0}%'", tbSearch.Texts.Trim());
            dgv1.Refresh();
            dgv1.ClearSelection();
            ClearTexts();

        }

        private void MenuCompany_Shown(object sender, EventArgs e)
        {
            dgv1.ClearSelection();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            string NameComp = tbNameComp.Texts;
            string AddresComp = tbAddresComp.Texts;
            string LocationComp = tbLocationComp.Texts;
            string EntityComp = tbEntityComp.Texts;
            string CPComp = tbCPComp.Texts;
            string RFCComp = tbRFCComp.Texts;
            string Attention = tbAttention.Texts;
            string PhoneComp = tbPhoneComp.Texts;
            string fechahoy = DateTime.Now.ToString();
            if (da_order.UpdateCompanyOS(CompanyId,NameComp,AddresComp,LocationComp,EntityComp,CPComp,RFCComp,Attention,PhoneComp, fechahoy))
            {
                pbcheck.Visible = true;
                tbUpdated.Texts = fechahoy;
                btnUpdate.Enabled = false;
                LoadOSCompany();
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
            CompanyId = string.Empty;
            tbNameComp.Texts = string.Empty;
            tbAddresComp.Texts = string.Empty;
            tbLocationComp.Texts = string.Empty;
            tbEntityComp.Texts = string.Empty;
            tbCPComp.Texts = string.Empty;
            tbRFCComp.Texts = string.Empty;
            tbAttention.Texts = string.Empty;
            tbPhoneComp.Texts = string.Empty;
            tbCreated.Texts = string.Empty;
            tbUpdated.Texts = string.Empty;
        }
    }
}
