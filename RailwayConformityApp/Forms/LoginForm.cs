using System;
using System.Drawing;
using System.Windows.Forms;
using System.Threading.Tasks;
using RailwayConformityApp.Data;
using RailwayConformityApp.Models;

namespace RailwayConformityApp
{
    public partial class LoginForm : Form
    {
        private UserRepository _userRepo = new UserRepository();

        public LoginForm()
        {
            InitializeComponent();
            IncarcaUtilizatori();
            AtaseazaEventuriCombo();
        }

        private void IncarcaUtilizatori()
        {
            try
            {
                var users = _userRepo.GetAllUsers();
                cmbUsers.DataSource = users;
                cmbUsers.DisplayMember = "Role";
                cmbUsers.ValueMember = "Id";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Eroare la încărcarea utilizatorilor: " + ex.Message,
                    "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AtaseazaEventuriCombo()
        {
            cmbUsers.SelectedIndexChanged += (s, e) =>
            {
                var hint = FindControlByName(pnlCard, "lblRoleHint") as Label;
                if (hint == null || cmbUsers.SelectedItem == null) return;

                var user = (User)cmbUsers.SelectedItem;
                hint.Text = user.Role switch
                {
                    Enums.UserRole.Worker => "🔵  Acces: vizualizare și generare rapoarte",
                    Enums.UserRole.Engineer => "🟡  Acces: adăugare elemente și măsurători",
                    Enums.UserRole.Administrator => "🟢  Acces: complet — inclusiv ștergere",
                    _ => ""
                };
            };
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
            var orig = control.Location;
            for (int i = 0; i < 3; i++)
            {
                control.Location = new Point(orig.X + 8, orig.Y);
                await Task.Delay(50);
                control.Location = new Point(orig.X - 8, orig.Y);
                await Task.Delay(50);
            }
            control.Location = orig;
        }

        private Control FindControlByName(Control parent, string name)
        {
            foreach (Control c in parent.Controls)
            {
                if (c.Name == name) return c;
                var found = FindControlByName(c, name);
                if (found != null) return found;
            }
            return null;
        }
    }
}