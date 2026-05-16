using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using SelectPdf;
using RailwayConformityApp.Models;
using System.Windows.Forms;
using System.Linq;

namespace RailwayConformityApp.Services
{
    public class ReportGenerator
    {
        /// <summary>
        /// Generează un raport PDF pentru mai multe elemente deodată.
        /// </summary>
        public void GenerateBatchPdfReport(Dictionary<TrackElement, List<Measurement>> reportData)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("<html><head><style>");
            sb.Append("body { font-family: 'Segoe UI', Arial; margin: 30px; color: #333; }");
            sb.Append(".header { text-align: center; border-bottom: 2px solid #2c3e50; padding-bottom: 15px; margin-bottom: 20px; }");
            // Forțăm fiecare secțiune de element să înceapă pe o pagină nouă
            sb.Append(".element-section { page-break-after: always; margin-bottom: 30px; }");
            sb.Append(".info { margin-top: 10px; padding: 15px; background: #f8f9fa; border-left: 5px solid #2c3e50; border-radius: 0 5px 5px 0; }");
            sb.Append("table { width: 100%; border-collapse: collapse; margin-top: 20px; }");
            sb.Append("th { background-color: #2c3e50; color: white; padding: 12px; font-size: 14px; }");
            sb.Append("td { padding: 10px; border-bottom: 1px solid #ddd; text-align: center; font-size: 13px; }");
            sb.Append(".pass { color: #27ae60; font-weight: bold; }");
            sb.Append(".fail { color: #e74c3c; font-weight: bold; }");
            sb.Append("h2 { color: #2c3e50; margin-top: 0; }");
            sb.Append("</style></head><body>");

            sb.Append("<div class='header'><h1>Raport Tehnic Colectiv de Conformitate Cale</h1>");
            sb.Append($"<p>Data generării: {DateTime.Now:dd.MM.yyyy HH:mm}</p></div>");

            foreach (var entry in reportData)
            {
                var element = entry.Key;
                var measurements = entry.Value;

                sb.Append("<div class='element-section'>");
                sb.Append("<div class='info'>");
                sb.Append($"<h2>Element: {element.Name}</h2>");
                sb.Append($"<p><b>Tip:</b> {element.Type} | <b>Locație:</b> {element.LineSection} (km {element.Position})</p>");
                sb.Append($"<p><b>Inspector:</b> {Session.CurrentUser.Username}</p>");
                sb.Append("</div>");

                if (measurements == null || measurements.Count == 0)
                {
                    sb.Append("<p style='margin-top:20px; color:#7f8c8d;'><i>Nu s-au găsit măsurători înregistrate pentru acest element.</i></p>");
                }
                else
                {
                    sb.Append("<table><thead><tr>");
                    sb.Append("<th>Data</th><th>Ecartament (mm)</th><th>Nivel (mm)</th><th>Săgeată (mm)</th><th>Status</th>");
                    sb.Append("</tr></thead><tbody>");

                    foreach (var m in measurements)
                    {
                        // Validare conform standardelor (Exemplu: 1435mm +/- limite)
                        bool isGaugeOk = m.Gauge >= 1432 && m.Gauge <= 1448;
                        bool isLevelOk = Math.Abs(m.Level) <= 3;
                        bool isArrowOk = Math.Abs(m.Arrow) <= 4;

                        bool isOk = isGaugeOk && isLevelOk && isArrowOk;
                        string statusText = isOk ? "<span class='pass'>ADMIS</span>" : "<span class='fail'>RESPINS</span>";

                        sb.Append("<tr>");
                        sb.Append($"<td>{m.MeasuredAt:dd.MM.yyyy}</td>");
                        sb.Append($"<td>{m.Gauge}</td><td>{m.Level}</td><td>{m.Arrow}</td><td>{statusText}</td>");
                        sb.Append("</tr>");
                    }
                    sb.Append("</tbody></table>");
                }
                sb.Append("</div>"); // Final secțiune element
            }

            sb.Append("</body></html>");

            try
            {
                HtmlToPdf converter = new HtmlToPdf();
                converter.Options.PdfPageSize = PdfPageSize.A4;
                converter.Options.MarginTop = 20;
                converter.Options.MarginBottom = 20;

                PdfDocument doc = converter.ConvertHtmlString(sb.ToString());

                string fileName = reportData.Count == 1
                    ? $"Raport_{reportData.Keys.First().Name}.pdf"
                    : $"Raport_Colectiv_{DateTime.Now:yyyyMMdd_HHmm}.pdf";

                string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), fileName);

                doc.Save(path);
                doc.Close();

                MessageBox.Show($"Raportul cu {reportData.Count} elemente a fost generat pe Desktop!", "Succes", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Eroare la generarea PDF-ului: {ex.Message}", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Păstrăm și metoda veche pentru compatibilitate, dar o facem să apeleze noua logică
        public void GeneratePdfReport(TrackElement element, List<Measurement> measurements)
        {
            var singleData = new Dictionary<TrackElement, List<Measurement>>
            {
                { element, measurements }
            };
            GenerateBatchPdfReport(singleData);
        }
    }
}