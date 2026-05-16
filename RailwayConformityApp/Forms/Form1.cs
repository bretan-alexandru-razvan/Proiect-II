using RailwayConformityApp.Models;
using RailwayConformityApp.Enums;
using RailwayConformityApp.Data;
using System;
using System.Windows.Forms;

namespace RailwayConformityApp
{
    public partial class Form1 : Form

    {
        private RailwayConformityApp.Data.TrackElementRepository _repoElements = new RailwayConformityApp.Data.TrackElementRepository();
        private Data.MeasurementRepository _repoMeasurements = new Data.MeasurementRepository();
        private TrackElementRepository _repo = new TrackElementRepository();

        public Form1()
        {
            InitializeComponent();
            StilizeazaInterfata();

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

            panel1.BackColor = Color.FromArgb(44, 62, 80);
            label8.ForeColor = Color.White;

            pnlElementInfo.Visible = true;
            pnlMeasurementInfo.Visible = true;
            btnAddElement.Visible = true;
            btnAddMeasurement.Visible = true;
            btnDelete.Visible = true;

            switch (user.Role)
            {
                case UserRole.Worker:
                    helpText = "MOD VIZUALIZARE:\n• Poți genera rapoarte PDF.\n• Nu poți adăuga sau șterge date.";
                    this.Text = $"Railway App - Vizualizare & Raportare ({user.Username})";

                    pnlElementInfo.Visible = false;
                    pnlMeasurementInfo.Visible = false;
                    btnAddElement.Visible = false;
                    btnAddMeasurement.Visible = false;
                    btnDelete.Visible = false;
                    break;

                case UserRole.Engineer:
                    helpText = "MOD TEHNIC:\n• Poți adăuga elemente noi și măsurători.\n• Ștergerea elementelor este restricționată.";
                    this.Text = $"Railway App - Editare & Măsurători ({user.Username})";

                    btnDelete.Visible = false;
                    break;

                case UserRole.Administrator:
                    helpText = "MOD ADMIN:\n• Acces complet la toate funcțiile sistemului.\n• Poți șterge înregistrări din baza de date.";
                    this.Text = $"Railway App - Administrare Completă ({user.Username})";
                    break;
            }

            toolTip1.SetToolTip(lblHelp, helpText);
            toolTip1.ToolTipTitle = $"Permisiuni {user.Role}";
            toolTip1.ToolTipIcon = ToolTipIcon.Info;
        }

        private void SetVisibilityGroupElement(bool visible)
        {
            label1.Visible = txtName.Visible = visible;
            label2.Visible = cmbType.Visible = visible;
            label3.Visible = txtPosition.Visible = visible;
        }

        private void SetVisibilityGroupMeasurement(bool visible)
        {
            label4.Visible = txtGauge.Visible = visible;
            label5.Visible = txtLevel.Visible = visible;
            label6.Visible = txtArrow.Visible = visible;
        }

