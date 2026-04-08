namespace OrdenServicio
{
    partial class MenuInicio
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.pnlData = new System.Windows.Forms.Panel();
            this.tlp1 = new System.Windows.Forms.TableLayoutPanel();
            this.pnl3 = new CustomControl.CustomPanel();
            this.lblTotal3 = new System.Windows.Forms.Label();
            this.lblTitle3 = new System.Windows.Forms.Label();
            this.btnComp = new CustomControl.RoundedButton();
            this.pnl2 = new CustomControl.CustomPanel();
            this.lblTotal2 = new System.Windows.Forms.Label();
            this.lblTitle2 = new System.Windows.Forms.Label();
            this.btnSupp = new CustomControl.RoundedButton();
            this.pnl1 = new CustomControl.CustomPanel();
            this.lblTotal1 = new System.Windows.Forms.Label();
            this.lblTitle1 = new System.Windows.Forms.Label();
            this.btnOS = new CustomControl.RoundedButton();
            this.cpnldgv = new CustomControl.CustomPanel();
            this.dgv1 = new System.Windows.Forms.DataGridView();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pb1 = new System.Windows.Forms.PictureBox();
            this.bs1 = new System.Windows.Forms.BindingSource(this.components);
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
            this.tlp1.SuspendLayout();
            this.pnl3.SuspendLayout();
            this.pnl2.SuspendLayout();
            this.pnl1.SuspendLayout();
            this.cpnldgv.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv1)).BeginInit();
            this.panel1.SuspendLayout();
            this.pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bs1)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlMain
            // 
            this.pnlMain.Controls.Add(this.pnlData);
            this.pnlMain.Controls.Add(this.pnlTop);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(0, 0);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(1000, 610);
            this.pnlMain.TabIndex = 0;
            // 
            // pnlData
            // 
            this.pnlData.AutoScroll = true;
            this.pnlData.AutoScrollMargin = new System.Drawing.Size(0, 15);
            this.pnlData.Controls.Add(this.tlp1);
            this.pnlData.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlData.Location = new System.Drawing.Point(0, 35);
            this.pnlData.Name = "pnlData";
            this.pnlData.Size = new System.Drawing.Size(1000, 575);
            this.pnlData.TabIndex = 1;
            // 
            // tlp1
            // 
            this.tlp1.ColumnCount = 6;
            this.tlp1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tlp1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tlp1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tlp1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tlp1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tlp1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tlp1.Controls.Add(this.pnl3, 2, 0);
            this.tlp1.Controls.Add(this.pnl2, 1, 0);
            this.tlp1.Controls.Add(this.pnl1, 0, 0);
            this.tlp1.Controls.Add(this.cpnldgv, 0, 1);
            this.tlp1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp1.Location = new System.Drawing.Point(0, 0);
            this.tlp1.Name = "tlp1";
            this.tlp1.Padding = new System.Windows.Forms.Padding(3, 3, 3, 0);
            this.tlp1.RowCount = 3;
            this.tlp1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 26F));
            this.tlp1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 37F));
            this.tlp1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 37F));
            this.tlp1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tlp1.Size = new System.Drawing.Size(1000, 575);
            this.tlp1.TabIndex = 0;
            // 
            // pnl3
            // 
            this.pnl3.BackColor = System.Drawing.Color.White;
            this.pnl3.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.pnl3.BorderFocusColor = System.Drawing.SystemColors.MenuHighlight;
            this.pnl3.BorderRadius = 5;
            this.pnl3.BorderSize = 1;
            this.pnl3.Controls.Add(this.pictureBox2);
            this.pnl3.Controls.Add(this.lblTotal3);
            this.pnl3.Controls.Add(this.lblTitle3);
            this.pnl3.Controls.Add(this.btnComp);
            this.pnl3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl3.Location = new System.Drawing.Point(336, 6);
            this.pnl3.Name = "pnl3";
            this.pnl3.Padding = new System.Windows.Forms.Padding(2, 3, 2, 1);
            this.pnl3.Size = new System.Drawing.Size(159, 142);
            this.pnl3.TabIndex = 33;
            this.pnl3.UnderlinedStyle = false;
            // 
            // lblTotal3
            // 
            this.lblTotal3.Dock = System.Windows.Forms.DockStyle.Left;
            this.lblTotal3.Font = new System.Drawing.Font("Myanmar Text", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotal3.Location = new System.Drawing.Point(2, 26);
            this.lblTotal3.Name = "lblTotal3";
            this.lblTotal3.Size = new System.Drawing.Size(90, 92);
            this.lblTotal3.TabIndex = 28;
            this.lblTotal3.Text = "999";
            this.lblTotal3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTitle3
            // 
            this.lblTitle3.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitle3.Font = new System.Drawing.Font("Myanmar Text", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle3.Location = new System.Drawing.Point(2, 3);
            this.lblTitle3.Name = "lblTitle3";
            this.lblTitle3.Size = new System.Drawing.Size(155, 23);
            this.lblTitle3.TabIndex = 27;
            this.lblTitle3.Text = "Total receptores";
            this.lblTitle3.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // btnComp
            // 
            this.btnComp.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btnComp.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btnComp.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.btnComp.BorderRadius = 5;
            this.btnComp.BorderSize = 0;
            this.btnComp.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnComp.FlatAppearance.BorderSize = 0;
            this.btnComp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnComp.Font = new System.Drawing.Font("Myanmar Text", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnComp.ForeColor = System.Drawing.Color.Black;
            this.btnComp.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnComp.Location = new System.Drawing.Point(2, 118);
            this.btnComp.Name = "btnComp";
            this.btnComp.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.btnComp.Size = new System.Drawing.Size(155, 23);
            this.btnComp.TabIndex = 25;
            this.btnComp.Text = "Receptores";
            this.btnComp.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnComp.TextColor = System.Drawing.Color.Black;
            this.btnComp.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnComp.UseVisualStyleBackColor = false;
            this.btnComp.Click += new System.EventHandler(this.btnComp_Click);
            // 
            // pnl2
            // 
            this.pnl2.BackColor = System.Drawing.Color.White;
            this.pnl2.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.pnl2.BorderFocusColor = System.Drawing.SystemColors.MenuHighlight;
            this.pnl2.BorderRadius = 5;
            this.pnl2.BorderSize = 1;
            this.pnl2.Controls.Add(this.pictureBox1);
            this.pnl2.Controls.Add(this.lblTotal2);
            this.pnl2.Controls.Add(this.lblTitle2);
            this.pnl2.Controls.Add(this.btnSupp);
            this.pnl2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl2.Location = new System.Drawing.Point(171, 6);
            this.pnl2.Name = "pnl2";
            this.pnl2.Padding = new System.Windows.Forms.Padding(2, 3, 2, 1);
            this.pnl2.Size = new System.Drawing.Size(159, 142);
            this.pnl2.TabIndex = 32;
            this.pnl2.UnderlinedStyle = false;
            // 
            // lblTotal2
            // 
            this.lblTotal2.Dock = System.Windows.Forms.DockStyle.Left;
            this.lblTotal2.Font = new System.Drawing.Font("Myanmar Text", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotal2.Location = new System.Drawing.Point(2, 26);
            this.lblTotal2.Name = "lblTotal2";
            this.lblTotal2.Size = new System.Drawing.Size(90, 92);
            this.lblTotal2.TabIndex = 28;
            this.lblTotal2.Text = "999";
            this.lblTotal2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTitle2
            // 
            this.lblTitle2.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitle2.Font = new System.Drawing.Font("Myanmar Text", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle2.Location = new System.Drawing.Point(2, 3);
            this.lblTitle2.Name = "lblTitle2";
            this.lblTitle2.Size = new System.Drawing.Size(155, 23);
            this.lblTitle2.TabIndex = 27;
            this.lblTitle2.Text = "Total proveedores";
            this.lblTitle2.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // btnSupp
            // 
            this.btnSupp.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.btnSupp.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.btnSupp.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.btnSupp.BorderRadius = 5;
            this.btnSupp.BorderSize = 0;
            this.btnSupp.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnSupp.FlatAppearance.BorderSize = 0;
            this.btnSupp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSupp.Font = new System.Drawing.Font("Myanmar Text", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSupp.ForeColor = System.Drawing.Color.Black;
            this.btnSupp.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSupp.Location = new System.Drawing.Point(2, 118);
            this.btnSupp.Name = "btnSupp";
            this.btnSupp.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.btnSupp.Size = new System.Drawing.Size(155, 23);
            this.btnSupp.TabIndex = 25;
            this.btnSupp.Text = "Proveedores";
            this.btnSupp.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSupp.TextColor = System.Drawing.Color.Black;
            this.btnSupp.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnSupp.UseVisualStyleBackColor = false;
            this.btnSupp.Click += new System.EventHandler(this.btnSupp_Click);
            // 
            // pnl1
            // 
            this.pnl1.BackColor = System.Drawing.Color.White;
            this.pnl1.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.pnl1.BorderFocusColor = System.Drawing.SystemColors.MenuHighlight;
            this.pnl1.BorderRadius = 5;
            this.pnl1.BorderSize = 1;
            this.pnl1.Controls.Add(this.pb1);
            this.pnl1.Controls.Add(this.lblTotal1);
            this.pnl1.Controls.Add(this.lblTitle1);
            this.pnl1.Controls.Add(this.btnOS);
            this.pnl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl1.Location = new System.Drawing.Point(6, 6);
            this.pnl1.Name = "pnl1";
            this.pnl1.Padding = new System.Windows.Forms.Padding(2, 3, 2, 1);
            this.pnl1.Size = new System.Drawing.Size(159, 142);
            this.pnl1.TabIndex = 31;
            this.pnl1.UnderlinedStyle = false;
            // 
            // lblTotal1
            // 
            this.lblTotal1.Dock = System.Windows.Forms.DockStyle.Left;
            this.lblTotal1.Font = new System.Drawing.Font("Myanmar Text", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotal1.Location = new System.Drawing.Point(2, 26);
            this.lblTotal1.Name = "lblTotal1";
            this.lblTotal1.Size = new System.Drawing.Size(90, 92);
            this.lblTotal1.TabIndex = 27;
            this.lblTotal1.Text = "999";
            this.lblTotal1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTitle1
            // 
            this.lblTitle1.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitle1.Font = new System.Drawing.Font("Myanmar Text", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle1.Location = new System.Drawing.Point(2, 3);
            this.lblTitle1.Name = "lblTitle1";
            this.lblTitle1.Size = new System.Drawing.Size(155, 23);
            this.lblTitle1.TabIndex = 26;
            this.lblTitle1.Text = "Creados hoy";
            this.lblTitle1.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // btnOS
            // 
            this.btnOS.BackColor = System.Drawing.Color.Cyan;
            this.btnOS.BackgroundColor = System.Drawing.Color.Cyan;
            this.btnOS.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.btnOS.BorderRadius = 5;
            this.btnOS.BorderSize = 0;
            this.btnOS.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnOS.FlatAppearance.BorderSize = 0;
            this.btnOS.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOS.Font = new System.Drawing.Font("Myanmar Text", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOS.ForeColor = System.Drawing.Color.Black;
            this.btnOS.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnOS.Location = new System.Drawing.Point(2, 118);
            this.btnOS.Name = "btnOS";
            this.btnOS.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.btnOS.Size = new System.Drawing.Size(155, 23);
            this.btnOS.TabIndex = 25;
            this.btnOS.Text = "Ordenes de Servicio";
            this.btnOS.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnOS.TextColor = System.Drawing.Color.Black;
            this.btnOS.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnOS.UseVisualStyleBackColor = false;
            this.btnOS.Click += new System.EventHandler(this.btnOS_Click);
            // 
            // cpnldgv
            // 
            this.cpnldgv.BackColor = System.Drawing.Color.White;
            this.cpnldgv.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.cpnldgv.BorderFocusColor = System.Drawing.SystemColors.MenuHighlight;
            this.cpnldgv.BorderRadius = 5;
            this.cpnldgv.BorderSize = 1;
            this.tlp1.SetColumnSpan(this.cpnldgv, 6);
            this.cpnldgv.Controls.Add(this.dgv1);
            this.cpnldgv.Controls.Add(this.panel1);
            this.cpnldgv.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cpnldgv.Location = new System.Drawing.Point(6, 154);
            this.cpnldgv.Name = "cpnldgv";
            this.cpnldgv.Padding = new System.Windows.Forms.Padding(4, 3, 3, 3);
            this.tlp1.SetRowSpan(this.cpnldgv, 2);
            this.cpnldgv.Size = new System.Drawing.Size(988, 418);
            this.cpnldgv.TabIndex = 34;
            this.cpnldgv.UnderlinedStyle = false;
            // 
            // dgv1
            // 
            this.dgv1.AllowUserToAddRows = false;
            this.dgv1.AllowUserToDeleteRows = false;
            this.dgv1.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgv1.BackgroundColor = System.Drawing.Color.White;
            this.dgv1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Myanmar Text", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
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
            this.dgv1.Location = new System.Drawing.Point(4, 33);
            this.dgv1.Name = "dgv1";
            this.dgv1.ReadOnly = true;
            this.dgv1.RowHeadersVisible = false;
            this.dgv1.RowTemplate.DefaultCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv1.RowTemplate.Height = 30;
            this.dgv1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv1.Size = new System.Drawing.Size(981, 382);
            this.dgv1.TabIndex = 1;
            this.dgv1.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv1_CellDoubleClick);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.label2);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(4, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(981, 30);
            this.panel1.TabIndex = 0;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(49)))), ((int)(((byte)(67)))));
            this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label2.Font = new System.Drawing.Font("Bahnschrift", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(0, 0);
            this.label2.Name = "label2";
            this.label2.Padding = new System.Windows.Forms.Padding(15, 0, 15, 0);
            this.label2.Size = new System.Drawing.Size(981, 30);
            this.label2.TabIndex = 1;
            this.label2.Text = "Ultimos registros:";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlTop
            // 
            this.pnlTop.Controls.Add(this.label1);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(1000, 35);
            this.pnlTop.TabIndex = 0;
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
            this.label1.Text = "Orden de Servicio - Inicio";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox2.Image = global::OrdenServicio.Properties.Resources.man64;
            this.pictureBox2.Location = new System.Drawing.Point(92, 26);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(65, 92);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.pictureBox2.TabIndex = 29;
            this.pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox1.Image = global::OrdenServicio.Properties.Resources.supplier64;
            this.pictureBox1.Location = new System.Drawing.Point(92, 26);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(65, 92);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.pictureBox1.TabIndex = 29;
            this.pictureBox1.TabStop = false;
            // 
            // pb1
            // 
            this.pb1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pb1.Image = global::OrdenServicio.Properties.Resources.order64;
            this.pb1.Location = new System.Drawing.Point(92, 26);
            this.pb1.Name = "pb1";
            this.pb1.Size = new System.Drawing.Size(65, 92);
            this.pb1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.pb1.TabIndex = 28;
            this.pb1.TabStop = false;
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
            // MenuInicio
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.ClientSize = new System.Drawing.Size(1000, 610);
            this.Controls.Add(this.pnlMain);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "MenuInicio";
            this.Text = "MenuInicio";
            this.Load += new System.EventHandler(this.MenuInicio_Load);
            this.Shown += new System.EventHandler(this.MenuInicio_Shown);
            this.pnlMain.ResumeLayout(false);
            this.pnlData.ResumeLayout(false);
            this.tlp1.ResumeLayout(false);
            this.pnl3.ResumeLayout(false);
            this.pnl2.ResumeLayout(false);
            this.pnl1.ResumeLayout(false);
            this.cpnldgv.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv1)).EndInit();
            this.panel1.ResumeLayout(false);
            this.pnlTop.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bs1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Panel pnlData;
        private System.Windows.Forms.TableLayoutPanel tlp1;
        private System.Windows.Forms.Label label1;
        private CustomControl.CustomPanel pnl3;
        private CustomControl.CustomPanel pnl2;
        private CustomControl.CustomPanel pnl1;
        private CustomControl.RoundedButton btnComp;
        private CustomControl.RoundedButton btnSupp;
        private CustomControl.RoundedButton btnOS;
        private System.Windows.Forms.Label lblTitle1;
        private System.Windows.Forms.Label lblTitle3;
        private System.Windows.Forms.Label lblTitle2;
        private System.Windows.Forms.Label lblTotal3;
        private System.Windows.Forms.Label lblTotal2;
        private System.Windows.Forms.Label lblTotal1;
        private System.Windows.Forms.PictureBox pb1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.BindingSource bs1;
        private CustomControl.CustomPanel cpnldgv;
        private System.Windows.Forms.DataGridView dgv1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label2;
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