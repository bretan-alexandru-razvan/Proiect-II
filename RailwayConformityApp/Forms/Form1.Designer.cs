namespace RailwayConformityApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();

            dgvElements = new DataGridView();
            button1 = new Button();
            button2 = new Button();
            btnAddElement = new Button();
            btnDelete = new Button();
            btnAddMeasurement = new Button();
            btnLogout = new Button();

            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label8 = new Label();
            lblHelp = new Label();
            lblGridTitle = new Label();

            txtName = new TextBox();
            txtPosition = new TextBox();
            txtGauge = new TextBox();
            txtLevel = new TextBox();
            txtArrow = new TextBox();
            cmbType = new ComboBox();

            pnlSidebar = new Panel();
            pnlTopBar = new Panel();
            pnlInputArea = new Panel();
            pnlElementInfo = new Panel();
            pnlMeasurementInfo = new Panel();
            pnlActions = new Panel();
            pnlGrid = new Panel();
            pnlGridHeader = new Panel();

            toolTip1 = new ToolTip(components);

            ((System.ComponentModel.ISupportInitialize)dgvElements).BeginInit();
            pnlSidebar.SuspendLayout();
            pnlTopBar.SuspendLayout();
            pnlInputArea.SuspendLayout();
            pnlElementInfo.SuspendLayout();
            pnlMeasurementInfo.SuspendLayout();
            pnlActions.SuspendLayout();
            pnlGrid.SuspendLayout();
            pnlGridHeader.SuspendLayout();
            SuspendLayout();

            var colNavy = Color.FromArgb(28, 57, 94);
            var colBlue = Color.FromArgb(41, 98, 162);
            var colBlueHov = Color.FromArgb(52, 120, 196);
            var colAccent = Color.FromArgb(30, 144, 255);
            var colBg = Color.FromArgb(240, 245, 252);
            var colCard = Color.White;
            var colCardBrd = Color.FromArgb(200, 220, 245);
            var colTopBar = Color.FromArgb(52, 90, 140);
            var colGridHdr = Color.FromArgb(28, 57, 94);
            var colGridAlt = Color.FromArgb(232, 241, 252);
            var colText = Color.FromArgb(30, 30, 50);
            var colSubText = Color.FromArgb(110, 130, 160);
            var colRed = Color.FromArgb(192, 57, 43);
            var colRedHov = Color.FromArgb(231, 76, 60);
            var colWhite = Color.White;

  
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = colBg;
            ClientSize = new Size(1050, 620);
            MinimumSize = new Size(1050, 620);
            Name = "Form1";
            Text = "Railway Conformity System - 2026";

       
            pnlSidebar.BackColor = colNavy;
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Width = 220;
            pnlSidebar.Name = "pnlSidebar";

            label8.Text = "🚂  Railway CS";
            label8.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            label8.ForeColor = colWhite;
            label8.Location = new Point(15, 22);
            label8.Size = new Size(190, 28);
            label8.Name = "label8";

            var pnlAccentLine = new Panel();
            pnlAccentLine.BackColor = colAccent;
            pnlAccentLine.Location = new Point(15, 54);
            pnlAccentLine.Size = new Size(190, 3);
            pnlAccentLine.Name = "pnlAccentLine";

            btnLogout.Text = "🔙  Schimbă Utilizator";
            btnLogout.Font = new Font("Segoe UI", 9F);
            btnLogout.ForeColor = Color.FromArgb(200, 220, 255);
            btnLogout.BackColor = Color.FromArgb(40, 72, 115);
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatAppearance.MouseOverBackColor = colBlue;
            btnLogout.Location = new Point(10, 72);
            btnLogout.Size = new Size(200, 38);
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.Name = "btnLogout";
            btnLogout.TextAlign = ContentAlignment.MiddleLeft;
            btnLogout.Padding = new Padding(8, 0, 0, 0);
            btnLogout.Click += btnLogout_Click;

            var lblUserInfo = new Label();
            lblUserInfo.Name = "lblUserInfo";
            lblUserInfo.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblUserInfo.ForeColor = colAccent;
            lblUserInfo.Location = new Point(15, 122);
            lblUserInfo.Size = new Size(190, 18);
            lblUserInfo.Text = "Utilizator activ:";

            lblHelp.Text = "?  Ajutor & Permisiuni";
            lblHelp.Font = new Font("Segoe UI", 9F);
            lblHelp.ForeColor = Color.FromArgb(160, 190, 230);
            lblHelp.Cursor = Cursors.Help;
            lblHelp.Location = new Point(15, 570);
            lblHelp.Size = new Size(190, 20);
            lblHelp.Name = "lblHelp";
            lblHelp.Click += lblHelp_Click;

            pnlSidebar.Controls.Add(label8);
            pnlSidebar.Controls.Add(pnlAccentLine);
            pnlSidebar.Controls.Add(btnLogout);
            pnlSidebar.Controls.Add(lblUserInfo);
            pnlSidebar.Controls.Add(lblHelp);

            pnlTopBar.BackColor = colTopBar;
            pnlTopBar.Dock = DockStyle.Top;
            pnlTopBar.Height = 45;
            pnlTopBar.Name = "pnlTopBar";
            pnlTopBar.Padding = new Padding(15, 0, 15, 0);

            var lblTopTitle = new Label();
            lblTopTitle.Text = "Administrare Elemente de Cale Ferată";
            lblTopTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTopTitle.ForeColor = colWhite;
            lblTopTitle.Dock = DockStyle.Left;
            lblTopTitle.Width = 450;
            lblTopTitle.TextAlign = ContentAlignment.MiddleLeft;
            lblTopTitle.Name = "lblTopTitle";

            pnlTopBar.Controls.Add(lblTopTitle);

            pnlInputArea.BackColor = colBg;
            pnlInputArea.Dock = DockStyle.Top;
            pnlInputArea.Height = 185;
            pnlInputArea.Padding = new Padding(15, 12, 15, 10);
            pnlInputArea.Name = "pnlInputArea";

            pnlElementInfo.BackColor = colCard;
            pnlElementInfo.Location = new Point(15, 12);
            pnlElementInfo.Size = new Size(355, 158);
            pnlElementInfo.Name = "pnlElementInfo";

            var pnlElTop = new Panel();
            pnlElTop.BackColor = colNavy;
            pnlElTop.Location = new Point(0, 0);
            pnlElTop.Size = new Size(355, 5);

            var lblCardEl = new Label();
            lblCardEl.Text = "ELEMENT DE CALE";
            lblCardEl.Font = new Font("Segoe UI", 7.5F, FontStyle.Bold);
            lblCardEl.ForeColor = colBlue;
            lblCardEl.Location = new Point(14, 13);
            lblCardEl.Size = new Size(200, 14);
            lblCardEl.Name = "lblCardEl";

            label1.Text = "Nume";
            label1.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            label1.ForeColor = colSubText;
            label1.Location = new Point(14, 32);
            label1.Size = new Size(60, 14);
            label1.Name = "label1";

            txtName.Location = new Point(14, 48);
            txtName.Size = new Size(148, 23);
            txtName.BackColor = colBg;
            txtName.ForeColor = colText;
            txtName.BorderStyle = BorderStyle.FixedSingle;
            txtName.Font = new Font("Segoe UI", 9.5F);
            txtName.Name = "txtName";
            txtName.TextChanged += txtName_TextChanged;

            label2.Text = "Tip";
            label2.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            label2.ForeColor = colSubText;
            label2.Location = new Point(174, 32);
            label2.Size = new Size(40, 14);
            label2.Name = "label2";

            cmbType.Location = new Point(174, 48);
            cmbType.Size = new Size(162, 23);
            cmbType.BackColor = colBg;
            cmbType.ForeColor = colText;
            cmbType.FlatStyle = FlatStyle.Flat;
            cmbType.Font = new Font("Segoe UI", 9.5F);
            cmbType.Name = "cmbType";
            cmbType.FormattingEnabled = true;

            label3.Text = "Kilometraj";
            label3.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            label3.ForeColor = colSubText;
            label3.Location = new Point(14, 82);
            label3.Size = new Size(80, 14);
            label3.Name = "label3";
            label3.Click += label3_Click;

            txtPosition.Location = new Point(14, 98);
            txtPosition.Size = new Size(148, 23);
            txtPosition.BackColor = colBg;
            txtPosition.ForeColor = colText;
            txtPosition.BorderStyle = BorderStyle.FixedSingle;
            txtPosition.Font = new Font("Segoe UI", 9.5F);
            txtPosition.Name = "txtPosition";

            btnAddElement.Text = "➕  Adaugă Element";
            btnAddElement.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnAddElement.BackColor = colBlue;
            btnAddElement.ForeColor = colWhite;
            btnAddElement.FlatStyle = FlatStyle.Flat;
            btnAddElement.FlatAppearance.BorderSize = 0;
            btnAddElement.FlatAppearance.MouseOverBackColor = colBlueHov;
            btnAddElement.Location = new Point(174, 96);
            btnAddElement.Size = new Size(162, 28);
            btnAddElement.Cursor = Cursors.Hand;
            btnAddElement.Name = "btnAddElement";
            btnAddElement.Click += btnAddElement_Click;

            pnlElementInfo.Controls.Add(pnlElTop);
            pnlElementInfo.Controls.Add(lblCardEl);
            pnlElementInfo.Controls.Add(label1);
            pnlElementInfo.Controls.Add(txtName);
            pnlElementInfo.Controls.Add(label2);
            pnlElementInfo.Controls.Add(cmbType);
            pnlElementInfo.Controls.Add(label3);
            pnlElementInfo.Controls.Add(txtPosition);
            pnlElementInfo.Controls.Add(btnAddElement);

            pnlMeasurementInfo.BackColor = colCard;
            pnlMeasurementInfo.Location = new Point(385, 12);
            pnlMeasurementInfo.Size = new Size(430, 158);
            pnlMeasurementInfo.Name = "pnlMeasurementInfo";

            var pnlMeasTop = new Panel();
            pnlMeasTop.BackColor = colNavy;
            pnlMeasTop.Location = new Point(0, 0);
            pnlMeasTop.Size = new Size(430, 5);

            var lblCardMeas = new Label();
            lblCardMeas.Text = "MĂSURĂTORI";
            lblCardMeas.Font = new Font("Segoe UI", 7.5F, FontStyle.Bold);
            lblCardMeas.ForeColor = colBlue;
            lblCardMeas.Location = new Point(14, 13);
            lblCardMeas.Size = new Size(150, 14);
            lblCardMeas.Name = "lblCardMeas";

            label4.Text = "Ecartament (mm)";
            label4.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            label4.ForeColor = colSubText;
            label4.Location = new Point(14, 32);
            label4.Size = new Size(120, 14);
            label4.Name = "label4";

            txtGauge.Location = new Point(14, 48);
            txtGauge.Size = new Size(118, 23);
            txtGauge.BackColor = colBg;
            txtGauge.ForeColor = colText;
            txtGauge.BorderStyle = BorderStyle.FixedSingle;
            txtGauge.Font = new Font("Segoe UI", 9.5F);
            txtGauge.Name = "txtGauge";

            label5.Text = "Nivel (mm)";
            label5.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            label5.ForeColor = colSubText;
            label5.Location = new Point(146, 32);
            label5.Size = new Size(90, 14);
            label5.Name = "label5";
            label5.Click += label5_Click;

            txtLevel.Location = new Point(146, 48);
            txtLevel.Size = new Size(118, 23);
            txtLevel.BackColor = colBg;
            txtLevel.ForeColor = colText;
            txtLevel.BorderStyle = BorderStyle.FixedSingle;
            txtLevel.Font = new Font("Segoe UI", 9.5F);
            txtLevel.Name = "txtLevel";

            label6.Text = "Săgeată (mm)";
            label6.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            label6.ForeColor = colSubText;
            label6.Location = new Point(278, 32);
            label6.Size = new Size(110, 14);
            label6.Name = "label6";

            txtArrow.Location = new Point(278, 48);
            txtArrow.Size = new Size(118, 23);
            txtArrow.BackColor = colBg;
            txtArrow.ForeColor = colText;
            txtArrow.BorderStyle = BorderStyle.FixedSingle;
            txtArrow.Font = new Font("Segoe UI", 9.5F);
            txtArrow.Name = "txtArrow";

            btnAddMeasurement.Text = "📏  Salvează Măsurătoarea";
            btnAddMeasurement.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnAddMeasurement.BackColor = colBlue;
            btnAddMeasurement.ForeColor = colWhite;
            btnAddMeasurement.FlatStyle = FlatStyle.Flat;
            btnAddMeasurement.FlatAppearance.BorderSize = 0;
            btnAddMeasurement.FlatAppearance.MouseOverBackColor = colBlueHov;
            btnAddMeasurement.Location = new Point(14, 96);
            btnAddMeasurement.Size = new Size(195, 28);
            btnAddMeasurement.Cursor = Cursors.Hand;
            btnAddMeasurement.Name = "btnAddMeasurement";
            btnAddMeasurement.Click += btnAddMeasurement_Click;

            pnlMeasurementInfo.Controls.Add(pnlMeasTop);
            pnlMeasurementInfo.Controls.Add(lblCardMeas);
            pnlMeasurementInfo.Controls.Add(label4);
            pnlMeasurementInfo.Controls.Add(txtGauge);
            pnlMeasurementInfo.Controls.Add(label5);
            pnlMeasurementInfo.Controls.Add(txtLevel);
            pnlMeasurementInfo.Controls.Add(label6);
            pnlMeasurementInfo.Controls.Add(txtArrow);
            pnlMeasurementInfo.Controls.Add(btnAddMeasurement);

            pnlInputArea.Controls.Add(pnlElementInfo);
            pnlInputArea.Controls.Add(pnlMeasurementInfo);
 
            pnlGrid.BackColor = colBg;
            pnlGrid.Dock = DockStyle.Fill;
            pnlGrid.Padding = new Padding(15, 5, 15, 15);
            pnlGrid.Name = "pnlGrid";

            pnlGridHeader.BackColor = colNavy;
            pnlGridHeader.Dock = DockStyle.Top;
            pnlGridHeader.Height = 44;
            pnlGridHeader.Name = "pnlGridHeader";
            pnlGridHeader.Padding = new Padding(12, 0, 10, 0);

            lblGridTitle.Text = "Lista Elemente de Cale";
            lblGridTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblGridTitle.ForeColor = colWhite;
            lblGridTitle.Dock = DockStyle.Left;
            lblGridTitle.Width = 240;
            lblGridTitle.TextAlign = ContentAlignment.MiddleLeft;
            lblGridTitle.Name = "lblGridTitle";

            pnlActions.BackColor = Color.Transparent;
            pnlActions.Dock = DockStyle.Right;
            pnlActions.Width = 445;
            pnlActions.Name = "pnlActions";

            button1.Text = "🔄  Actualizează";
            button1.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            button1.BackColor = Color.FromArgb(52, 90, 140);
            button1.ForeColor = colWhite;
            button1.FlatStyle = FlatStyle.Flat;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatAppearance.MouseOverBackColor = colBlue;
            button1.Location = new Point(5, 7);
            button1.Size = new Size(120, 30);
            button1.Cursor = Cursors.Hand;
            button1.Name = "button1";
            button1.Click += button1_Click;

            button2.Text = "📋  Generează Raport";
            button2.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            button2.BackColor = colAccent;
            button2.ForeColor = colWhite;
            button2.FlatStyle = FlatStyle.Flat;
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatAppearance.MouseOverBackColor = colBlueHov;
            button2.Location = new Point(135, 7);
            button2.Size = new Size(160, 30);
            button2.Cursor = Cursors.Hand;
            button2.Name = "button2";
            button2.Click += button2_Click_1;

            btnDelete.Text = "🗑️  Șterge Selectat";
            btnDelete.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnDelete.BackColor = colRed;
            btnDelete.ForeColor = colWhite;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatAppearance.MouseOverBackColor = colRedHov;
            btnDelete.Location = new Point(305, 7);
            btnDelete.Size = new Size(135, 30);
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.Name = "btnDelete";
            btnDelete.Click += btnDelete_Click;

            pnlActions.Controls.Add(button1);
            pnlActions.Controls.Add(button2);
            pnlActions.Controls.Add(btnDelete);

            pnlGridHeader.Controls.Add(lblGridTitle);
            pnlGridHeader.Controls.Add(pnlActions);

            dgvElements.BackgroundColor = colWhite;
            dgvElements.BorderStyle = BorderStyle.None;
            dgvElements.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvElements.GridColor = colCardBrd;
            dgvElements.RowHeadersWidth = 40;
            dgvElements.RowTemplate.Height = 32;
            dgvElements.Dock = DockStyle.Fill;
            dgvElements.Name = "dgvElements";
            dgvElements.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;

            dgvElements.EnableHeadersVisualStyles = false;
            dgvElements.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvElements.ColumnHeadersDefaultCellStyle.BackColor = colNavy;
            dgvElements.ColumnHeadersDefaultCellStyle.ForeColor = colWhite;
            dgvElements.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvElements.ColumnHeadersDefaultCellStyle.SelectionBackColor = colNavy;

            dgvElements.DefaultCellStyle.BackColor = colWhite;
            dgvElements.DefaultCellStyle.ForeColor = colText;
            dgvElements.DefaultCellStyle.SelectionBackColor = colAccent;
            dgvElements.DefaultCellStyle.SelectionForeColor = colWhite;
            dgvElements.DefaultCellStyle.Font = new Font("Segoe UI", 9F);

            dgvElements.AlternatingRowsDefaultCellStyle.BackColor = colGridAlt;
            dgvElements.AlternatingRowsDefaultCellStyle.ForeColor = colText;

            dgvElements.RowHeadersDefaultCellStyle.BackColor = colNavy;
            dgvElements.RowHeadersDefaultCellStyle.ForeColor = Color.FromArgb(160, 190, 230);
            dgvElements.RowHeadersDefaultCellStyle.SelectionBackColor = colAccent;

            pnlGrid.Controls.Add(dgvElements);
            pnlGrid.Controls.Add(pnlGridHeader);

            var pnlMain = new Panel();
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.BackColor = colBg;
            pnlMain.Name = "pnlMain";

            pnlMain.Controls.Add(pnlGrid);
            pnlMain.Controls.Add(pnlInputArea);
            pnlMain.Controls.Add(pnlTopBar);

            Controls.Add(pnlMain);
            Controls.Add(pnlSidebar);

            ((System.ComponentModel.ISupportInitialize)dgvElements).EndInit();
            pnlSidebar.ResumeLayout(false);
            pnlTopBar.ResumeLayout(false);
            pnlInputArea.ResumeLayout(false);
            pnlElementInfo.ResumeLayout(false);
            pnlMeasurementInfo.ResumeLayout(false);
            pnlActions.ResumeLayout(false);
            pnlGrid.ResumeLayout(false);
            pnlGridHeader.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvElements;
        private Button button1;
        private Button button2;
        private Button btnAddElement;
        private Button btnDelete;
        private Button btnAddMeasurement;
        private Button btnLogout;

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label8;
        private Label lblHelp;
        private Label lblGridTitle;

        private TextBox txtName;
        private TextBox txtPosition;
        private TextBox txtGauge;
        private TextBox txtLevel;
        private TextBox txtArrow;
        private ComboBox cmbType;

        private Panel pnlSidebar;
        private Panel pnlTopBar;
        private Panel pnlInputArea;
        private Panel pnlElementInfo;
        private Panel pnlMeasurementInfo;
        private Panel pnlActions;
        private Panel pnlGrid;
        private Panel pnlGridHeader;

        private ToolTip toolTip1;
    }
}