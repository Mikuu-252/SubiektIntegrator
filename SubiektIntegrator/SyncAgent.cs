using SubiektIntegrator.Configuration;
using System;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace SubiektIntegrator
{
    internal class SyncAgent
    {
        private readonly Config Config;
        private Timer CronTimer;
        private HttpListener HttpListener;
        private bool IsRunning;
        private readonly int IntervalSeconds;
        private bool IsSyncLock = false;

        public SyncAgent(Config config)
        {
            Config = config;
            IntervalSeconds = config.SyncTimeout;
        }

        /// <summary>
        /// Uruchamia harmonogram oraz lokalny serwer nasłuchujący żądań manualnych.
        /// </summary>
        public void Start(int listenPort = 5000)
        {
            IsRunning = true;

            // Konfiguracja harmonogramu
            TimeSpan period = TimeSpan.FromSeconds(IntervalSeconds);
            TimeSpan dueTime = TimeSpan.Zero;

            CronTimer = new Timer(async (state) =>
            {
                if (IsSyncLock)
                {
                    Console.WriteLine($"\nINFO: Synchronizacja już trwa, pomijam ten cykl.");
                    return;
                }

                try
                {
                    Console.WriteLine($"\nINFO: Automatyczny start synchronizacji: {DateTime.Now}");
                    IsSyncLock = true;
                    await ExecuteSyncProcessAsync();
                }
                finally
                {
                    IsSyncLock = false;
                }

            }, null, dueTime, period);

            // Konfiguracja nasłuchu HTTP
            try
            {
                HttpListener = new HttpListener();
                HttpListener.Prefixes.Add($"http://+:{listenPort}/");
                HttpListener.Start();

                // Uruchomienie nasłuchu w osobnym wątku tła
                Task.Run(() => ListenForManualTriggersAsync());

                Console.WriteLine($"SUCCESS: Usługa działa.");
                Console.WriteLine($"INFO: Harmonogram: co {IntervalSeconds} sekund.");
                Console.WriteLine($"INFO: Ręczny endpoint: http://+:{listenPort}/api/sync/products/trigger");
            }
            catch (HttpListenerException ex)
            {
                Console.WriteLine($"FAIL: Nie udało się uruchomić nasłuchu HTTP na porcie {listenPort}. Sprawdź, czy port jest wolny i czy masz uprawnienia. Szczegóły: {ex.Message}");
                Console.WriteLine("HINT: Aby uruchomić nasłuch na porcie < 1024, uruchom aplikację jako administrator lub poleceniem.");
                Console.WriteLine($"HINT: netsh http add urlacl url=http://+:{listenPort}/ user=<User>  ");
                Stop();
            }
        }

        /// <summary>
        /// Główna metoda wykonująca pełny cykl synchronizacji z Subiektem.
        /// </summary>
        [STAThread]
        public async Task ExecuteSyncProcessAsync()
        {

            var completion = new TaskCompletionSource<bool>();
            var staThread = new Thread(() =>
            {
                try
                {
                    using (var sfera = new ConnectManager())
                    {
                        if (sfera.Connect(Config))
                        {
                            int aktualnyMagazynId = Convert.ToInt32(sfera.Subiekt.MagazynId);
                            var productRepo = new ProductRepository(Config);

                            Console.WriteLine("SUCCESS: Połączono z Subiektem.");
                            Console.WriteLine($"INFO: Nazwa podmiotu: {sfera.Subiekt.PodmiotNazwa}");
                            Console.WriteLine($"INFO: Aktualny magazyn ID: {aktualnyMagazynId}");

                            // Adres docelowy  z konfiguracji lub domyślny pod mocka
                            string ApiUrl = Config.ApiBaseUrl;
                            var httpClient = new HttpClient { BaseAddress = new Uri(ApiUrl) };
                            var apiClient = new ApiClient(httpClient, Config.SyncApiKey);

                            var syncService = new SynchronizationService(productRepo, apiClient, Config.BatchSize);

                            using (Benchmark.Start("Cykl synchronizacji"))
                            {
                                syncService.SynchronizeAsync().GetAwaiter().GetResult();
                            }
                        }
                        else
                        {
                            Console.WriteLine("FAIL: Nie udało się połączyć z Subiektem w tym cyklu.");
                        }
                    }

                    completion.TrySetResult(true);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"FAIL: Krytyczny błąd podczas synchronizacji: {ex.Message}");
                    completion.TrySetException(ex);
                }
            });

            staThread.SetApartmentState(ApartmentState.STA);
            staThread.Start();


            await completion.Task.ConfigureAwait(false);

        }

        /// <summary>
        /// Pętla nasłuchująca żądań HTTP od Api.
        /// </summary>
        [STAThread]
        private async Task ListenForManualTriggersAsync()
        {
            while (IsRunning)
            {
                try
                {
                    var context = await HttpListener.GetContextAsync();
                    var request = context.Request;
                    var response = context.Response;

                    if (request.HttpMethod == "POST" && request.Url.AbsolutePath == "/api/sync/products/trigger")
                    {
                        if (IsSyncLock)
                        {
                            Console.WriteLine($"\nINFO: Synchronizacja już trwa, pomijam żądanie ręczne.");
                            string busyString = "{\"status\": \"sync already in progress\"}";
                            byte[] busyBuffer = Encoding.UTF8.GetBytes(busyString);
                            response.ContentType = "application/json";
                            response.ContentLength64 = busyBuffer.Length;
                            await response.OutputStream.WriteAsync(busyBuffer, 0, busyBuffer.Length);
                            response.OutputStream.Close();
                            continue;
                        }

                        Console.WriteLine($"\nINFO: Otrzymano żądanie ręcznego wywołania synchronizacji przez HTTP");

                        // Synchronizacja w tle
                        _ = Task.Run(async () =>
                        {
                            try
                            {
                                IsSyncLock = true;
                                await ExecuteSyncProcessAsync();
                            }
                            finally
                            {
                                IsSyncLock = false;
                            }
                        });

                        string responseString = "{\"status\": \"sync triggered successfully\"}";
                        byte[] buffer = Encoding.UTF8.GetBytes(responseString);
                        response.ContentType = "application/json";
                        response.ContentLength64 = buffer.Length;
                        await response.OutputStream.WriteAsync(buffer, 0, buffer.Length);
                        response.OutputStream.Close();
                    }
                    else
                    {
                        response.StatusCode = (int)HttpStatusCode.NotFound;
                        response.OutputStream.Close();
                    }
                }
                catch (Exception ex)
                {
                    if (IsRunning)
                    {
                        Console.WriteLine($"FAIL: Błąd w obsłudze żądania HTTP: {ex.Message}");
                    }
                }
            }
        }

        public void Stop()
        {
            IsRunning = false;
            try
            {
                CronTimer?.Change(Timeout.Infinite, Timeout.Infinite);
                CronTimer?.Dispose();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"FAIL: Błąd podczas zatrzymywania harmonogramu: {ex.Message}");
            }

            try
            {
                HttpListener?.Stop();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"FAIL: Błąd podczas zatrzymywania nasłuchu HTTP: {ex.Message}");
            }
        }
    }
}
