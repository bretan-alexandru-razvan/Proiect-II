namespace RailwayConformityApp
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            dgvElements = new DataGridView();
            button1 = new Button();
            label1 = new Label();
            txtName = new TextBox();
            label2 = new Label();
            label3 = new Label();
            txtPosition = new TextBox();
            btnAddElement = new Button();
            btnDelete = new Button();
            button2 = new Button();
            txtGauge = new TextBox();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            btnAddMeasurement = new Button();
            panel1 = new Panel();
            btnLogout = new Button();
            label8 = new Label();
            cmbType = new ComboBox();
            txtLevel = new TextBox();
            txtArrow = new TextBox();
            flowLayoutPanel1 = new FlowLayoutPanel();
            pnlElementInfo = new Panel();
            pnlMeasurementInfo = new Panel();
            lblHelp = new Label();
            toolTip1 = new ToolTip(components);
            ((System.ComponentModel.ISupportInitialize)dgvElements).BeginInit();
            panel1.SuspendLayout();
            flowLayoutPanel1.SuspendLayout();
            pnlElementInfo.SuspendLayout();
            pnlMeasurementInfo.SuspendLayout();
            SuspendLayout();
            // 
            // dgvElements
            // 
            dgvElements.BackgroundColor = Color.Gainsboro;
            dgvElements.BorderStyle = BorderStyle.Fixed3D;
            dgvElements.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvElements.GridColor = Color.Gray;
            dgvElements.Location = new Point(87, 285);
            dgvElements.Name = "dgvElements";
            dgvElements.RowHeadersWidth = 51;
            dgvElements.Size = new Size(600, 97);
            dgvElements.TabIndex = 0;
            // 
            // button1
            // 
            button1.BackColor = Color.SteelBlue;
            button1.Font = new Font("Segoe UI Semibold", 9.75F);
            button1.ForeColor = Color.White;
            button1.Location = new Point(304, 388);
            button1.Name = "button1";
            button1.Size = new Size(176, 36);
            button1.TabIndex = 1;
            button1.Text = "🔄 Actualizează lista";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 238);
            label1.ForeColor = Color.FromArgb(44, 62, 80);
            label1.Location = new Point(30, 13);
            label1.Name = "label1";
            label1.Size = new Size(99, 17);
            label1.TabIndex = 2;
            label1.Text = "Nume Element";
            // 
            // txtName
            // 
            txtName.Location = new Point(30, 30);
            txtName.Name = "txtName";
            txtName.Size = new Size(108, 23);
            txtName.TabIndex = 3;
            txtName.TextChanged += txtName_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(44, 62, 80);
            label2.Location = new Point(39, 78);
            label2.Name = "label2";
            label2.Size = new Size(82, 17);
            label2.TabIndex = 5;
            label2.Text = "Tip Element";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(44, 62, 80);
            label3.Location = new Point(49, 151);
            label3.Name = "label3";
            label3.Size = new Size(72, 17);
            label3.TabIndex = 6;
            label3.Text = "Kilometraj";
            label3.Click += label3_Click;
            // 
            // txtPosition
            // 
            txtPosition.Location = new Point(30, 171);
            txtPosition.Name = "txtPosition";
            txtPosition.Size = new Size(108, 23);
            txtPosition.TabIndex = 7;
            // 
            // btnAddElement
            // 
            btnAddElement.BackColor = Color.SteelBlue;
            btnAddElement.Cursor = Cursors.Hand;
            btnAddElement.FlatStyle = FlatStyle.Flat;
            btnAddElement.Font = new Font("Segoe UI Semibold", 9F);
            btnAddElement.ForeColor = Color.White;
            btnAddElement.Location = new Point(119, 30);
            btnAddElement.Name = "btnAddElement";
            btnAddElement.Size = new Size(110, 23);
            btnAddElement.TabIndex = 8;
            btnAddElement.Text = "➕ Adaugă";
            btnAddElement.UseVisualStyleBackColor = false;
            btnAddElement.Click += btnAddElement_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.SteelBlue;
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI Semibold", 9F);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(3, 30);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(110, 23);
            btnDelete.TabIndex = 9;
            btnDelete.Text = "🗑️ Șterge";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.SteelBlue;
            button2.Cursor = Cursors.Hand;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI Semibold", 9F);
            button2.ForeColor = Color.White;
            button2.Location = new Point(119, 2);
            button2.Margin = new Padding(3, 2, 3, 2);
            button2.Name = "button2";
            button2.Size = new Size(110, 23);
            button2.TabIndex = 10;
            button2.Text = "📋 Raport";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click_1;
            // 
            // txtGauge
            // 
            txtGauge.Location = new Point(24, 31);
            txtGauge.Margin = new Padding(3, 2, 3, 2);
            txtGauge.Name = "txtGauge";
            txtGauge.Size = new Size(108, 23);
            txtGauge.TabIndex = 11;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(44, 62, 80);
            label4.Location = new Point(34, 14);
            label4.Name = "label4";
            label4.Size = new Size(77, 17);
            label4.TabIndex = 12;
            label4.Text = "Ecartament";
            label4.Click += label4_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label5.ForeColor = Color.FromArgb(44, 62, 80);
            label5.Location = new Point(37, 145);
            label5.Name = "label5";
            label5.Size = new Size(74, 17);
            label5.TabIndex = 15;
            label5.Text = "Nivel(mm)";
            label5.Click += label5_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label6.ForeColor = Color.FromArgb(44, 62, 80);
            label6.Location = new Point(34, 79);
            label6.Name = "label6";
            label6.Size = new Size(90, 17);
            label6.TabIndex = 16;
            label6.Text = "Sageata(mm)";
            // 
            // btnAddMeasurement
            // 
            btnAddMeasurement.BackColor = Color.SteelBlue;
            btnAddMeasurement.Cursor = Cursors.Hand;
            btnAddMeasurement.FlatStyle = FlatStyle.Flat;
            btnAddMeasurement.Font = new Font("Segoe UI Semibold", 9F);
            btnAddMeasurement.ForeColor = Color.White;
            btnAddMeasurement.Location = new Point(3, 2);
            btnAddMeasurement.Margin = new Padding(3, 2, 3, 2);
            btnAddMeasurement.Name = "btnAddMeasurement";
            btnAddMeasurement.Size = new Size(110, 23);
            btnAddMeasurement.TabIndex = 17;
            btnAddMeasurement.Text = "📏 Măsurătoare";
            btnAddMeasurement.UseVisualStyleBackColor = false;
            btnAddMeasurement.Click += btnAddMeasurement_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(44, 62, 80);
            panel1.Controls.Add(btnLogout);
            panel1.Controls.Add(label8);
            panel1.Location = new Point(12, 18);
            panel1.Name = "panel1";
            panel1.Size = new Size(286, 108);
            panel1.TabIndex = 18;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.Transparent;
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(4, 61);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(150, 29);
            btnLogout.TabIndex = 22;
            btnLogout.Text = "🔙 Schimbă Utilizator";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BorderStyle = BorderStyle.FixedSingle;
            label8.Font = new Font("Goudy Old Style", 15.75F);
            label8.ForeColor = Color.White;
            label8.Location = new Point(4, 17);
            label8.Margin = new Padding(4, 0, 4, 0);
            label8.Name = "label8";
            label8.Size = new Size(245, 27);
            label8.TabIndex = 19;
            label8.Text = "Railway Conformity System";
            // 
            // cmbType
            // 
            cmbType.FormattingEnabled = true;
            cmbType.Location = new Point(30, 98);
            cmbType.Name = "cmbType";
            cmbType.Size = new Size(108, 23);
            cmbType.TabIndex = 4;
            // 
            // txtLevel
            // 
            txtLevel.Location = new Point(24, 171);
            txtLevel.Margin = new Padding(3, 2, 3, 2);
            txtLevel.Name = "txtLevel";
            txtLevel.Size = new Size(108, 23);
            txtLevel.TabIndex = 13;
            // 
            // txtArrow
            // 
            txtArrow.Location = new Point(24, 97);
            txtArrow.Margin = new Padding(3, 2, 3, 2);
            txtArrow.Name = "txtArrow";
            txtArrow.Size = new Size(108, 23);
            txtArrow.TabIndex = 14;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Controls.Add(btnAddMeasurement);
            flowLayoutPanel1.Controls.Add(button2);
            flowLayoutPanel1.Controls.Add(btnDelete);
            flowLayoutPanel1.Controls.Add(btnAddElement);
            flowLayoutPanel1.Location = new Point(11, 145);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(287, 90);
            flowLayoutPanel1.TabIndex = 19;
            // 
            // pnlElementInfo
            // 
            pnlElementInfo.Controls.Add(txtPosition);
            pnlElementInfo.Controls.Add(label3);
            pnlElementInfo.Controls.Add(label2);
            pnlElementInfo.Controls.Add(cmbType);
            pnlElementInfo.Controls.Add(txtName);
            pnlElementInfo.Controls.Add(label1);
            pnlElementInfo.Location = new Point(351, 5);
            pnlElementInfo.Name = "pnlElementInfo";
            pnlElementInfo.Size = new Size(173, 219);
            pnlElementInfo.TabIndex = 20;
            // 
            // pnlMeasurementInfo
            // 
            pnlMeasurementInfo.Controls.Add(label6);
            pnlMeasurementInfo.Controls.Add(label5);
            pnlMeasurementInfo.Controls.Add(txtArrow);
            pnlMeasurementInfo.Controls.Add(txtLevel);
            pnlMeasurementInfo.Controls.Add(label4);
            pnlMeasurementInfo.Controls.Add(txtGauge);
            pnlMeasurementInfo.Location = new Point(588, 5);
            pnlMeasurementInfo.Name = "pnlMeasurementInfo";
            pnlMeasurementInfo.Size = new Size(153, 219);
            pnlMeasurementInfo.TabIndex = 21;
            // 
            // lblHelp
            // 
            lblHelp.AutoSize = true;
            lblHelp.Cursor = Cursors.Help;
            lblHelp.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 238);
            lblHelp.ForeColor = Color.FromArgb(44, 62, 80);
            lblHelp.Location = new Point(761, 9);
            lblHelp.Name = "lblHelp";
            lblHelp.Size = new Size(17, 21);
            lblHelp.TabIndex = 22;
            lblHelp.Text = "?";
            lblHelp.Click += lblHelp_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.AliceBlue;
            ClientSize = new Size(800, 450);
            Controls.Add(lblHelp);
            Controls.Add(pnlMeasurementInfo);
            Controls.Add(pnlElementInfo);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(panel1);
            Controls.Add(button1);
            Controls.Add(dgvElements);
            Name = "Form1";
            Text = "Railway Conformity System - 2026";
            ((System.ComponentModel.ISupportInitialize)dgvElements).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            flowLayoutPanel1.ResumeLayout(false);
            pnlElementInfo.ResumeLayout(false);
            pnlElementInfo.PerformLayout();
            pnlMeasurementInfo.ResumeLayout(false);
            pnlMeasurementInfo.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvElements;
        private Button button1;
        private Label label1;
        private TextBox txtName;
        private Label label2;
        private Label label3;
        private TextBox txtPosition;
        private Button btnAddElement;
        private Button btnDelete;
        private Button button2;
        private TextBox txtGauge;
        private Label label4;
        private Label label5;
        private Label label6;
        private Button btnAddMeasurement;
        private Panel panel1;
        private Label label8;
        private ComboBox cmbType;
        private TextBox txtLevel;
        private TextBox txtArrow;
        private FlowLayoutPanel flowLayoutPanel1;
        private Panel pnlElementInfo;
        private Panel pnlMeasurementInfo;
        private Button btnLogout;
        private Label lblHelp;
        private ToolTip toolTip1;
    }
}
