using SubiektIntegrator.Dto;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;

namespace SubiektIntegrator
{
    internal static class ProductJsonSerializer
    {
        private static readonly JsonSerializerOptions Options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = true,
        };

        /// <summary>
        /// Serializuje pojedynczy produkt do formatu JSON.
        /// </summary>
        public static string ToJson(this ProductDto product)
        {
            return JsonSerializer.Serialize(product, Options);
        }

        /// <summary>
        /// Serializuje listę produktów do formatu JSON.
        /// </summary>
        public static string ToJson(this IEnumerable<ProductDto> products)
        {
            return JsonSerializer.Serialize(products, Options);
        }

        /// <summary>
        /// Serializuje słownik haszy do formatu JSON.
        /// </summary>
        public static string ToJson(this Dictionary<int, string> hashes)
        {
            return JsonSerializer.Serialize(hashes, Options);
        }

        /// <summary>
        /// Deserializuje odpowiedź ze strumienia HTTP na wskazany typ.
        /// </summary>
        public static async Task<T> FromJsonAsync<T>(this Stream stream)
        {
            return await JsonSerializer.DeserializeAsync<T>(stream, Options);
        }

        /// <summary>
        /// Serializuje obiekt żądania DeltaCheck do formatu JSON.
        /// </summary>
        public static string ToJson(this DeltaCheckRequestDto request)
        {
            return JsonSerializer.Serialize(request, Options);
        }
    }
}
