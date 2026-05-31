namespace RailwayConformityApp
{
    partial class LoginForm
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
            cmbUsers = new ComboBox();
            btnLogin = new Button();
            label1 = new Label();
            label2 = new Label();
            panel1 = new Panel();
            panel2 = new Panel();
            pictureBox1 = new PictureBox();
            pnlLeft = new Panel();
            pnlRight = new Panel();
            pnlCard = new Panel();
            pnlAccent = new Panel();

            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            pnlLeft.SuspendLayout();
            pnlRight.SuspendLayout();
            pnlCard.SuspendLayout();
            SuspendLayout();

            var colNavy = Color.FromArgb(28, 57, 94);
            var colBlue = Color.FromArgb(41, 98, 162);
            var colBlueHov = Color.FromArgb(52, 120, 196);
            var colAccent = Color.FromArgb(30, 144, 255);
            var colBg = Color.FromArgb(240, 245, 252);
            var colCard = Color.White;
            var colText = Color.FromArgb(30, 30, 50);
            var colSub = Color.FromArgb(110, 130, 160);
            var colWhite = Color.White;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = colBg;
            ClientSize = new Size(520, 360);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Name = "LoginForm";
            Text = "Railway Conformity System — Autentificare";

            pnlLeft.BackColor = colNavy;
            pnlLeft.Dock = DockStyle.Left;
            pnlLeft.Width = 8;
            pnlLeft.Name = "pnlLeft";

            pnlRight.BackColor = colBg;
            pnlRight.Dock = DockStyle.Fill;
            pnlRight.Name = "pnlRight";

            label2.Text = "🚂  Railway Conformity System";
            label2.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            label2.ForeColor = colNavy;
            label2.Location = new Point(40, 38);
            label2.Size = new Size(432, 30);
            label2.Name = "label2";

            var lblSub = new Label();
            lblSub.Text = "Selectează utilizatorul pentru a continua";
            lblSub.Font = new Font("Segoe UI", 9F);
            lblSub.ForeColor = colSub;
            lblSub.Location = new Point(40, 72);
            lblSub.Size = new Size(380, 18);
            lblSub.Name = "lblSub";

            pnlAccent.BackColor = colAccent;
            pnlAccent.Location = new Point(40, 100);
            pnlAccent.Size = new Size(432, 2);
            pnlAccent.Name = "pnlAccent";

            pnlCard.BackColor = colCard;
            pnlCard.Location = new Point(40, 116);
            pnlCard.Size = new Size(432, 190);
            pnlCard.Name = "pnlCard";

            var pnlCardTop = new Panel();
            pnlCardTop.BackColor = colNavy;
            pnlCardTop.Location = new Point(0, 0);
            pnlCardTop.Size = new Size(432, 5);

            label1.Text = "UTILIZATOR";
            label1.Font = new Font("Segoe UI", 7.5F, FontStyle.Bold);
            label1.ForeColor = colBlue;
            label1.Location = new Point(25, 22);
            label1.Size = new Size(120, 14);
            label1.Name = "label1";

            cmbUsers.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbUsers.Font = new Font("Segoe UI", 10.5F);
            cmbUsers.BackColor = colBg;
            cmbUsers.ForeColor = colText;
            cmbUsers.FlatStyle = FlatStyle.Flat;
            cmbUsers.Location = new Point(25, 40);
            cmbUsers.Size = new Size(382, 28);
            cmbUsers.Name = "cmbUsers";
            cmbUsers.TabIndex = 0;
            cmbUsers.FormattingEnabled = true;

            var sepCombo = new Panel();
            sepCombo.BackColor = colAccent;
            sepCombo.Location = new Point(25, 70);
            sepCombo.Size = new Size(382, 2);
            sepCombo.Name = "sepCombo";

            var lblRoleHint = new Label();
            lblRoleHint.Name = "lblRoleHint";
            lblRoleHint.Font = new Font("Segoe UI", 8.5F);
            lblRoleHint.ForeColor = colSub;
            lblRoleHint.Location = new Point(25, 78);
            lblRoleHint.Size = new Size(382, 18);
            lblRoleHint.Text = "";

            btnLogin.Text = "AUTENTIFICARE  →";
            btnLogin.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLogin.BackColor = colNavy;
            btnLogin.ForeColor = colWhite;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatAppearance.MouseOverBackColor = colBlue;
            btnLogin.Location = new Point(25, 108);
            btnLogin.Size = new Size(382, 46);
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.Name = "btnLogin";
            btnLogin.TabIndex = 1;
            btnLogin.Click += btnLogin_Click;

            pnlCard.Controls.Add(pnlCardTop);
            pnlCard.Controls.Add(label1);
            pnlCard.Controls.Add(cmbUsers);
            pnlCard.Controls.Add(sepCombo);
            pnlCard.Controls.Add(lblRoleHint);
            pnlCard.Controls.Add(btnLogin);

            var lblFooter = new Label();
            lblFooter.Text = "© 2026 Railway Conformity System";
            lblFooter.Font = new Font("Segoe UI", 7.5F);
            lblFooter.ForeColor = colSub;
            lblFooter.Location = new Point(40, 322);
            lblFooter.Size = new Size(432, 16);
            lblFooter.TextAlign = ContentAlignment.MiddleCenter;
            lblFooter.Name = "lblFooter";

            pictureBox1.Visible = false;
            panel1.Visible = false;
            panel2.Visible = false;

            pnlRight.Controls.Add(label2);
            pnlRight.Controls.Add(lblSub);
            pnlRight.Controls.Add(pnlAccent);
            pnlRight.Controls.Add(pnlCard);
            pnlRight.Controls.Add(lblFooter);

            Controls.Add(pnlRight);
            Controls.Add(pnlLeft);

            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            pnlLeft.ResumeLayout(false);
            pnlRight.ResumeLayout(false);
            pnlCard.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private ComboBox cmbUsers;
        private Button btnLogin;
        private Label label1;
        private Label label2;
        private Panel panel1;
        private Panel panel2;
        private Panel pnlLeft;
        private Panel pnlRight;
        private Panel pnlCard;
        private Panel pnlAccent;
        private PictureBox pictureBox1;
    }
}