using System;
using System.Collections.Generic;
using System.Data.SQLite;
using RailwayConformityApp.Models;

namespace RailwayConformityApp.Data
{
    public class MeasurementRepository
    {
        // Folosim clasa helper SQLiteDatabase pentru a fi siguri că accesăm 
        // același fișier .db ca și restul aplicației
        private readonly SQLiteDatabase _db;

        public MeasurementRepository()
        {
            _db = new SQLiteDatabase();
        }

        /// <summary>
        /// Extrage toate măsurătorile pentru un anumit element. 
        /// Esențial pentru afișarea tabelelor în raportul PDF.
        /// </summary>
        public List<Measurement> GetByElementId(int elementId)
        {
            var list = new List<Measurement>();

            try
            {
                using (var conn = _db.Connect())
                {
                    // Selectăm măsurătorile, cele mai recente primele
                    string sql = "SELECT * FROM Measurements WHERE ElementId = @eid ORDER BY MeasuredAt DESC";

                    using (var cmd = new SQLiteCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@eid", elementId);

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                list.Add(new Measurement
                                {
                                    Id = Convert.ToInt32(reader["Id"]),
                                    ElementId = Convert.ToInt32(reader["ElementId"]),
                                    OperatorId = Convert.ToInt32(reader["OperatorId"]),
                                    Gauge = Convert.ToDouble(reader["Gauge"]),
                                    Level = Convert.ToDouble(reader["Level"]),
                                    Arrow = Convert.ToDouble(reader["Arrow"]),
                                    // Conversie sigură pentru data stocată în SQLite
                                    MeasuredAt = DateTime.Parse(reader["MeasuredAt"].ToString())
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Logare eroare în consolă pentru debug
                Console.WriteLine("Eroare la citirea măsurătorilor: " + ex.Message);
            }

            return list;
        }

        /// <summary>
        /// Salvează o măsurătoare nouă în baza de date.
        /// </summary>
        public void Save(Measurement m)
        {
            using (var conn = _db.Connect())
            {
                // Asigură-te că numele coloanelor corespund cu cele din baza de date
                string sql = "INSERT INTO Measurements (ElementId, OperatorId, Gauge, Level, Arrow, MeasuredAt) " +
                             "VALUES (@eid, @oid, @g, @l, @a, @d)";

                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@eid", m.ElementId);
                    cmd.Parameters.AddWithValue("@oid", m.OperatorId);
                    cmd.Parameters.AddWithValue("@g", m.Gauge);
                    cmd.Parameters.AddWithValue("@l", m.Level);
                    cmd.Parameters.AddWithValue("@a", m.Arrow);
                    // Salvăm data într-un format text standard pe care SQLite îl înțelege bine
                    cmd.Parameters.AddWithValue("@d", m.MeasuredAt.ToString("yyyy-MM-dd HH:mm:ss"));

                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}