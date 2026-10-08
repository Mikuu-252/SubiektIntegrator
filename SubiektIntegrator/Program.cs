using InsERT;
using SubiektIntegrator;
using System;

namespace SubiektIntegrator
{
    internal class Program
    {
        [STAThread]
        static void Main(string[] args)
        {

            // Ładowanie configuracji z pliku .env
            EnvLoader.Load();
            var config = Config.LoadFromEnv();

            Console.WriteLine("Łączenie z Subiekt.");

            // Nawiązywanie połączenia z Subiekt
            using (var sfera = new ConnectManager())
            {
                if (sfera.Connect(config))
                {
                    Console.WriteLine("SUCCESS: Połączono z Subiekt.");
                    Console.WriteLine($"Nazwa podmiotu: {sfera.Subiekt.PodmiotNazwa}");
                    Console.WriteLine($"Aktualny magazyn ID: {sfera.Subiekt.MagazynId}");

                    TowaryLista towar = sfera.Subiekt.Towary.Wybierz();
                    towar.Wyswietl();
                }
                else
                {
                    Console.WriteLine("FAIL: Brak połączenia.");
                }
            }

            Console.WriteLine("\nPołączenie zamknięte.");
            Console.ReadKey();
        }
    }
}