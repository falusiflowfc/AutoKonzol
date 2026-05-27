using System;
using System.Collections.Generic;
using System.Text;

namespace AutoKonzol
{
    internal class Auto
    {
        public int Azonosito { get; set; }
        public int Evjarat { get; set; }
        public Gyarto Gyarto { get; set; }
        public string Modell { get; set; }
        public int KilometeroraAllas { get; set; }
        public Karosszeria Karosszeria { get; set; }
        public int HengerekSzama { get; set; }
        public Valto Valto { get; set; }
        public string KulsoSzin { get; set; }
        public string BelsoSzin { get; set; }
        public int SzemelyekSzama { get; set; }
        public int Ajtok { get; set; }
        public double FogyasztasVarosban { get; set; }
        public double FogyasztasAutopalyan { get; set; }
        public double Ar { get; set; }
        public double Forint { get; set; }

        public string Average
        {
            get 
            {                 
                double average = (FogyasztasVarosban + FogyasztasAutopalyan) / 2;
                return average.ToString("0.00");
            }

        }

        public Auto(string sor)
        {
            var data = sor.Split(';');
            Azonosito = int.Parse(data[0]);
            Evjarat = int.Parse(data[1]);
            Gyarto = new Gyarto(int.Parse(data[2]), data[3]);
            Modell = data[4];
            KilometeroraAllas = int.Parse(data[5]);
            Karosszeria = new Karosszeria(int.Parse(data[6]), data[7]);
            HengerekSzama = int.Parse(data[8]);
            Valto = new Valto(int.Parse(data[9]), data[10]);
            KulsoSzin = data[11];
            BelsoSzin = data[12];
            SzemelyekSzama = int.Parse(data[13]);
            Ajtok = int.Parse(data[14]);
            FogyasztasVarosban = double.Parse(data[15]);
            FogyasztasAutopalyan = double.Parse(data[16]);
            Ar = double.Parse(data[17]);
            Forint = Ar * Math.Round(248.02);

        }


        public override string ToString()
        {
            return
                $"{Azonosito}.autó\n" +
                        $"\tGyártó - modell {Gyarto.GyartoNev} - {Modell}\n" +
                        $"\tFogyasztás: {Average} l/100km\n" +
                        $"\tKillométer állása: {KilometeroraAllas} km\n" +
                        $"\tVáltó típusa: {Valto.ValtoNev}\n" +
                        $"\tÁra (CAD): {Ar}";
                        //$"\tÁra (HUF): {Forint}";
            //return $"\tAzonosító: {Azonosito}\n" +
            //    $"\tÉvjárat: {Evjarat}\n" +
            //    $"\tGyártó: {Gyarto.GyartoNev}\n" +
            //    $"\tModell: {Modell}\n" +
            //    $"\tKilométeróra állás: {KilometeroraAllas}\n" +
            //    $"\tKarosszéria: {Karosszeria.KarosszeriaNev}\n" +
            //    $"\tHengerek száma: {HengerekSzama}\n" +
            //    $"\tVáltó: {Valto.ValtoNev}\n" +
            //    $"\tKülső szín: {KulsoSzin}\n" +
            //    $"\tBelső szín: {BelsoSzin}\n" +
            //    $"\tSzemélyek száma: {SzemelyekSzama}\n" +
            //    $"\tAjtók: {Ajtok}\n" +
            //    $"\tFogyasztás városban: {FogyasztasVarosban}\n" +
            //    $"\tFogyasztás autópályán: {FogyasztasAutopalyan}\n" +
            //    $"\tÁr: {Ar}\n" +
            //    $"\tÁtlagos fogyasztás: {Average}";
        }


    }
}
