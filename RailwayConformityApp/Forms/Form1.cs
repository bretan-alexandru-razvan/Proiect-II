using RailwayConformityApp.Models;
using RailwayConformityApp.Enums;
using RailwayConformityApp.Data;
using System;
using System.Windows.Forms;
using System.Collections.Generic;

namespace RailwayConformityApp
{
    public partial class Form1 : Form
    {
        private Data.MeasurementRepository _repoMeasurements = new Data.MeasurementRepository();
        private TrackElementRepository _repo = new TrackElementRepository();

        private readonly Color ColAccent = Color.FromArgb(30, 144, 255);
        private readonly Color ColNavy = Color.FromArgb(28, 57, 94);
        private readonly Color ColSubText = Color.FromArgb(110, 130, 160);

        public Form1()
        {
            InitializeComponent();

            txtLevel.KeyPress += ValidareCifre_KeyPress;
            txtArrow.KeyPress += ValidareCifre_KeyPress;

            dgvElements.MultiSelect = true;
            dgvElements.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvElements.RowPostPaint += dgvElements_RowPostPaint;

            cmbType.DataSource = Enum.GetValues(typeof(ElementType));

            RefreshGrid();
            ApplyPermissions();
        }

        private void ApplyPermissions()
        {
            var user = Session.CurrentUser;
            if (user == null) return;

            string helpText = "";

            pnlElementInfo.Visible = true;
            pnlMeasurementInfo.Visible = true;
            btnAddElement.Visible = true;
            btnAddMeasurement.Visible = true;
            btnDelete.Visible = true;

            UpdateSidebarUserLabel(user);

            switch (user.Role)
            {
                case UserRole.Worker:
                    helpText = "MOD VIZUALIZARE:\n• Poți genera rapoarte PDF.\n• Nu poți adăuga sau șterge date.";
                    this.Text = $"Railway CS  —  Vizualizare ({user.Username})";
                    pnlElementInfo.Visible = false;
                    pnlMeasurementInfo.Visible = false;
                    btnAddElement.Visible = false;
                    btnAddMeasurement.Visible = false;
                    btnDelete.Visible = false;
                    break;

                case UserRole.Engineer:
                    helpText = "MOD TEHNIC:\n• Poți adăuga elemente și măsurători.\n• Ștergerea este restricționată.";
                    this.Text = $"Railway CS  —  Editare ({user.Username})";
                    btnDelete.Visible = false;
                    break;

                case UserRole.Administrator:
                    helpText = "MOD ADMIN:\n• Acces complet la toate funcțiile.\n• Poți șterge înregistrări.";
                    this.Text = $"Railway CS  —  Administrator ({user.Username})";
                    break;
            }

            toolTip1.SetToolTip(lblHelp, helpText);
            toolTip1.ToolTipTitle = $"Permisiuni — {user.Role}";
            toolTip1.ToolTipIcon = ToolTipIcon.Info;
        }

        private void UpdateSidebarUserLabel(Models.User user)
        {
            foreach (Control c in pnlSidebar.Controls)
            {
                if (c.Name == "lblUserInfo")
                {
                    c.Text = $"👤  {user.Username}  [{user.Role}]";
                    c.ForeColor = ColAccent;
                    c.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
                    break;
                }
            }
        }

        // ── GRID ──

        private void RefreshGrid()
        {
            dgvElements.DataSource = null;
            dgvElements.DataSource = _repo.GetAll();
            if (dgvElements.Columns["Id"] != null)
                dgvElements.Columns["Id"].Visible = false;
        }

        private void dgvElements_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            string rowNumber = (e.RowIndex + 1).ToString();
            var fmt = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };
            var bounds = new Rectangle(
                e.RowBounds.Left, e.RowBounds.Top,
                dgvElements.RowHeadersWidth, e.RowBounds.Height);

