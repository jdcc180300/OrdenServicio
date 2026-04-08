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
    public partial class OSTerminos : Form
    {
        DataAcces.DA_OrderServ da_order = new DataAcces.DA_OrderServ();
        string UserId;
        DataTable TermEng, TermEsp;
        private TermAndUses Terminos;
        public OSTerminos(string userId)
        {
            InitializeComponent();
            UserId = userId;
        }

        private void OSTerminos_Load(object sender, EventArgs e)
        {
            LoadOSTerm();
        }

        private void OSTerminos_Shown(object sender, EventArgs e)
        {
            dgv1.ClearSelection();
            dgv2.ClearSelection();
        }

        private void LoadOSTerm()
        {
            if (TermEng != null) { TermEng.Clear(); }
            if (TermEsp != null) { TermEsp.Clear(); }
            Terminos = da_order.GetTerminos();
            TermEng = Terminos.TermEng;
            TermEsp = Terminos.TermEsp;

            dgv1.DataSource = TermEng;
            dgv1.ClearSelection();

            
            dgv2.DataSource = TermEsp;
            dgv2.ClearSelection();
        }
    }
}
