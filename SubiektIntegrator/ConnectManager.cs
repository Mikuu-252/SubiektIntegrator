using InsERT;
using System;
using System.Runtime.InteropServices;

namespace SubiektIntegrator.Configuration
{
    public class Config
    {
        public string Server { get; set; } = @"localhost\SQLEXPRESS";
        public string Database { get; set; } = "BAZA_DANYCH";
        public string SqlUser { get; set; } = "sa";
        public string SqlPassword { get; set; } = "";
        public string Operator { get; set; } = "Szef";
        public string OperatorPassword { get; set; } = "";
        public string ApiBaseUrl { get; set; } = "http://localhost:8080/api";
        public int SyncTimeout { get; set; } = 60 * 60 * 24;
        public int BatchSize { get; set; } = 500;
        public int ListenPort { get; set; } = 5000;
        public string SyncApiKey { get; set; } = "";

        /// <summary>
        /// Tworzy konfigurację pobierając zmienne środowiskowe
        /// </summary>
        public static Config LoadFromEnv()
        {
            return new Config
            {
                Server = Environment.GetEnvironmentVariable("SUBIEKT_SERVER") ?? @"localhost\SQLEXPRESS",
                Database = Environment.GetEnvironmentVariable("SUBIEKT_DATABASE") ?? "BAZA_DANYCH",
                SqlUser = Environment.GetEnvironmentVariable("SUBIEKT_SQL_USER") ?? "sa",
                SqlPassword = Environment.GetEnvironmentVariable("SUBIEKT_SQL_PASSWORD") ?? "",
                Operator = Environment.GetEnvironmentVariable("SUBIEKT_OPERATOR") ?? "Szef",
                OperatorPassword = Environment.GetEnvironmentVariable("SUBIEKT_OPERATOR_PASSWORD") ?? "",
                ApiBaseUrl = Environment.GetEnvironmentVariable("API_BASE_URL") ?? "http://localhost:8080/api",
                SyncTimeout = int.TryParse(Environment.GetEnvironmentVariable("SYNC_TIMEOUT"), out int timeout) ? timeout : 60 * 60 * 24,
                BatchSize = int.TryParse(Environment.GetEnvironmentVariable("BATCH_SIZE"), out int batchSize) ? batchSize : 500,
                ListenPort = int.TryParse(Environment.GetEnvironmentVariable("LISTEN_PORT"), out int listenPort) ? listenPort : 5000,
                SyncApiKey = Environment.GetEnvironmentVariable("SYNC_API_KEY") ?? "",
            };
        }
    }

    public class ConnectManager : IDisposable
    {
        private GT _gt;
        private Subiekt _subiekt;
        private Dodatki _Dodatki = new Dodatki();

        /// <summary>
        /// Instancja Subiekta GT udostępniana po pomyślnym połączeniu.
        /// </summary>
        public Subiekt Subiekt => _subiekt;

        /// <summary>
        /// Inicjalizuje połączenie ze Sferą GT na podstawie podanej konfiguracji.
        /// </summary>
        public bool Connect(Config config)
        {
            try
            {
                // Obiekt Sfery
                _gt = new GT();
                _gt.Produkt = ProduktEnum.gtaProduktSubiekt;
                _gt.Serwer = config.Server;
                _gt.Baza = config.Database;
                _gt.Autentykacja = AutentykacjaEnum.gtaAutentykacjaMieszana;
                _gt.Uzytkownik = config.SqlUser;
                _gt.UzytkownikHaslo = _Dodatki.Szyfruj(config.SqlPassword);
                _gt.Operator = config.Operator;
                _gt.OperatorHaslo = _Dodatki.Szyfruj(config.OperatorPassword);


                // Nawiązywanie połączenia
                _subiekt = (Subiekt)_gt.Uruchom(
                    (int)UruchomEnum.gtaUruchom
                );

                return _subiekt != null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"FAIL: Nie udało się połączyć: {ex.Message}");
                Cleanup();
                return false;
            }
        }

        public void Dispose()
        {
            Cleanup();
        }

        //Zamykanie połączenia i zwalnianie COM
        private void Cleanup()
        {
            if (_subiekt != null)
            {
                try
                {
                    _subiekt.Zakoncz();
                }
                catch
                {

                }
                finally
                {
                    Marshal.ReleaseComObject(_subiekt);
                    _subiekt = null;
                }
            }

            if (_gt != null)
            {
                Marshal.ReleaseComObject(_gt);
                _gt = null;
            }

            // Czyszczenie garbage collectora
            GC.Collect();
            GC.WaitForPendingFinalizers();
        }
    }
}