            e.Graphics.DrawString(rowNumber, this.Font,
                new SolidBrush(Color.FromArgb(160, 190, 230)), bounds, fmt);
        }

        // ── BUTOANE ──

        private void button1_Click(object sender, EventArgs e)
        {
            RefreshGrid();
        }

        private void btnAddElement_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtPosition.Text))
                {
                    MessageBox.Show("Te rugăm să completezi toate câmpurile!",
                        "Câmpuri lipsă", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var newElement = new TrackElement
                {
                    Name = txtName.Text,
                    Type = (ElementType)cmbType.SelectedItem,
                    Position = double.Parse(txtPosition.Text),
                    IsActive = true,
                    LineSection = "Sectiunea 1"
                };

                _repo.Save(newElement);
                MessageBox.Show($"Elementul '{newElement.Name}' a fost salvat cu succes!",
                    "Succes", MessageBoxButtons.OK, MessageBoxIcon.Information);

                RefreshGrid();
                ClearElementInputs();
            }
            catch (FormatException)
            {
                MessageBox.Show("Introduceți o valoare numerică validă pentru Kilometraj (ex: 120.5)",
                    "Format invalid", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Eroare la salvare: " + ex.Message,
                    "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddMeasurement_Click(object sender, EventArgs e)
        {
            if (dgvElements.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selectează mai întâi un element din listă!",
                    "Selecție necesară", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var selectedElement = (TrackElement)dgvElements.SelectedRows[0].DataBoundItem;

            try
            {
                var newMeasurement = new Measurement
                {
                    ElementId = selectedElement.Id,
                    OperatorId = Session.CurrentUser.Id,
                    Gauge = double.Parse(txtGauge.Text),
                    Level = double.Parse(txtLevel.Text),
                    Arrow = double.Parse(txtArrow.Text),
                    MeasuredAt = DateTime.Now
                };

                _repoMeasurements.Save(newMeasurement);
                MessageBox.Show("Măsurătoarea a fost salvată cu succes!",
                    "Succes", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearMeasurementInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Eroare la introducerea datelor: " + ex.Message,
                    "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvElements.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selectează mai întâi un element din tabel.",
                    "Selecție necesară", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var selectedElement = (TrackElement)dgvElements.SelectedRows[0].DataBoundItem;
            var confirmare = MessageBox.Show(
                $"Ești sigur că vrei să ștergi '{selectedElement.Name}'?",
                "Confirmare Ștergere",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirmare == DialogResult.Yes)
            {
                try
                {
                    _repo.Delete(selectedElement.Id);
                    MessageBox.Show("Elementul a fost șters cu succes!",
                        "Șters", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RefreshGrid();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Eroare la ștergere: " + ex.Message,
                        "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            if (dgvElements.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selectați cel puțin un element pentru a genera raportul!",
                    "Selecție necesară", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                var reportData = new Dictionary<TrackElement, List<Measurement>>();
                var measRepo = new Data.MeasurementRepository();

                foreach (DataGridViewRow row in dgvElements.SelectedRows)
                {
                    if (row.DataBoundItem is TrackElement el)
                        reportData.Add(el, measRepo.GetByElementId(el.Id));
                }

                if (reportData.Count == 0)
                {
                    MessageBox.Show("Nu s-au putut recupera datele pentru elementele selectate.",
                        "Atenție", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                new Services.ReportGenerator().GenerateBatchPdfReport(reportData);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Eroare la generarea raportului: {ex.Message}",
                    "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Session.CurrentUser = null;
            this.Hide();

            using (LoginForm login = new LoginForm())
            {
                if (login.ShowDialog() == DialogResult.OK)
                {
                    ApplyPermissions();
                    RefreshGrid();
                    this.Show();
                }
                else
                {
                    this.Close();
                }
            }
        }

        private void lblHelp_Click(object sender, EventArgs e)
        {
            var user = Session.CurrentUser;
            string detalii =
                $"Utilizator: {user.Username}\n" +
                $"Rol: {user.Role}\n" +
                $"Acces: {(user.Role == UserRole.Administrator ? "Total" : "Limitat")}\n\n" +
                "Pentru drepturi suplimentare, contactează administratorul.";

            MessageBox.Show(detalii, "Informații Cont",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ── UTILITĂȚI ──

        private void ClearElementInputs()
        {
            txtName.Clear();
            txtPosition.Clear();
            txtName.Focus();
        }

        private void ClearMeasurementInputs()
        {
            txtGauge.Clear();
            txtLevel.Clear();
            txtArrow.Clear();
        }

        private void ValidareCifre_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)
                && e.KeyChar != '.' && e.KeyChar != '-')
            {
                e.Handled = true;
                MessageBox.Show("Introdu doar valori numerice (ex: -2.5)",
                    "Input Neconform", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (e.CloseReason == CloseReason.UserClosing)
            {
                var rezultat = MessageBox.Show(
                    "Ești sigur că vrei să închizi aplicația?",
                    "Confirmare ieșire",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (rezultat == DialogResult.No)
                    e.Cancel = true;
            }
        }

        private void txtName_TextChanged(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }
        private void label5_Click(object sender, EventArgs e) { }
    }
}