        private void btnAddElement_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtPosition.Text))
                {
                    MessageBox.Show("Te rugăm să completezi toate câmpurile!");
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

                MessageBox.Show($"Elementul '{newElement.Name}' a fost salvat cu succes în bază!");

                RefreshGrid();
                ClearInputs();
            }
            catch (FormatException)
            {
                MessageBox.Show("Te rugăm să introduci o valoare numerică validă pentru Poziție (ex: 120.5)");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Eroare la salvare: " + ex.Message);
            }
        }

        private void RefreshGrid()
        {
            dgvElements.DataSource = null;
            dgvElements.DataSource = _repo.GetAll();

            if (dgvElements.Columns["Id"] != null) dgvElements.Columns["Id"].Visible = false;
        }
        private void ClearInputFields()
        {
            txtGauge.Clear();
            txtLevel.Clear();
            txtArrow.Clear();
        }

        private void ClearInputs()
        {
            txtName.Clear();
            txtPosition.Clear();
            txtName.Focus();
        }


        private void btnAddMeasurement_Click(object sender, EventArgs e)
        {
            if (dgvElements.SelectedRows.Count == 0)
            {
                MessageBox.Show("Te rog să selectezi mai întâi un element de cale din listă!");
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

                MessageBox.Show("Măsurătoarea a fost salvată cu succes!");

                ClearInputFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Eroare la introducerea datelor: " + ex.Message);
            }
        }
        private void button2_Click_1(object sender, EventArgs e)
        {
            if (dgvElements.SelectedRows.Count > 0)
            {
                try
                {
                    var reportData = new Dictionary<TrackElement, List<Measurement>>();
                    var measRepo = new RailwayConformityApp.Data.MeasurementRepository();

                    foreach (DataGridViewRow row in dgvElements.SelectedRows)
                    {

                        if (row.DataBoundItem is TrackElement selectedElement)
                        {
                            var measurements = measRepo.GetByElementId(selectedElement.Id);

                            reportData.Add(selectedElement, measurements);
                        }
                    }

                    if (reportData.Count == 0)
                    {
                        MessageBox.Show("Nu s-au putut recupera datele pentru elementele selectate.", "Atenție", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    var reportService = new RailwayConformityApp.Services.ReportGenerator();
                    reportService.GenerateBatchPdfReport(reportData);

                }
                catch (Exception ex)
                {
                    MessageBox.Show($"A apărut o eroare la generarea raportului colectiv: {ex.Message}", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Vă rugăm să selectați cel puțin un element din tabel pentru a genera raportul!", "Selecție necesară", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var listaElemente = _repoElements.GetAll();
            dgvElements.DataSource = listaElemente;
        }

        private void txtName_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }
        private void ValidareCifre_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;

                MessageBox.Show("Te rog introdu doar cifre (caractere numerice)!",
                                "Input Neconform",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvElements.SelectedRows.Count > 0)
            {
                var selectedElement = (TrackElement)dgvElements.SelectedRows[0].DataBoundItem;

                var confirmare = MessageBox.Show(
                    $"Ești sigur că vrei să ștergi elementul '{selectedElement.Name}'?",
                    "Confirmare Ștergere",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirmare == DialogResult.Yes)
                {
                    try
                    {
                        _repo.Delete(selectedElement.Id);

                        MessageBox.Show("Elementul a fost șters cu succes!");
                        RefreshGrid();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Eroare la ștergere: " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Te rog să selectezi mai întâi un element din tabel (click pe marginea din stânga a rândului).");
            }
        }

        private void dgvElements_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            string rowNumber = (e.RowIndex + 1).ToString();

            var centerFormat = new StringFormat()
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };

            var headerBounds = new Rectangle(e.RowBounds.Left, e.RowBounds.Top, dgvElements.RowHeadersWidth, e.RowBounds.Height);

            e.Graphics.DrawString(rowNumber, this.Font, SystemBrushes.ControlText, headerBounds, centerFormat);
        }

        private void StilizeazaInterfata()
        {
            dgvElements.BorderStyle = BorderStyle.None;
            dgvElements.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(238, 239, 249);
            dgvElements.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvElements.DefaultCellStyle.SelectionBackColor = Color.SteelBlue;
            dgvElements.DefaultCellStyle.SelectionForeColor = Color.WhiteSmoke;
            dgvElements.BackgroundColor = Color.White;

            dgvElements.EnableHeadersVisualStyles = false;
            dgvElements.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvElements.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(44, 62, 80);
            dgvElements.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvElements.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            dgvElements.RowTemplate.Height = 30;

            foreach (Control c in this.Controls)
            {
                if (c is Button btn)
                {
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderSize = 0;
                    btn.Cursor = Cursors.Hand;
                }
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Session.CurrentUser = null;

            this.Hide();
            btnLogout.MouseEnter += (s, e) => btnLogout.BackColor = Color.FromArgb(100, 255, 255, 255);
            btnLogout.MouseLeave += (s, e) => btnLogout.BackColor = Color.Transparent;

            using (LoginForm login = new LoginForm())
            {
                if (login.ShowDialog() == DialogResult.OK)
                {
                    ApplyPermissions();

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
            string detalii = $"Utilizator: {user.Username}\n" +
                             $"Rol: {user.Role}\n" +
                             $"Acces: {(user.Role == UserRole.Administrator ? "Total" : "Limitat")}\n\n" +
                             "Dacă ai nevoie de drepturi suplimentare, contactează administratorul sistemului.";

            MessageBox.Show(detalii, "Informații Cont", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}