using System;
using System.Drawing;
using System.Windows.Forms;
using RailwayConformityApp.Data;
using RailwayConformityApp.Models;
using System.Drawing.Drawing2D;
using System.Threading.Tasks;

namespace RailwayConformityApp
{
    public partial class LoginForm : Form
    {
        private UserRepository _userRepo = new UserRepository();

        public System.Drawing.Color NavyColor = Color.FromArgb(44, 62, 80);
        public System.Drawing.Color GreenAction = Color.FromArgb(39, 174, 96);

        public LoginForm()
        {
            InitializeComponent();

            this.StartPosition = FormStartPosition.CenterScreen;

            this.BackColor = NavyColor;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            StilizeazaControale();
            IncarcaUtilizatori();

            //this.Paint += LoginForm_Paint;
            this.Load += (s, e) =>
            {
               // RotunjesteControl(btnLogin, 10);
            };
        }

        private void StilizeazaControale()
        {
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.BackColor = GreenAction;
            btnLogin.ForeColor = Color.White;
            btnLogin.Font = new Font("Segoe UI", 8, FontStyle.Bold);
            btnLogin.Text = "LOGARE";
            btnLogin.Cursor = Cursors.Hand;

            btnLogin.MouseEnter += (s, e) => btnLogin.BackColor = Color.FromArgb(46, 204, 113);
            btnLogin.MouseLeave += (s, e) => btnLogin.BackColor = GreenAction;

            cmbUsers.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbUsers.Font = new Font("Segoe UI", 11);
        }

        private void LoginForm_Paint(object sender, PaintEventArgs e)
        {
            Rectangle rect = new Rectangle(cmbUsers.Left - 40, cmbUsers.Top - 60, cmbUsers.Width + 80, btnLogin.Bottom - cmbUsers.Top + 100);

            using (Pen shadowPen = new Pen(Color.FromArgb(40, 0, 0, 0), 2))
            {
                for (int i = 1; i <= 12; i++)
                {
                    e.Graphics.DrawRectangle(shadowPen, rect.X + i, rect.Y + i, rect.Width, rect.Height);
                }
            }
        }

        private void IncarcaUtilizatori()
        {
            try
            {
                var users = _userRepo.GetAllUsers();
                cmbUsers.DataSource = users;
                cmbUsers.DisplayMember = "Username";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Eroare la încărcarea utilizatorilor: " + ex.Message);
            }
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            if (cmbUsers.SelectedItem != null)
            {
                Session.CurrentUser = (User)cmbUsers.SelectedItem;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                System.Media.SystemSounds.Asterisk.Play();
                await ShakeControl(cmbUsers);
            }
        }

        private async Task ShakeControl(Control control)
        {
            var originalLocation = control.Location;
            for (int i = 0; i < 3; i++)
            {
                control.Location = new Point(originalLocation.X + 10, originalLocation.Y);
                await Task.Delay(50);
                control.Location = new Point(originalLocation.X - 10, originalLocation.Y);
                await Task.Delay(50);
            }
            control.Location = originalLocation;
        }

        private void RotunjesteControl(Control control, int raza)
        {
            GraphicsPath gp = new GraphicsPath();
            gp.AddArc(0, 0, raza, raza, 180, 90);
            gp.AddArc(control.Width - raza, 0, raza, raza, 270, 90);
            gp.AddArc(control.Width - raza, control.Height - raza, raza, raza, 0, 90);
            gp.AddArc(0, control.Height - raza, raza, raza, 90, 90);
            gp.CloseAllFigures();
            control.Region = new Region(gp);
        }
    }
}