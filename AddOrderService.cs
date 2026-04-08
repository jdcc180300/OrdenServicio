using com.itextpdf.text.pdf;
using NPOI.Util;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Text;
using System.Windows.Forms;
using static NPOI.HSSF.Util.HSSFColor;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace OrdenServicio
{
    public partial class AddOrderService : Form
    {
        // Declaraciones del API
        [System.Runtime.InteropServices.DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();
        //
        [System.Runtime.InteropServices.DllImport("user32.DLL", EntryPoint = "SendMessage")]
        private extern static void SendMessage(System.IntPtr hWnd, int wMsg, int wParam, int lParam);
        const int WM_SYSCOMMAND = 0x112;
        const int MOUSE_MOVE = 0xF012;

        //Lamada de query
        DataAcces.DA_OrderServ da_order = new DataAcces.DA_OrderServ();
        //DAtatables
        DataTable SearchComp, SearchSupp, DataDescription,DataAllocation;
        //DefaultValues
        string UserId, OrderId_FK;
        bool filled = false, loadcb = false, ispayterm = false;

        //DataClass
        DataAcces.SupplierInfo SuppInfo;
        DataAcces.CompanyInfo CompInfo;
        DataAcces.OrderService OrdServ;

        //Loaded variables
        decimal _ExchRate = 0.0M;
        string _Currency = string.Empty;
        string _CurrencyId = string.Empty;
        List<Item> _CurrencyItem;
        bool Cambio = false, editable = true;


        //To Export XLS
        System.Windows.Forms.SaveFileDialog saveFileDialog = new System.Windows.Forms.SaveFileDialog();
        public AddOrderService(string userId, string orderId)
        {
            InitializeComponent();
            UserId = userId;
            OrderId_FK = orderId;
        }

        private void AddOrderService_Load(object sender, EventArgs e)
        {
            //MessageBox.Show(UserId);
            tbTerms.Texts = string.Empty;
            tbWayToPay.Texts = string.Empty;
            tbPaymentMethod.Texts = string.Empty;
            tbCFDI.Texts = string.Empty;
            LoadMultiCombos();
            LoadOrderService();
            LoadDatatables();
            int nuevo = int.Parse(OrderId_FK);
            if(nuevo > 0)
            {
                btnPrint.Visible = true;
                btnExport.Visible = true;
                btnSave.Text = "Actualizar";
            }
            else
            {
                btnPrint.Visible = false;
                btnExport.Visible = false;
                btnSave.Text = "Guardar";
            }
            CalculateTotal();
        }

        private void LoadOrderService()
        {
            OrdServ = da_order.LoadOrderServices(OrderId_FK);
            tbFolio.Texts = OrdServ.FolioOS;
            //MessageBox.Show(OrdServ.DateOS.ToString(), dtpDate.MinDate.ToString());
            if (OrdServ.DateOS >= dtpDate.MinDate)
            {
                dtpDate.Value = OrdServ.DateOS;
            }
            tbBudgetNo.Texts = OrdServ.BudgetOS;
            if (OrdServ.DeliveryDateOS >= dtpDelivery.MinDate)
            {
                dtpDelivery.Value = OrdServ.DeliveryDateOS;
            }

            if(!string.IsNullOrEmpty(OrdServ.NameSupp))
            {
                cbSupplier.SelectedIndex = cbSupplier.FindStringExact(OrdServ.NameSupp);
                lbSupplier.Visible = false;
            }

            if (!string.IsNullOrEmpty(OrdServ.NameComp))
            {
                cbCompany.SelectedIndex = cbCompany.FindStringExact(OrdServ.NameComp);
                lbCompany.Visible = false;
            }
            if (OrdServ.CurrencyIdOS > 0)
            {
                cbCurrency.SelectedValue = OrdServ.CurrencyIdOS;
                _Currency = cbCurrency.SelectedItem.ToString();
                _CurrencyId = cbCurrency.SelectedValue.ToString();
                _ExchRate = OrdServ.ExchangeRateOS;
                tbExchangeRate.Texts = _ExchRate.ToString("N2");
            }
            ispayterm = OrdServ.IsPayTerm;
            tbTerms.Texts = OrdServ.PayTerm;
            tbWayToPay.Texts = OrdServ.WayToPay;
            tbPaymentMethod.Texts = OrdServ.PaymentMethod;
            tbCFDI.Texts = OrdServ.CFDI;
            tbRemarks.Texts = OrdServ.Remarks;
            tbRequest.Texts = OrdServ.RequestBy;
            tbAutorized.Texts = OrdServ.AuthorizedBy;
            tbReceived.Texts = OrdServ.ReceivedBy;
            tbApproved.Texts = OrdServ.ApprovedBy;
        }

        private void LoadDatatables()
        {
            DataDescription?.Clear();
            DataAllocation?.Clear();
            DataDescription = da_order.LoadFormDescriptionOs(OrderId_FK);
            DataAllocation = da_order.LoadFormAllocOs(OrderId_FK);
            DataTable dt = DataDescription;
            DataRow[] dr = dt.Select("DescriptionOs = 'IVA'");
            DataRow[] dr1 = dt.Select("DescriptionOs = 'R_ISR'");
            DataRow[] dr2 = dt.Select("DescriptionOs = 'R_IVA'");
            SetDescriptionFormat();
            SetAllocationFormat();
            if (dr.Length > 0)
            {
                cbIfIVA.Checked = true;
            }
            else
            {
                cbIfIVA.Checked = false;
            }
            if (dr1.Length > 0)
            {
                cbIfRetISR.Checked = true;
            }
            else
            {
                cbIfRetISR.Checked = false;
            }
            if (dr2.Length > 0)
            {
                cbIfRetIVA.Checked = true;
            }
            else
            {
                cbIfRetIVA.Checked = false;
            }
        }

        #region CargarValoresDefecto
        private void SetAllocationFormat()
        {
            dgv2.DataSource = DataAllocation;
            dgv2.Columns["PerAsing"].DefaultCellStyle.Format = "P2";
            dgv2.Columns["TotalPriceA"].DefaultCellStyle.Format = "N2";
            dgv2.Columns["TotalUSDA"].DefaultCellStyle.Format = "N2";

            //Color.DarkGreen;
            dgv2.Columns["PerAsing"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgv2.Columns["TotalPriceA"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgv2.Columns["TotalUSDA"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgv2.Columns["TotalPriceA"].ReadOnly = true;
            dgv2.Columns["TotalUSDA"].ReadOnly = true;
        }
        private void SetDescriptionFormat()
        {
            dgv1.DataSource = DataDescription;
            DataDescription.DefaultView.RowFilter = "TypeIVA = 0";
            DataGridViewComboBoxColumn col = (DataGridViewComboBoxColumn)dgv1.Columns["CurrencyCb"];
            col.DataSource = _CurrencyItem;
            col.ValueMember = "Id";
            col.DisplayMember = "Value";

            dgv1.Columns["QuantityOs"].DefaultCellStyle.Format = "N2";
            dgv1.Columns["UnitPrice"].DefaultCellStyle.Format = "N2";
            dgv1.Columns["TotalPrice"].DefaultCellStyle.Format = "N2";
            dgv1.Columns["TotalUSD"].DefaultCellStyle.Format = "N2";
            dgv1.Columns["ExchangeRate"].DefaultCellStyle.Format = "N2";

            dgv1.Columns["QuantityOs"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgv1.Columns["UnitPrice"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgv1.Columns["TotalPrice"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgv1.Columns["TotalUSD"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgv1.Columns["TotalPrice"].ReadOnly = true;
            dgv1.Columns["TotalUSD"].ReadOnly = true;
        }
        private void LoadMultiCombos()
        {
            //Combo Company
            DataTable dt = da_order.get_CompanyCB();
            SearchComp = dt;
            cbCompany.DataSource = dt;
            cbCompany.ValueMember = "CompId";
            cbCompany.DisplayMember = "NameComp";
            //Combo Supplier
            DataTable dt2 = da_order.get_SupplierCB();
            SearchSupp = dt2;
            cbSupplier.DataSource = da_order.get_SupplierCB();
            cbSupplier.ValueMember = "SupplierId";
            cbSupplier.DisplayMember = "NameSupp";
            //Combo Currency
            cbCurrency.DataSource = da_order.get_CurrencyCB(); ;
            cbCurrency.ValueMember = "Id";
            cbCurrency.DisplayMember = "Value";
            _CurrencyItem = da_order.get_CurrencyCB();
            loadcb = true;
            filled = true;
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
        private void tbExchangeRate_KeyPress(object sender, KeyPressEventArgs e)
        {
            onlyNumbers(sender, e);
        }
        private void onlyNumbers(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.')) { e.Handled = true; }
            // permitir un punto decimal
            if ((e.KeyChar == '.') && ((sender as CustomControl.ColorTextBox).Text.IndexOf('.') > -1)) { e.Handled = true; }
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btnMinimize_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }
        private void cbCurrency_SelectedIndexChanged(object sender, EventArgs e)
        {
            Item I = (Item)cbCurrency.SelectedItem;

            if (I != null)
            {
                string _currencyId = I.Id.ToString();
                //MessageBox.Show(_currencyId.ToString());
                tbExchangeRate.ResetText();
                _ExchRate = da_order.Get_ExchangeRate(_currencyId);
                //MessageBox.Show(_ExchRate.ToString());
                _CurrencyId = I.Id.ToString();
                _Currency = cbCurrency.Text;
                tbExchangeRate.Texts = _ExchRate.ToString("N3");
                updateAmountUSD();
            }
        }
        private void updateAmountUSD()
        {
            try
            {
                Cambio = false;
                foreach (DataGridViewRow row in dgv1.Rows)
                {
                    decimal _qty = 0.0M, _unitpx = 0.0M, _amount = 0.0M, _amountUSD = 0.0M;

                    _qty = Convert.ToDecimal(row.Cells["QuantityOs"].Value);
                    _unitpx = Convert.ToDecimal(row.Cells["UnitPrice"].Value);
                    _amount = _qty * _unitpx;
                    _amountUSD = _amount * (1 / _ExchRate);
                    row.Cells["ExchangeRate"].Value = _ExchRate;
                    row.Cells["CurrencyCb"].Value = _CurrencyId;
                    row.Cells["TotalPrice"].Value = _amount;
                    row.Cells["TotalUSD"].Value = _amountUSD;
                }
                Cambio = true;
                foreach (DataGridViewRow row in dgv2.Rows)
                {
                    decimal _amount = 0.0M, _amountUSD = 0.0M;
                    _amount = Convert.ToDecimal(row.Cells["TotalPriceA"].Value);
                    _amountUSD = _amount * (1 / _ExchRate);
                    row.Cells["ExchangeRateA"].Value = _ExchRate;
                    row.Cells["CurrencyIdA"].Value = _CurrencyId;
                    row.Cells["TotalUSDA"].Value = _amountUSD;
                }
            }
            catch (System.Exception excep)
            {
                MessageBox.Show(excep.Message);
            }
        }
        #endregion

        #region FuncionesMulticombos
        private void cbSupplier_TextChanged(object sender, EventArgs e)
        {
            if (filled)
            {
                List<string> collection = SearchSupp.AsEnumerable()
                             .Select(row => row.Field<string>("NameSupp"))
                             .ToList();
                // get the keyword to search
                string textToSearch = cbSupplier.Text.ToLower();
                lbSupplier.Visible = false; // hide the listbox, see below for why doing that
                if (String.IsNullOrEmpty(textToSearch))
                    return; // return with listbox hidden if the keyword is empty
                            //search
                string[] result = (from i in collection
                                   where i.ToLower().Contains(textToSearch)
                                   select i).ToArray();
                if (result.Length == 0)
                    return; // return with listbox hidden if nothing found

                lbSupplier.Items.Clear(); // remember to Clear before Add
                lbSupplier.Items.AddRange(result);
                lbSupplier.Visible = true; // show the listbox again
            }
        }
        private void cbSupplier_SelectedIndexChanged(object sender, EventArgs e)
        {
            //MessageBox.Show(cbSupplier.SelectedItem.ToString());
            filled = false;
            if (loadcb)
            {
                string supplierId = cbSupplier.SelectedValue.ToString();
                LoadInfoSupplier(supplierId);
            }
            
        }
        private void cbSupplier_KeyPress(object sender, KeyPressEventArgs e)
        {
            filled = true;
            if (lblS1.Visible)
            {
                lblS1.Visible = lblS2.Visible = lblS3.Visible = lblS4.Visible = lblS5.Visible = false;
            }
        }
        private void lbSupplier_SelectedIndexChanged(object sender, EventArgs e)
        {
            cbSupplier.SelectedIndex = cbSupplier.FindStringExact(lbSupplier.SelectedItem.ToString());
            lbSupplier.Visible = false;
        }
        private void LoadInfoSupplier(string supplierId)
        {
            if (!lblS1.Visible)
            {
                lblS1.Visible = lblS2.Visible = lblS3.Visible = lblS4.Visible = lblS5.Visible = true;
            }
            SuppInfo = da_order.GetSuppInfo(supplierId);
            lblS1.Text = SuppInfo.NameSupp;
            lblS2.Text = SuppInfo.AddressSupp;
            lblS3.Text = SuppInfo.CitySupp;
            lblS4.Text = SuppInfo.Attention;
            lblS5.Text = SuppInfo.PhoneSupp;
        }
        private void cbCompany_TextChanged(object sender, EventArgs e)
        {
            if (filled)
            {
                List<string> collection = SearchComp.AsEnumerable()
                             .Select(row => row.Field<string>("NameComp"))
                             .ToList();
                // get the keyword to search
                string textToSearch = cbCompany.Text.ToLower();
                lbCompany.Visible = false; // hide the listbox, see below for why doing that
                if (String.IsNullOrEmpty(textToSearch))
                    return; // return with listbox hidden if the keyword is empty
                            //search
                string[] result = (from i in collection
                                   where i.ToLower().Contains(textToSearch)
                                   select i).ToArray();
                if (result.Length == 0)
                    return; // return with listbox hidden if nothing found

                lbCompany.Items.Clear(); // remember to Clear before Add
                lbCompany.Items.AddRange(result);
                lbCompany.Visible = true; // show the listbox again
            }
        }
        private void cbCompany_SelectedIndexChanged(object sender, EventArgs e)
        {
            filled = false;
            if (loadcb)
            {
                
                string companyId = cbCompany.SelectedValue.ToString();
                LoadInfoCompany(companyId);
            }

        }
        private void cbCompany_KeyPress(object sender, KeyPressEventArgs e)
        {
            filled = true;
            if (lblC1.Visible)
            {
                lblC1.Visible = lblC2.Visible = lblC3.Visible = lblC4.Visible = lblC5.Visible = false;
            }
        }
        private void LoadInfoCompany(string companyId)
        {
            if (!lblC1.Visible)
            {
                lblC1.Visible = lblC2.Visible = lblC3.Visible = lblC4.Visible = lblC5.Visible = true;
            }
            CompInfo = da_order.GetCOmpInfo(companyId);
            lblC1.Text = CompInfo.NameComp;
            lblC2.Text = CompInfo.AddressComp;
            lblC3.Text = CompInfo.CityComp;
            lblC4.Text = CompInfo.Attention;
            lblC5.Text = CompInfo.PhoneComp;
        }
        private void lbCompany_SelectedIndexChanged(object sender, EventArgs e)
        {
            cbCompany.SelectedIndex = cbCompany.FindStringExact(lbCompany.SelectedItem.ToString());
            lbCompany.Visible = false;
        }

        #endregion

        #region DatagridViewDetalles
        private void btnAdd_Click(object sender, EventArgs e)
        {
            //Buscar factor decimal
            decimal _exchangeRate = decimal.TryParse(tbExchangeRate.Texts, out decimal _value) ? _value : 1.0M;
            Item Curr = (Item)cbCurrency.SelectedItem;
            //Agregar nueva fila
            DataRow rw = DataDescription.NewRow();
            rw["IsSaved"] = false;
            rw["QuantityOs"] = 1;
            rw["DescriptionOs"] = string.Empty;
            rw["UnitPrice"] = 0;
            rw["ExchangeRate"] = _exchangeRate;
            rw["TotalPrice"] = 0;
            rw["TotalUSD"] = 0;
            rw["TypeIVa"] = false;
            rw["CurrencyId"] = Curr.Id;
            DataDescription.Rows.Add(rw);
            DataDescription.AcceptChanges();
            dgv1.Refresh();

            /*******/
            dgv1.ClearSelection();//If you want

            int nRowIndex = dgv1.Rows.Count - 1;
            int nColumnIndex = dgv1.Columns["DescriptionOs"].Index;

            //dgv_Details.Rows[nRowIndex].Selected = true;
            // dgv_Details.Rows[nRowIndex].Cells[nColumnIndex].Selected = true;

            dgv1.CurrentCell = dgv1.Rows[nRowIndex].Cells[nColumnIndex];
            dgv1.BeginEdit(true);
            //In case if you want to scroll down as well.
            dgv1.FirstDisplayedScrollingRowIndex = nRowIndex;
        }
        private void btnRemove_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Desea eliminar este registro, no se recuperara", "Borrar registro", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation);
            if (result == DialogResult.Yes)
            {
                if (dgv1.SelectedRows.Count > 0)
                {
                    foreach (DataGridViewRow rowSel in dgv1.SelectedRows)
                    {
                        bool isSaved = bool.Parse(dgv1.SelectedRows[0].Cells["IsSaved"].Value.ToString());

                        if (isSaved)
                        {
                            string DetailId = dgv1.SelectedRows[0].Cells["DetailId"].Value.ToString();
                            if (da_order.DeleteDetailOs(DetailId))
                            {
                                //LoadOsSupplier();
                                //ClearTexts();
                                dgv1.Rows.Remove(rowSel);
                            }
                            else
                            {
                                MessageBox.Show("Ocurrio un error inesperado, intente mas tarde", "Error al borrar", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                        else
                        {
                            dgv1.Rows.Remove(rowSel);
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Seleccione una fila en la tabla primero");
                }
            }
            DataDescription.AcceptChanges();
        }
       
        private void dgv1_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            //
        }

        private void cbIfIVA_CheckedChanged(object sender, EventArgs e)
        {
            decimal _VATAmount = 0.0M;
            if (!cbIfIVA.Checked)
            {
                cbIfRetIVA.Checked = false;
                cbIfRetIVA.Enabled = false;
                tbIVA.Texts = tbIVAUSD.Texts = tbRetIVA.Texts = tbRetIVAUSD.Texts = string.Empty;
                DeleteCost(cbIfIVA.Tag.ToString());
            }
            else
            {
                cbIfRetIVA.Enabled = true;
                _VATAmount = Decimal.TryParse(tbAmountCurr.Texts, out decimal _value) ? _value : 0.0M;
                tbIVA.Texts = (_VATAmount * 0.16M).ToString("N2");
                tbIVAUSD.Texts = ((_VATAmount * 0.16M) * (1 / _ExchRate)).ToString("N2");
                InsertCost(cbIfIVA.Tag.ToString());
            }
        }
        private void cbIfRetISR_CheckedChanged(object sender, EventArgs e)
        {
            decimal _RETISR = 0.0M;
            if (!cbIfRetISR.Checked)
            {
                tbRetISR.Texts = tbRetISRUSD.Texts = string.Empty;
                DeleteCost(cbIfRetISR.Tag.ToString());
            }
            else
            {
                _RETISR = Decimal.TryParse(tbAmountCurr.Texts, out decimal _value) ? _value : 0.0M;
                tbRetISR.Texts = (_RETISR * 0.10M).ToString("N2");
                tbRetISRUSD.Texts = ((_RETISR * 0.10M) * (1 / _ExchRate)).ToString("N2");
                InsertCost(cbIfRetISR.Tag.ToString());
            }
        }

        private void cbIfRetIVA_CheckedChanged(object sender, EventArgs e)
        {
            decimal _RETIVA = 0.0M;
            if (!cbIfRetIVA.Checked)
            {
                tbRetIVA.Texts = tbRetIVAUSD.Texts = string.Empty;
                DeleteCost(cbIfRetIVA.Tag.ToString());
            }
            else
            {
                _RETIVA = Decimal.TryParse(tbIVA.Texts, out decimal _value) ? _value : 0.0M;
                //MessageBox.Show(_RETIVA.ToString());
                tbRetIVA.Texts = (_RETIVA * (2M / 3M)).ToString("N2");
                tbRetIVAUSD.Texts = ((_RETIVA * (2M / 3M)) * (1 / _ExchRate)).ToString("N2");
                InsertCost(cbIfRetIVA.Tag.ToString());
            }
        }
        private void DeleteCost(string _tag)
        {
            DataTable _details = (DataTable)dgv1.DataSource; // dw.ToTable();

            List<DataRow> toDelete = new List<DataRow>();
            foreach (DataRow row in DataDescription.Rows)
            {
                if (row["DescriptionOs"].Equals(_tag) & row["IsSaved"].Equals(true))
                {
                    string DetailId = row["DetailId"].ToString();
                    if (da_order.DeleteRealDetailOs(DetailId))
                    {
                        toDelete.Add(row);
                    }
                    else
                    {
                        MessageBox.Show("Ocurrio un error inesperado, intente mas tarde", "Error al borrar", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else if (row["DescriptionOs"].Equals(_tag))
                {
                    toDelete.Add(row);
                }
            }

            foreach (DataRow dr in toDelete)
            {
                DataDescription.Rows.Remove(dr);
            }

            DataDescription.AcceptChanges();
        }
        private void InsertCost(string _tag)
        {
            
            DataRow row; 
            decimal unitPx = 0.0M;
            string _descript = _tag;
            bool _isIncluded = true;
            _Currency = cbCurrency.SelectedItem.ToString();
            _CurrencyId = cbCurrency.SelectedValue.ToString();
            _ExchRate = Convert.ToDecimal(tbExchangeRate.Texts);

            var _ExistsCost = DataDescription.AsEnumerable().Where(x => x.Field<string>("DescriptionOs") == _tag); //.Any();
            switch (_tag)
            {
                case "IVA":
                    unitPx = string.IsNullOrEmpty(tbIVA.Texts) ? 0.0M : Convert.ToDecimal(tbIVA.Texts);
                    _descript = _tag;
                    _isIncluded = true;
                    break;
                case "R_ISR":
                    unitPx = string.IsNullOrEmpty(tbRetISR.Texts) ? 0.0M : Convert.ToDecimal(tbRetISR.Texts);
                    _descript = _tag;
                    _isIncluded = true;
                    break;
                case "R_IVA":
                    unitPx = string.IsNullOrEmpty(tbRetIVA.Texts) ? 0.0M : Convert.ToDecimal(tbRetIVA.Texts);
                    _descript = _tag;
                    _isIncluded = true;
                    break;
            }

            if (!_ExistsCost.Any())
            {
                row = DataDescription.NewRow();
                row["QuantityOs"] = 1;
                row["DescriptionOs"] = _descript;
                row["UnitPrice"] = unitPx;
                row["ExchangeRate"] = _ExchRate;
                row["TotalPrice"] = unitPx;
                row["TotalUSD"] = unitPx * (1 / _ExchRate);
                row["TypeIVA"] = _isIncluded;
                row["CurrencyId"] = _CurrencyId;
                DataDescription.Rows.Add(row);
                DataDescription.AcceptChanges();

            }
            else
            {
                foreach (DataRow Drow in _ExistsCost)
                {
                    Drow["UnitPrice"] = unitPx;
                    Drow["TotalPrice"] = unitPx;
                    Drow["TotalUSD"] = unitPx * (1 / _ExchRate);
                }
            }
            dgv1.Refresh();
        }

        private void tbExchangeRate__TextChanged(object sender, EventArgs e)
        {
            decimal _rate = Decimal.TryParse(tbExchangeRate.Texts, out decimal value) ? value : 1;
            _ExchRate = _rate;
            updateAmountUSD();
            CalculateTotal();
        }

        private void dgv1_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            DataGridViewRow row = dgv1.Rows[e.RowIndex];
            string _columnName = dgv1.Columns[e.ColumnIndex].Name;
            decimal _qty = 0.0M, _unitpx = 0.0M, _amount = 0.0M, _amountUSD = 0.0M, _ExchRate =0.0M;
            // Abort validation if cell is not in the Unit Px or Qty.
            if (_columnName.Equals("QuantityOs") || _columnName.Equals("UnitPrice") || _columnName.Equals("ExchangeRate"))
            {
                _qty = Convert.ToDecimal(row.Cells["QuantityOs"].Value);
                _unitpx = Convert.ToDecimal(row.Cells["UnitPrice"].Value);
                _ExchRate = Convert.ToDecimal(row.Cells["ExchangeRate"].Value);
                _amount = _qty * _unitpx;
                _amountUSD = _amount * (1 / _ExchRate);
                row.Cells["TotalPrice"].Value = _amount; //.ToString(NUM_DECIMALS);
                row.Cells["TotalUSD"].Value = _amountUSD; //.ToString(NUM_DECIMALS);

                CalculateTotal();
            }
            else
            {
                return;
            }
        }

        private void dgv1_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            CalculateTotal();
        }

        private void CalculateTotal()
        {
            decimal _TotalUSD = 0.0M; decimal _TotalCurr = 0.0M;
            decimal _TotalIVA = 0.0M; decimal _TotalIVAUSD = 0.0M;
            decimal _TotalRIRS = 0.0M; decimal _TotalRIVA = 0.0M;
            decimal _TotalRIRSUSD = 0.0M; decimal _TotalRIVAUSD = 0.0M;
            foreach (DataGridViewRow r in dgv1.Rows)
            {
                if (!Convert.ToBoolean(r.Cells["TypeIVA"].Value))
                {

                    _TotalUSD = _TotalUSD + Convert.ToDecimal(r.Cells["TotalUSD"].Value);
                    _TotalCurr = _TotalCurr + Convert.ToDecimal(r.Cells["TotalPrice"].Value);
                }
            }
            tbAmountUSD.Texts = tbSubtotalUSD.Texts = _TotalUSD.ToString("N2");
            tbAmountCurr.Texts = tbSubtotal.Texts = _TotalCurr.ToString("N2");


            if (cbIfIVA.Checked)
            {
                tbIVA.Texts = (_TotalCurr * 0.16M).ToString("N2");
                tbIVAUSD.Texts = ((_TotalCurr * 0.16M) * (1 / _ExchRate)).ToString("N2");

                //Total total
                _TotalIVA = (_TotalCurr * 0.16M);
                _TotalIVAUSD = ((_TotalCurr * 0.16M) * (1 / _ExchRate));
            }

            if (cbIfRetISR.Checked)
            {
                tbRetISR.Texts = (_TotalCurr * 0.10M).ToString("N2");
                tbRetISRUSD.Texts = ((_TotalCurr * 0.10M) * (1 / _ExchRate)).ToString("N2");

                //Total total

                _TotalRIRS = (_TotalCurr * 0.10M);
                _TotalRIRSUSD = ((_TotalCurr * 0.10M) * (1 / _ExchRate));
            }

            if (cbIfRetIVA.Checked)
            {
                tbRetIVA.Texts = (_TotalIVA * (2M / 3M)).ToString("N2");
                tbRetIVAUSD.Texts = ((_TotalIVA * (2M / 3M)) * (1 / _ExchRate)).ToString("N2");

                //Total total
                _TotalRIVA = (_TotalIVA * (2M / 3M));
                _TotalRIVAUSD = ((_TotalIVA * (2M / 3M)) * (1 / _ExchRate));
            }

            decimal total = _TotalCurr + _TotalIVA - _TotalRIRS - _TotalRIVA;
            decimal totalUSD = _TotalUSD + _TotalIVAUSD - _TotalRIRSUSD - _TotalRIVAUSD;
            tbTotal.Texts = total.ToString("N2");
            tbTotalUSD.Texts = totalUSD.ToString("N2");
        }

        private void dgv1_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            string colname;

            if (e.RowIndex != -1)
            {
                colname = dgv1.Columns[e.ColumnIndex].Name;
                //MessageBox.Show(colname);
                if (colname == "CurrencyCb")
                {
                    //DataGridViewRow row = dgv_Details.Rows[e.RowIndex];
                    //object selectedValue = Convert.ToString((row.Cells["Cb_CurrencyTest"] as DataGridViewComboBoxCell).FormattedValue.ToString());
                    //object selectedValue = row.Cells["Cb_CurrencyTest"].ColumnIndex.ToString();
                    //MessageBox.Show(selectedValue.ToString());
                    if (Cambio && editable)
                    {
                        CalculateDetailsAmount(e.RowIndex);
                        CalculateTotal();
                        editable = true;
                    }
                }
                else
                {
                    return;
                }
            }
        }
        private void CalculateDetailsAmount(int rowIndex)
        {
            editable = false;
            DataGridViewRow row = dgv1.Rows[rowIndex];
            decimal _qty = 0.0M, _unitpx = 0.0M, _amount = 0.0M, _amountUSD = 0.0M;
            int selectedValue = int.Parse(row.Cells["CurrencyCb"].Value.ToString());
            string selectcurrency = Convert.ToString((row.Cells["CurrencyCb"] as DataGridViewComboBoxCell).FormattedValue.ToString());
            decimal NewExchangeRate;
            if(selectedValue == 1)
            {
                NewExchangeRate = 1.0M;
            }
            else
            {
                NewExchangeRate = Decimal.TryParse(tbExchangeRate.Texts, out decimal value) ? value : 1;
            }
            _qty = Convert.ToDecimal(row.Cells["QuantityOs"].Value);
            _unitpx = Convert.ToDecimal(row.Cells["UnitPrice"].Value);
            row.Cells["ExchangeRate"].Value = NewExchangeRate;

            _amount = _qty * _unitpx;
            _amountUSD = _amount * (1 / NewExchangeRate);
            row.Cells["CurrencyCb"].Value = selectedValue;
            row.Cells["TotalPrice"].Value = _amount;
            row.Cells["TotalUSD"].Value = _amountUSD;
        }
        #endregion

        #region DatagridViewCostAlloc

        private void btnAddCostA_Click(object sender, EventArgs e)
        {
            //Buscar factor decimal
            decimal _exchangeRate = decimal.TryParse(tbExchangeRate.Texts, out decimal _value) ? _value : 1.0M;
            Item Curr = (Item)cbCurrency.SelectedItem;
            //Agregar nueva fila
            DataRow rw = DataAllocation.NewRow();
            rw["IsSavedA"] = false;
            rw["Asigned"] = string.Empty;
            rw["PerAsing"] = 0;
            rw["ExchangeRateA"] = _exchangeRate;
            rw["TotalPriceA"] = 0;
            rw["TotalUSDA"] = 0;
            rw["CurrencyIdA"] = Curr.Id;
            DataAllocation.Rows.Add(rw);
            DataAllocation.AcceptChanges();
            dgv2.Refresh();

            /*******/
            dgv2.ClearSelection();//If you want

            int nRowIndex = dgv2.Rows.Count - 1;
            int nColumnIndex = dgv2.Columns["Asigned"].Index;

            dgv2.CurrentCell = dgv2.Rows[nRowIndex].Cells[nColumnIndex];
            dgv2.BeginEdit(true);
            //In case if you want to scroll down as well.
            dgv2.FirstDisplayedScrollingRowIndex = nRowIndex;
        }
        private void btnDelCostA_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Desea eliminar este registro, no se recuperara", "Borrar registro", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation);
            if (result == DialogResult.Yes)
            {
                if (dgv2.SelectedRows.Count > 0)
                {
                    foreach (DataGridViewRow rowSel in dgv2.SelectedRows)
                    {
                        bool isSaved = bool.Parse(dgv2.SelectedRows[0].Cells["IsSavedA"].Value.ToString());

                        if (isSaved)
                        {
                            string CostAllId = dgv2.SelectedRows[0].Cells["CostAllId"].Value.ToString();
                            if (da_order.DeleteCostAllOs(CostAllId))
                            {
                                dgv2.Rows.Remove(rowSel);
                            }
                            else
                            {
                                MessageBox.Show("Ocurrio un error inesperado, intente mas tarde", "Error al borrar", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                        else
                        {
                            dgv2.Rows.Remove(rowSel);
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Seleccione una fila en la tabla primero");
                }
            }
            DataAllocation.AcceptChanges();
        }
        private void dgv2_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            DataGridViewRow row = dgv2.Rows[e.RowIndex];
            string _columnName = dgv2.Columns[e.ColumnIndex].Name;
            decimal _per = 0.0M, _TAmount = 0.0M, _amount = 0.0M, _amountUSD = 0.0M, _TAmountUSD = 0.0M, _exc = 0.0M;
            // Abort validation if cell is not in the Unit Px or Qty.
            if (_columnName.Equals("PerAsing"))
            {
                _per = Convert.ToDecimal(row.Cells["PerAsing"].Value);
                _TAmount = Convert.ToDecimal(tbTotal.Texts);
                _TAmountUSD = Convert.ToDecimal(tbTotalUSD.Texts);
                _exc = Convert.ToDecimal(row.Cells["ExchangeRateA"].Value);
                _amount = _TAmount * _per;
                _amountUSD = _TAmountUSD * _per;
                row.Cells["TotalPriceA"].Value = _amount; //.ToString(NUM_DECIMALS);
                row.Cells["TotalUSDA"].Value = _amountUSD; //.ToString(NUM_DECIMALS);
            }
            else
            {
                return;
            }
        }
        #endregion

        #region Resto del form

        /*private void cbIfTerm_CheckedChanged(object sender, EventArgs e)
        {
            if (cbIfTerm.Checked)
            {
                tbTerms.Enabled = true;
                tbTerms.ReadOnly = false;
            }
            else
            {
                tbTerms.Enabled=false;
                tbTerms.ReadOnly=true;
            }
        }*/

        private void btnExport_Click(object sender, EventArgs e)
        {
            DataTable dt1 = da_order.ExportOrdServ(OrderId_FK);
            string subtotal = tbSubtotal.Texts;
            string iva = tbIVA.Texts;
            string Total = tbTotal.Texts;
            string subtotalUSD = tbSubtotalUSD.Texts;
            string ivaUSD = tbIVAUSD.Texts;
            string TotalUSD = tbTotalUSD.Texts;
            DataRow[] dr = DataDescription.Select("TypeIVA = 0");
            DataTable dt2 = dr.CopyToDataTable();
            DataTable dt3 = DataAllocation;
            try
            {
                if (dt1.Rows.Count > 0 || dt2.Rows.Count > 0 || dt3.Rows.Count > 0)
                {
                    saveFileDialog.Filter = "EXCEL files (*.xlsx)|*.xlsx*";
                    saveFileDialog.RestoreDirectory = true;
                    saveFileDialog.FileName = "Formato de Orden de Servicio " + dtpDate.Value.ToString("dd-MM-yyyy")+".xlsx";
                    saveFileDialog.AddExtension = true;
                    if (saveFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        Cursor.Current = Cursors.WaitCursor;
                        ExportXLSX.GenerateFOS(saveFileDialog.FileName, dt1, dt2, dt3, subtotal, subtotalUSD, iva, ivaUSD, Total, TotalUSD);
                        Cursor.Current = Cursors.Default;
                        MessageBox.Show("Archivo guardado correctamente \r\n" + saveFileDialog.FileName, "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else
                    MessageBox.Show("No data to export.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            catch (Exception excp)
            {
                MessageBox.Show(excp.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            string moneda = string.Empty;
            if (cbCurrency.SelectedValue.ToString() == "2")
            {
                moneda = "MXP";
            }
            else
            {
                moneda = "USD";
            }
            //MessageBox.Show(OrderId_FK);
            DataTable dt1 = da_order.ExportOrdServ(OrderId_FK);
            decimal sbu = decimal.Parse(string.IsNullOrEmpty(tbSubtotal.Texts) ? "0" : tbSubtotal.Texts) + decimal.Parse(string.IsNullOrEmpty(tbIVA.Texts) ? "0" : tbIVA.Texts);
            string totalsub = sbu.ToString("N2") + " " + moneda;
            string subtotal = tbSubtotal.Texts+ " "+ moneda;
            string iva = string.IsNullOrEmpty(tbIVA.Texts) ? "" : tbIVA.Texts+ " " + moneda;
            string R_isr = string.IsNullOrEmpty(tbRetISR.Texts) ? "": tbRetISR.Texts + " " + moneda;
            string R_iva = string.IsNullOrEmpty(tbRetIVA.Texts) ? "" : tbRetIVA.Texts + " " + moneda;
            string Total = tbTotal.Texts + " " + moneda;
            string subtotalUSD = tbSubtotalUSD.Texts + " USD";
            string ivaUSD = tbIVAUSD.Texts + " USD";
            string R_isrUSD = tbRetISRUSD.Texts + " USD";
            string R_ivaUSD = tbRetIVAUSD.Texts + " USD";
            string TotalUSD = tbTotalUSD.Texts + " USD";
            DataTable dt2 = da_order.GetDescriptionOS(OrderId_FK);
            DataTable dt3 = DataAllocation;
            
            try
            {
                if (dt1.Rows.Count > 0 || dt2.Rows.Count > 0 || dt3.Rows.Count > 0)
                {
                    Cursor.Current = Cursors.WaitCursor;
                    string temp = Path.GetTempPath();
                    string fileName = "Formato de Orden de Servicio " + dtpDate.Value.ToString("dd-MM-yyyy");
                    string pathFile = Path.Combine(temp, fileName);
                    string compid = cbCompany.SelectedValue.ToString();
                    if(compid == "1")
                    {
                        ExportPDF.GenerateEternityOS(pathFile, dt1, dt2, dt3, subtotal, iva, Total, subtotalUSD, ivaUSD, TotalUSD, R_isr, R_iva, R_isrUSD, R_ivaUSD,totalsub, moneda);
                        LoadDatatables();
                    }
                    else
                    {
                        //MessageBox.Show("Solo para la orden de servicio Eternity");
                        ExportPDF.GenerateMontyOS(pathFile, dt1, dt2, dt3, subtotal, iva, Total, subtotalUSD, ivaUSD, TotalUSD,compid, R_isr, R_iva, R_isrUSD, R_ivaUSD, moneda);
                        LoadDatatables();
                    }
                    Cursor.Current = Cursors.Default;
                    PreviewPDF ViewPDF = new PreviewPDF(pathFile + ".pdf");
                    ViewPDF.ShowDialog();
                    ViewPDF.Dispose();
                    //System.IO.File.Delete(ViewPDF.FilePath);
                }
                else
                    MessageBox.Show("No data to export.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            catch (Exception excp)
            {
                MessageBox.Show(excp.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (isValid())
            {
                SetOrderServicesVal();
                if (da_order.SaveOrderService(OrdServ, DataDescription, DataAllocation, OrderId_FK,UserId))
                {
                    int nuevo = int.Parse(OrderId_FK);
                    if(nuevo > 0)
                    {
                        LoadOrderService();
                        LoadDatatables();
                    }
                    else
                    {
                        MessageBox.Show("Orden de servicio creado correctamente");
                        this.Close();
                    }
                }
            }
        }

        private bool isValid()
        {
            bool _isValid = true;
            string msj = string.Empty;
            if(string.IsNullOrEmpty(tbExchangeRate.Texts))
            {
                _isValid = false;
                tbExchangeRate.Focus();
                msj = "Asignar tipo de cambio";
                MessageBox.Show(msj, "Info.", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return _isValid;
            }
            if (cbSupplier.SelectedIndex <= 0)
            {
                _isValid = false;
                cbSupplier.Focus();
                msj = "Seleccione un proveedor";
                MessageBox.Show(msj, "Info.", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return _isValid;
            }
            if (cbCompany.SelectedIndex <= 0)
            {
                _isValid = false;
                cbCompany.Focus();
                msj = "Seleccione un receptor";
                MessageBox.Show(msj, "Info.", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return _isValid;
            }
            if(DataDescription.Rows.Count <= 0)
            {
                _isValid = false;
                dgv1.Focus();
                msj = "Ingrese al menos una descripcion (Servicio)";
                MessageBox.Show(msj, "Info.", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return _isValid;
            }
            if (string.IsNullOrEmpty(tbRequest.Texts))
            {
                _isValid = false;
                tbRequest.Focus();
                msj = "Falto quien solicita";
                MessageBox.Show(msj, "Info.", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return _isValid;
            }
            if (string.IsNullOrEmpty(tbAutorized.Texts))
            {
                _isValid = false;
                tbAutorized.Focus();
                msj = "Ingrese autorizacion";
                MessageBox.Show(msj, "Info.", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return _isValid;
            }
            if (string.IsNullOrEmpty(tbReceived.Texts))
            {
                _isValid = false;
                tbReceived.Focus();
                msj = "Validar quien recibe";
                MessageBox.Show(msj, "Info.", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return _isValid;
            }
            if (string.IsNullOrEmpty(tbApproved.Texts))
            {
                _isValid = false;
                tbApproved.Focus();
                msj = "Aprobación necesaria";
                MessageBox.Show(msj, "Info.", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return _isValid;
            }
            return _isValid;
        }

        private void SetOrderServicesVal()
        {
            OrdServ.FolioOS = tbFolio.Texts;
            OrdServ.DateOS = dtpDate.Value;
            OrdServ.BudgetOS = tbBudgetNo.Texts;
            OrdServ.DeliveryDateOS = dtpDelivery.Value;
            if(cbSupplier.SelectedIndex > 0)
            {
                OrdServ.SupplierId = int.Parse(cbSupplier.SelectedValue.ToString());
            }
            if (cbCompany.SelectedIndex > 0)
            {
                OrdServ.CompId = int.Parse(cbCompany.SelectedValue.ToString());
            }
            OrdServ.CurrencyIdOS = int.Parse(cbCurrency.SelectedValue.ToString());
            OrdServ.ExchangeRateOS = decimal.Parse(tbExchangeRate.Texts);
            //MessageBox.Show(OrdServ.ExchangeRateOS.ToString());
            if (string.IsNullOrEmpty(tbTerms.Texts))
            {
                ispayterm = false;
            }
            else
            {
                ispayterm = true;
            }
            OrdServ.IsPayTerm = ispayterm;
            OrdServ.PayTerm = tbTerms.Texts;
            OrdServ.WayToPay = tbWayToPay.Texts;
            OrdServ.PaymentMethod = tbPaymentMethod.Texts;
            OrdServ.CFDI = tbCFDI.Texts;
            OrdServ.Remarks = tbRemarks.Texts;
            OrdServ.RequestBy = tbRequest.Texts;
            OrdServ.AuthorizedBy = tbAutorized.Texts;
            OrdServ.ReceivedBy = tbReceived.Texts;
            OrdServ.ApprovedBy = tbApproved.Texts;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void tbRequest__TextChanged(object sender, EventArgs e)
        {
            tbReceived.Texts = tbRequest.Texts;
        }

        private void tbAutorized__TextChanged(object sender, EventArgs e)
        {
            tbApproved.Texts = tbAutorized.Texts;
        }

        #endregion

    }
}
