using System;

namespace RailwayConformityApp.Models
{
    public class Measurement
    {
        public int Id { get; set; }
        public int ElementId { get; set; }
        public int OperatorId { get; set; }

        public double Gauge { get; set; }
        public double Level { get; set; }
        public double Arrow { get; set; }
        public DateTime MeasuredAt { get; set; }

        public Measurement()
        {
            MeasuredAt = DateTime.Now;
        }

        // Metodă pentru a verifica dacă datele introduse de utilizator au sens
        public bool Validate()
        {
            // Ecartamentul normal e 1435mm. Sub 1000 sau peste 1600 e clar o greșeală de tastare.
            // Nivelul și săgeata pot fi 0, dar nu negative în acest context de valori absolute.
            if (Gauge < 1000 || Gauge > 1600) return false;
            if (Level < -100 || Level > 100) return false; // Ajustează limitele conform cerințelor
            if (Arrow < -100 || Arrow > 100) return false;

            return true;
        }

        // Această metodă va fi utilă dacă vrei să muți logica de "ADMIS/RESPINS" 
        // din ReportGenerator direct în obiectul Measurement.
        public ConformityResult GetConformity()
        {
            // Momentan returnăm un obiect nou, dar aici poți adăuga logica de calcul
            return new ConformityResult();
        }
    }
}