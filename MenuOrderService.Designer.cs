namespace OrdenServicio
{
    partial class MenuOrderService
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.pnlData = new System.Windows.Forms.Panel();
            this.pnldgv = new System.Windows.Forms.Panel();
            this.cpdgv = new CustomControl.CustomPanel();
            this.dgv1 = new System.Windows.Forms.DataGridView();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label5 = new System.Windows.Forms.Label();
            this.pnlFiltro = new System.Windows.Forms.Panel();
            this.cp1 = new CustomControl.CustomPanel();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.lblBusqueda = new System.Windows.Forms.Label();
            this.tbSearch = new CustomControl.ColorTextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.cbSupp = new System.Windows.Forms.ComboBox();
            this.lbl_Replace = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.cbFecha = new System.Windows.Forms.CheckBox();
            this.label4 = new System.Windows.Forms.Label();
            this.dtpFin = new System.Windows.Forms.DateTimePicker();
            this.dtpIni = new System.Windows.Forms.DateTimePicker();
            this.gb1 = new System.Windows.Forms.GroupBox();
            this.lblTotal = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.pnlOptions = new System.Windows.Forms.Panel();
            this.btnRemove = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.cb1 = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.OrderId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FolioOS = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DateOS = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NameSupp = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NameComp = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Amount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PayTerm = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Remarks = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RequestBy = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.AuthorizedBy = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlMain.SuspendLayout();
            this.pnlData.SuspendLayout();
            this.pnldgv.SuspendLayout();
            this.cpdgv.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv1)).BeginInit();
            this.panel1.SuspendLayout();
            this.pnlFiltro.SuspendLayout();
            this.cp1.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.gb1.SuspendLayout();
            this.pnlOptions.SuspendLayout();
            this.pnlTop.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlMain
            // 
            this.pnlMain.Controls.Add(this.pnlData);
            this.pnlMain.Controls.Add(this.pnlTop);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(0, 0);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(1000, 594);
            this.pnlMain.TabIndex = 0;
            // 
            // pnlData
            // 
            this.pnlData.Controls.Add(this.pnldgv);
            this.pnlData.Controls.Add(this.pnlFiltro);
            this.pnlData.Controls.Add(this.pnlOptions);
            this.pnlData.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlData.Location = new System.Drawing.Point(0, 35);
            this.pnlData.Name = "pnlData";
            this.pnlData.Size = new System.Drawing.Size(1000, 559);
            this.pnlData.TabIndex = 2;
            // 
            // pnldgv
            // 
            this.pnldgv.AutoScroll = true;
            this.pnldgv.Controls.Add(this.cpdgv);
            this.pnldgv.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnldgv.Font = new System.Drawing.Font("Myanmar Text", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnldgv.Location = new System.Drawing.Point(0, 120);
            this.pnldgv.Name = "pnldgv";
            this.pnldgv.Padding = new System.Windows.Forms.Padding(10, 5, 10, 5);
            this.pnldgv.Size = new System.Drawing.Size(1000, 439);
            this.pnldgv.TabIndex = 2;
            // 
            // cpdgv
            // 
            this.cpdgv.BackColor = System.Drawing.Color.White;
            this.cpdgv.BorderColor = System.Drawing.Color.Black;
            this.cpdgv.BorderFocusColor = System.Drawing.Color.HotPink;
            this.cpdgv.BorderRadius = 5;
            this.cpdgv.BorderSize = 1;
            this.cpdgv.Controls.Add(this.dgv1);
            this.cpdgv.Controls.Add(this.panel1);
            this.cpdgv.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cpdgv.Location = new System.Drawing.Point(10, 5);
            this.cpdgv.Name = "cpdgv";
            this.cpdgv.Padding = new System.Windows.Forms.Padding(2);
            this.cpdgv.Size = new System.Drawing.Size(980, 429);
            this.cpdgv.TabIndex = 22;
            this.cpdgv.UnderlinedStyle = false;
            // 
            // dgv1
            // 
            this.dgv1.AllowUserToAddRows = false;
            this.dgv1.AllowUserToDeleteRows = false;
            this.dgv1.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgv1.BackgroundColor = System.Drawing.Color.White;
            this.dgv1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.Teal;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Myanmar Text", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgv1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.OrderId,
            this.FolioOS,
            this.DateOS,
            this.NameSupp,
            this.NameComp,
            this.Amount,
            this.PayTerm,
            this.Remarks,
            this.RequestBy,
            this.AuthorizedBy});
            this.dgv1.Cursor = System.Windows.Forms.Cursors.Default;
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Myanmar Text", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle7.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv1.DefaultCellStyle = dataGridViewCellStyle7;
            this.dgv1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv1.EnableHeadersVisualStyles = false;
            this.dgv1.Location = new System.Drawing.Point(2, 32);
            this.dgv1.Name = "dgv1";
            this.dgv1.ReadOnly = true;
            this.dgv1.RowTemplate.DefaultCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv1.RowTemplate.Height = 30;
            this.dgv1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv1.Size = new System.Drawing.Size(976, 395);
            this.dgv1.TabIndex = 2;
            this.dgv1.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv1_CellDoubleClick);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.label5);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(2, 2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(976, 30);
            this.panel1.TabIndex = 1;
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(49)))), ((int)(((byte)(67)))));
            this.label5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label5.Font = new System.Drawing.Font("Bahnschrift", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(0, 0);
            this.label5.Name = "label5";
            this.label5.Padding = new System.Windows.Forms.Padding(15, 0, 15, 0);
            this.label5.Size = new System.Drawing.Size(976, 30);
            this.label5.TabIndex = 1;
            this.label5.Text = "Orden de servicio:";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlFiltro
            // 
            this.pnlFiltro.Controls.Add(this.cp1);
            this.pnlFiltro.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFiltro.Font = new System.Drawing.Font("Myanmar Text", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlFiltro.Location = new System.Drawing.Point(0, 40);
            this.pnlFiltro.Name = "pnlFiltro";
            this.pnlFiltro.Padding = new System.Windows.Forms.Padding(10, 3, 10, 3);
            this.pnlFiltro.Size = new System.Drawing.Size(1000, 80);
            this.pnlFiltro.TabIndex = 1;
            // 
            // cp1
            // 
            this.cp1.BackColor = System.Drawing.Color.White;
            this.cp1.BorderColor = System.Drawing.Color.Black;
            this.cp1.BorderFocusColor = System.Drawing.Color.HotPink;
            this.cp1.BorderRadius = 5;
            this.cp1.BorderSize = 1;
            this.cp1.Controls.Add(this.groupBox3);
            this.cp1.Controls.Add(this.groupBox2);
            this.cp1.Controls.Add(this.groupBox1);
            this.cp1.Controls.Add(this.gb1);
            this.cp1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cp1.Location = new System.Drawing.Point(10, 3);
            this.cp1.Name = "cp1";
            this.cp1.Padding = new System.Windows.Forms.Padding(10, 3, 3, 3);
            this.cp1.Size = new System.Drawing.Size(980, 74);
            this.cp1.TabIndex = 20;
            this.cp1.UnderlinedStyle = false;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.lblBusqueda);
            this.groupBox3.Controls.Add(this.tbSearch);
            this.groupBox3.Dock = System.Windows.Forms.DockStyle.Left;
            this.groupBox3.Font = new System.Drawing.Font("Microsoft Himalaya", 6F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox3.Location = new System.Drawing.Point(672, 3);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox3.Size = new System.Drawing.Size(280, 68);
            this.groupBox3.TabIndex = 26;
            this.groupBox3.TabStop = false;
            // 
            // lblBusqueda
            // 
            this.lblBusqueda.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblBusqueda.AutoSize = true;
            this.lblBusqueda.Font = new System.Drawing.Font("Myanmar Text", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBusqueda.Location = new System.Drawing.Point(5, 27);
            this.lblBusqueda.Name = "lblBusqueda";
            this.lblBusqueda.Size = new System.Drawing.Size(67, 21);
            this.lblBusqueda.TabIndex = 31;
            this.lblBusqueda.Text = "Busqueda:";
            // 
            // tbSearch
            // 
            this.tbSearch.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.tbSearch.BackColor = System.Drawing.Color.White;
            this.tbSearch.BorderColor = System.Drawing.Color.DimGray;
            this.tbSearch.BorderFocusColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(135)))), ((int)(((byte)(135)))));
            this.tbSearch.BorderRadius = 3;
            this.tbSearch.BorderSize = 1;
            this.tbSearch.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.tbSearch.Font = new System.Drawing.Font("Nirmala UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbSearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.tbSearch.Location = new System.Drawing.Point(71, 25);
            this.tbSearch.MaxLength = 32767;
            this.tbSearch.Multiline = false;
            this.tbSearch.Name = "tbSearch";
            this.tbSearch.Padding = new System.Windows.Forms.Padding(3);
            this.tbSearch.PasswordChar = false;
            this.tbSearch.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.tbSearch.PlaceholderText = "";
            this.tbSearch.ReadOnly = false;
            this.tbSearch.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.tbSearch.SelectionStart = 0;
            this.tbSearch.Size = new System.Drawing.Size(204, 24);
            this.tbSearch.TabIndex = 30;
            this.tbSearch.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.tbSearch.Texts = "";
            this.tbSearch.UnderlinedStyle = false;
            this.tbSearch._TextChanged += new System.EventHandler(this.tbSearch__TextChanged);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.cbSupp);
            this.groupBox2.Controls.Add(this.lbl_Replace);
            this.groupBox2.Dock = System.Windows.Forms.DockStyle.Left;
            this.groupBox2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Himalaya", 6F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(422, 3);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(0);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox2.Size = new System.Drawing.Size(250, 68);
            this.groupBox2.TabIndex = 25;
            this.groupBox2.TabStop = false;
            // 
            // cbSupp
            // 
            this.cbSupp.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.cbSupp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbSupp.Font = new System.Drawing.Font("Nirmala UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbSupp.FormattingEnabled = true;
            this.cbSupp.Location = new System.Drawing.Point(6, 32);
            this.cbSupp.Name = "cbSupp";
            this.cbSupp.Size = new System.Drawing.Size(238, 25);
            this.cbSupp.TabIndex = 63;
            this.cbSupp.SelectedIndexChanged += new System.EventHandler(this.cbSupp_SelectedIndexChanged);
            // 
            // lbl_Replace
            // 
            this.lbl_Replace.Dock = System.Windows.Forms.DockStyle.Top;
            this.lbl_Replace.Font = new System.Drawing.Font("Franklin Gothic Book", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Replace.Location = new System.Drawing.Point(2, 10);
            this.lbl_Replace.Name = "lbl_Replace";
            this.lbl_Replace.Size = new System.Drawing.Size(246, 16);
            this.lbl_Replace.TabIndex = 62;
            this.lbl_Replace.Text = "Filtrar por proveedor";
            this.lbl_Replace.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.cbFecha);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.dtpFin);
            this.groupBox1.Controls.Add(this.dtpIni);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Left;
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Himalaya", 6F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(147, 3);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox1.Size = new System.Drawing.Size(275, 68);
            this.groupBox1.TabIndex = 24;
            this.groupBox1.TabStop = false;
            // 
            // cbFecha
            // 
            this.cbFecha.AutoSize = true;
            this.cbFecha.Checked = true;
            this.cbFecha.CheckState = System.Windows.Forms.CheckState.Checked;
            this.cbFecha.Font = new System.Drawing.Font("Nirmala UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbFecha.Location = new System.Drawing.Point(11, 12);
            this.cbFecha.Name = "cbFecha";
            this.cbFecha.Size = new System.Drawing.Size(115, 19);
            this.cbFecha.TabIndex = 27;
            this.cbFecha.Text = "Filtrar por fecha";
            this.cbFecha.UseVisualStyleBackColor = true;
            this.cbFecha.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Myanmar Text", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(128, 33);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(16, 21);
            this.label4.TabIndex = 26;
            this.label4.Text = "a";
            this.label4.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            // 
            // dtpFin
            // 
            this.dtpFin.CustomFormat = "dd-MM-yyyy";
            this.dtpFin.Font = new System.Drawing.Font("Nirmala UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpFin.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFin.Location = new System.Drawing.Point(150, 33);
            this.dtpFin.Name = "dtpFin";
            this.dtpFin.Size = new System.Drawing.Size(109, 23);
            this.dtpFin.TabIndex = 25;
            this.dtpFin.CloseUp += new System.EventHandler(this.dtpFin_CloseUp);
            // 
            // dtpIni
            // 
            this.dtpIni.CustomFormat = "dd-MM-yyyy";
            this.dtpIni.Font = new System.Drawing.Font("Nirmala UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpIni.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpIni.Location = new System.Drawing.Point(11, 33);
            this.dtpIni.Name = "dtpIni";
            this.dtpIni.Size = new System.Drawing.Size(109, 23);
            this.dtpIni.TabIndex = 24;
            this.dtpIni.CloseUp += new System.EventHandler(this.dtpIni_CloseUp);
            // 
            // gb1
            // 
            this.gb1.Controls.Add(this.lblTotal);
            this.gb1.Controls.Add(this.label3);
            this.gb1.Dock = System.Windows.Forms.DockStyle.Left;
            this.gb1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.gb1.Font = new System.Drawing.Font("Microsoft Himalaya", 6F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gb1.Location = new System.Drawing.Point(10, 3);
            this.gb1.Margin = new System.Windows.Forms.Padding(0);
            this.gb1.Name = "gb1";
            this.gb1.Padding = new System.Windows.Forms.Padding(2);
            this.gb1.Size = new System.Drawing.Size(137, 68);
            this.gb1.TabIndex = 23;
            this.gb1.TabStop = false;
            // 
            // lblTotal
            // 
            this.lblTotal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTotal.Font = new System.Drawing.Font("Myanmar Text", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotal.Location = new System.Drawing.Point(2, 33);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(133, 33);
            this.lblTotal.TabIndex = 2;
            this.lblTotal.Text = "999";
            this.lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            this.label3.Dock = System.Windows.Forms.DockStyle.Top;
            this.label3.Font = new System.Drawing.Font("Myanmar Text", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(2, 10);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(133, 23);
            this.label3.TabIndex = 1;
            this.label3.Text = "Total registros:";
            this.label3.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            // 
            // pnlOptions
            // 
            this.pnlOptions.Controls.Add(this.btnRemove);
            this.pnlOptions.Controls.Add(this.btnAdd);
            this.pnlOptions.Controls.Add(this.cb1);
            this.pnlOptions.Controls.Add(this.label2);
            this.pnlOptions.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlOptions.Font = new System.Drawing.Font("Myanmar Text", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlOptions.Location = new System.Drawing.Point(0, 0);
            this.pnlOptions.Name = "pnlOptions";
            this.pnlOptions.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.pnlOptions.Size = new System.Drawing.Size(1000, 40);
            this.pnlOptions.TabIndex = 0;
            // 
            // btnRemove
            // 
            this.btnRemove.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRemove.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.btnRemove.Image = global::OrdenServicio.Properties.Resources.rubbish_bin24;
            this.btnRemove.Location = new System.Drawing.Point(891, 6);
            this.btnRemove.Name = "btnRemove";
            this.btnRemove.Size = new System.Drawing.Size(97, 30);
            this.btnRemove.TabIndex = 35;
            this.btnRemove.Text = "Eliminar";
            this.btnRemove.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnRemove.UseVisualStyleBackColor = true;
            this.btnRemove.Click += new System.EventHandler(this.btnRemove_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAdd.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.btnAdd.Image = global::OrdenServicio.Properties.Resources.add24;
            this.btnAdd.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnAdd.Location = new System.Drawing.Point(788, 6);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(97, 30);
            this.btnAdd.TabIndex = 34;
            this.btnAdd.Text = "Nuevo";
            this.btnAdd.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // cb1
            // 
            this.cb1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.cb1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cb1.Font = new System.Drawing.Font("Nirmala UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cb1.FormattingEnabled = true;
            this.cb1.Location = new System.Drawing.Point(98, 6);
            this.cb1.Name = "cb1";
            this.cb1.Size = new System.Drawing.Size(322, 25);
            this.cb1.TabIndex = 1;
            this.cb1.SelectedIndexChanged += new System.EventHandler(this.cb1_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.Dock = System.Windows.Forms.DockStyle.Left;
            this.label2.Font = new System.Drawing.Font("Myanmar Text", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(10, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(82, 40);
            this.label2.TabIndex = 0;
            this.label2.Text = "Vista:";
            this.label2.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // pnlTop
            // 
            this.pnlTop.Controls.Add(this.label1);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(1000, 35);
            this.pnlTop.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(49)))), ((int)(((byte)(67)))));
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Font = new System.Drawing.Font("Bahnschrift", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Name = "label1";
            this.label1.Padding = new System.Windows.Forms.Padding(15, 0, 15, 0);
            this.label1.Size = new System.Drawing.Size(1000, 35);
            this.label1.TabIndex = 0;
            this.label1.Text = "Orden de Servicio - Todas las ordenes registradas";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // OrderId
            // 
            this.OrderId.DataPropertyName = "OrderId";
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Myanmar Text", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.OrderId.DefaultCellStyle = dataGridViewCellStyle2;
            this.OrderId.HeaderText = "OrderId";
            this.OrderId.Name = "OrderId";
            this.OrderId.ReadOnly = true;
            this.OrderId.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.OrderId.Visible = false;
            this.OrderId.Width = 75;
            // 
            // FolioOS
            // 
            this.FolioOS.DataPropertyName = "FolioOS";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Myanmar Text", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
            this.FolioOS.DefaultCellStyle = dataGridViewCellStyle3;
            this.FolioOS.HeaderText = "#Folio";
            this.FolioOS.Name = "FolioOS";
            this.FolioOS.ReadOnly = true;
            this.FolioOS.Width = 70;
            // 
            // DateOS
            // 
            this.DateOS.DataPropertyName = "DateOS";
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.Format = "dd-MM-yyyy";
            dataGridViewCellStyle4.NullValue = null;
            this.DateOS.DefaultCellStyle = dataGridViewCellStyle4;
            this.DateOS.HeaderText = "Fecha";
            this.DateOS.Name = "DateOS";
            this.DateOS.ReadOnly = true;
            // 
            // NameSupp
            // 
            this.NameSupp.DataPropertyName = "NameSupp";
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.NameSupp.DefaultCellStyle = dataGridViewCellStyle5;
            this.NameSupp.HeaderText = "Proveedor";
            this.NameSupp.Name = "NameSupp";
            this.NameSupp.ReadOnly = true;
            this.NameSupp.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.NameSupp.Width = 150;
            // 
            // NameComp
            // 
            this.NameComp.DataPropertyName = "NameComp";
            this.NameComp.HeaderText = "Receptor";
            this.NameComp.Name = "NameComp";
            this.NameComp.ReadOnly = true;
            this.NameComp.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.NameComp.Width = 150;
            // 
            // Amount
            // 
            this.Amount.DataPropertyName = "Amount";
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle6.Format = "C2";
            this.Amount.DefaultCellStyle = dataGridViewCellStyle6;
            this.Amount.HeaderText = "Costo Total";
            this.Amount.Name = "Amount";
            this.Amount.ReadOnly = true;
            // 
            // PayTerm
            // 
            this.PayTerm.DataPropertyName = "PayTerm";
            this.PayTerm.HeaderText = "Terminos de pago";
            this.PayTerm.Name = "PayTerm";
            this.PayTerm.ReadOnly = true;
            this.PayTerm.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.PayTerm.Width = 260;
            // 
            // Remarks
            // 
            this.Remarks.DataPropertyName = "Remarks";
            this.Remarks.HeaderText = "Comentarios de servicio";
            this.Remarks.Name = "Remarks";
            this.Remarks.ReadOnly = true;
            this.Remarks.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Remarks.Width = 260;
            // 
            // RequestBy
            // 
            this.RequestBy.DataPropertyName = "RequestBy";
            this.RequestBy.HeaderText = "Solicitado por";
            this.RequestBy.Name = "RequestBy";
            this.RequestBy.ReadOnly = true;
            this.RequestBy.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.RequestBy.Width = 160;
            // 
            // AuthorizedBy
            // 
            this.AuthorizedBy.DataPropertyName = "AuthorizedBy";
            this.AuthorizedBy.HeaderText = "Autorizado por";
            this.AuthorizedBy.Name = "AuthorizedBy";
            this.AuthorizedBy.ReadOnly = true;
            this.AuthorizedBy.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.AuthorizedBy.Width = 160;
            // 
            // MenuOrderService
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.ClientSize = new System.Drawing.Size(1000, 594);
            this.Controls.Add(this.pnlMain);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "MenuOrderService";
            this.Text = "MenuOrderService";
            this.Load += new System.EventHandler(this.MenuOrderService_Load);
            this.Shown += new System.EventHandler(this.MenuOrderService_Shown);
            this.pnlMain.ResumeLayout(false);
            this.pnlData.ResumeLayout(false);
            this.pnldgv.ResumeLayout(false);
            this.cpdgv.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv1)).EndInit();
            this.panel1.ResumeLayout(false);
            this.pnlFiltro.ResumeLayout(false);
            this.cp1.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.gb1.ResumeLayout(false);
            this.pnlOptions.ResumeLayout(false);
            this.pnlTop.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel pnlData;
        private System.Windows.Forms.Panel pnlOptions;
        private System.Windows.Forms.Panel pnlFiltro;
        private System.Windows.Forms.Panel pnldgv;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cb1;
        internal System.Windows.Forms.Button btnRemove;
        internal System.Windows.Forms.Button btnAdd;
        private CustomControl.CustomPanel cp1;
        private CustomControl.CustomPanel cpdgv;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox gb1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker dtpIni;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DateTimePicker dtpFin;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label lblTotal;
        internal System.Windows.Forms.Label lbl_Replace;
        private System.Windows.Forms.ComboBox cbSupp;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Label lblBusqueda;
        private CustomControl.ColorTextBox tbSearch;
        private System.Windows.Forms.CheckBox cbFecha;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DataGridView dgv1;
        private System.Windows.Forms.DataGridViewTextBoxColumn OrderId;
        private System.Windows.Forms.DataGridViewTextBoxColumn FolioOS;
        private System.Windows.Forms.DataGridViewTextBoxColumn DateOS;
        private System.Windows.Forms.DataGridViewTextBoxColumn NameSupp;
        private System.Windows.Forms.DataGridViewTextBoxColumn NameComp;
        private System.Windows.Forms.DataGridViewTextBoxColumn Amount;
        private System.Windows.Forms.DataGridViewTextBoxColumn PayTerm;
        private System.Windows.Forms.DataGridViewTextBoxColumn Remarks;
        private System.Windows.Forms.DataGridViewTextBoxColumn RequestBy;
        private System.Windows.Forms.DataGridViewTextBoxColumn AuthorizedBy;
    }
}