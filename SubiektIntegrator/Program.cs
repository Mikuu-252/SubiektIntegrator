using InsERT;
using SubiektIntegrator.Configuration;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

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

            Console.WriteLine("INFO: Uruchomienie mock servera.");
            Task.Run(() => ServerMock.StartAsync());

            Console.WriteLine("INFO: Łączenie z Subiektem.");

            // Nawiązywanie połączenia z Subiekt
            using (var sfera = new ConnectManager())
            {
                if (sfera.Connect(config))
                {
                    Console.WriteLine("SUCCESS: Połączono z Subiektem.");
                    Console.WriteLine($"INFO: Nazwa podmiotu: {sfera.Subiekt.PodmiotNazwa}");

                    int aktualnyMagazynId = Convert.ToInt32(sfera.Subiekt.MagazynId);

                    Console.WriteLine($"INFO: Aktualny magazyn ID: {aktualnyMagazynId}");


                    var productRepo = new ProductRepository(config);

                    using (Benchmark.Start("Pobieranie towarów z Subiekta GT"))
                    {
                        var apiClient = new ApiClient(new HttpClient { BaseAddress = new Uri("http://localhost:8080/") });
                        var syncService = new SynchronizationService(productRepo, apiClient);

                        syncService.SynchronizeAsync().GetAwaiter().GetResult();
                    }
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