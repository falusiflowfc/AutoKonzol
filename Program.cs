using System.Text;

namespace AutoKonzol
{
    internal class Program
    {
        static void Main(string[] args)
        {
            const string KocsikCsv = @"..\..\..\SRC\carsData.csv";

            List<Auto> cars = new List<Auto>();

            using StreamReader sr = new StreamReader(KocsikCsv, Encoding.UTF8);

            _ = sr.ReadLine(); // Skip the header line
            while (!sr.EndOfStream)
            {
                cars.Add(new Auto(sr.ReadLine()));
            }
            //foreach (var item in cars)
            //{
            //    Console.WriteLine(item);
            //}

            Console.WriteLine($"5. feladat\n");
            var f5 = cars.Where(
                x => x.Gyarto.GyartoNev == "Rolls-Royce" &&
                x.Karosszeria.KarosszeriaNev == "Sedan" &&
                x.HengerekSzama == 8);
            var f5Count = f5.Count();
            Console.WriteLine($"\t{f5Count} használt autót adtak el az adott időszakban\n");

            Console.WriteLine($"6. feladat - A legdrágább autó");
            var LegdragabbAuto = cars.Max(x => x.Ar);
            var LegdragabbAutoForint = Math.Round(LegdragabbAuto * 248.02);
            foreach (var item in cars)
            {
                if (item.Ar == LegdragabbAuto)
                {
                    Console.WriteLine($"{item}\n" +
                        $"\tÁra (HUF): {item.Forint}");
                    //Console.WriteLine(
                    //    $"{item.Azonosito}.autó\n" +
                    //    $"\tGyártó - modell {item.Gyarto.GyartoNev} - {item.Modell}\n" +
                    //    $"\tFogyasztás: {item.Average} l/100km\n" +
                    //    $"\tKillométer állása: {item.KilometeroraAllas} km\n" +
                    //    $"\tVáltó típusa: {item.Valto.ValtoNev}\n" +
                    //    $"\tÁra (CAD): {item.Ar}\n" +
                    //    $"\tÁra (HUF): {LegdragabbAutoForint}\n");
                }
            }






            var formula1 = cars.Where(x => x.Gyarto.GyartoNev == "Aston Martin" || x.Gyarto.GyartoNev == "Ferrari");
            using StreamWriter sw = new StreamWriter(@"..\..\..\SRC\forma-1.txt", false, Encoding.UTF8);

            foreach (var item in formula1)
            {
                sw.WriteLine($"{item.Azonosito};{item.Gyarto.GyartoNev};{item.Modell};{item.Evjarat};{item.KilometeroraAllas}");
            }

            Console.WriteLine($"7.feladat - Adatok fájlba írása");





        }
    }
}
