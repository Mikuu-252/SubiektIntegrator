using SubiektIntegrator.Configuration;
using System;
using System.Threading.Tasks;

namespace SubiektIntegrator
{
    internal class Program
    {

        static void Main(string[] args)
        {

            // Ładowanie configuracji z pliku .env
            EnvLoader.Load();
            var config = Config.LoadFromEnv();

            if (config.ApiBaseUrl == null)
            {
                Console.WriteLine("ERROR: Nie znaleziono konfiguracji API. Sprawdź plik .env.");
                return;
            }
            if (config.SyncTimeout == 0)
            {
                Console.WriteLine("ERROR: Nie znaleziono konfiguracji timeoutu. Sprawdź plik .env.");
                return;
            }
            if (config.BatchSize == 0)
            {
                Console.WriteLine("ERROR: Nie znaleziono konfiguracji rozmiaru batcha. Sprawdź plik .env.");
                return;
            }
            if (config.ListenPort == 5000)
            {
                Console.WriteLine("INFO: Brak ustawionego portu w pliku .env. Domyślny port: 5000.");
            }

            if (config.ApiBaseUrl == "http://localhost:8080")
            {
                Console.WriteLine("INFO: Wykryto konfigurację API wskazującą na mock server. Uruchamiam mock server.");
                Task.Run(() => ServerMock.StartAsync());
                System.Threading.Thread.Sleep(500);
            }

            var agentHost = new SyncAgent(config);
            agentHost.Start(listenPort: config.ListenPort);

            Console.WriteLine("\nINFO: Agent działa w tle. Wciśnij [Enter], aby zamknąć aplikację.");
            Console.ReadKey();

            agentHost.Stop();
            Console.WriteLine("\nPołączenie zamknięte.");
        }
    }
}