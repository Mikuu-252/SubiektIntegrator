using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SubiektIntegrator
{
    internal class SynchronizationService
    {
        private readonly ProductRepository Repository;
        private readonly ApiClient ApiClient;
        private readonly int BatchSize;

        public SynchronizationService(ProductRepository repository, ApiClient apiClient, int batchSize)
        {
            Repository = repository ?? throw new ArgumentNullException(nameof(repository));
            ApiClient = apiClient ?? throw new ArgumentNullException(nameof(apiClient));
            BatchSize = batchSize > 0 ? batchSize : throw new ArgumentOutOfRangeException(nameof(batchSize), "Batch size must be greater than zero.");
        }

        /// <summary>
        /// Metoda realizująca proces synchronizacji.
        /// </summary>
        public async Task SynchronizeAsync()
        {
            Console.WriteLine("SYNC: Rozpoczynanie synchronizacji.");

            // Pobranie haszy
            var localHashes = Repository.GetAllProductHashes();
            Console.WriteLine($"SYNC: Pobrano hasze z Subiekta dla {localHashes.Count} produktów.");

            // Wysłanie haszy do klienta i uzyskanie listy ID do aktualizacji
            var changedIds = await ApiClient.CheckDeltasAsync(localHashes);
            Console.WriteLine($"SYNC: Weryfikacja zakończona.");

            if (changedIds.Count == 0)
            {
                Console.WriteLine("SYNC: Wszystkie dane są aktualne. Brak zmian.");
                return;
            } else Console.WriteLine($"SYNC: Do zsynchronizowania: {changedIds.Count} produktów.");


            int batchNumber = 1;
            for (int i = 0; i < changedIds.Count; i += BatchSize)
            {
                var batchIds = changedIds.Skip(i).Take(BatchSize).ToList();

                Console.WriteLine($"SYNC: Przetwarzanie paczki {batchNumber}: pobieranie {batchIds.Count} produktów z SQL.");

                var productsBatch = Repository.GetProductsByIds(batchIds);
                await ApiClient.SendBatchAsync(productsBatch);

                batchNumber++;
            }

            Console.WriteLine("SYNC: Synchronizacja zakończona.");
        }
    }
}
