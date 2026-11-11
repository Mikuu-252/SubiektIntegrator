using SubiektIntegrator.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace SubiektIntegrator
{
    internal class ApiClient
    {
        private readonly HttpClient HttpClient;

        public ApiClient(HttpClient httpClient, string apiKey)
        {
            HttpClient = httpClient;

            if (!string.IsNullOrEmpty(apiKey) && !HttpClient.DefaultRequestHeaders.Contains("X-API-KEY"))
            {
                HttpClient.DefaultRequestHeaders.Add("X-API-KEY", apiKey);
            }
        }

        /// <summary>
        /// Wysyła słownik wszystkich haszy z Subiekta do klienta i odbiera listę ID do aktualizacji.
        /// </summary>
        public async Task<List<int>> CheckDeltasAsync(Dictionary<int, string> localHashes)
        {
            try
            {
                var requestDto = new DeltaCheckRequestDto
                {
                    Products = localHashes.Select(h => new ProductHashDto
                    {
                        SubiektId = h.Key,
                        Checksum = h.Value
                    }).ToList()
                };

                // Wysłanie POST z haszami w formacie JSON
                string jsonContent = requestDto.ToJson();
                var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                // Odbiór listy ID zwróconej przez klienta
                var response = await HttpClient.PostAsync("api/sync/products/check-deltas", content);

                string rawJsonResponse = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"FAIL: Backend zwrócił błąd: {(int)response.StatusCode} ({response.ReasonPhrase})");
                    return new List<int>();
                }

                var responseStream = await response.Content.ReadAsStreamAsync();
                var responseObj = await responseStream.FromJsonAsync<DeltaCheckResponseDto>();

                return responseObj?.OutdatedIds ?? new List<int>();
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"FAIL: Nie udało się połączyć z backendem Api: {ex.Message}");
                return new List<int>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"FAIL: {ex.Message}");
                return new List<int>();
            }
        }

        /// <summary>
        /// Wysyła paczkę danych produktów do klienta.
        /// </summary>
        public async Task SendBatchAsync(List<ProductDto> productsBatch)
        {
            string jsonContent = productsBatch.ToJson();
            var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

            var response = await HttpClient.PostAsync("api/sync/products/sync-batch", content);
            response.EnsureSuccessStatusCode();
        }
    }
}
