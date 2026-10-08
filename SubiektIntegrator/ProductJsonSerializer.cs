using System.Collections.Generic;
using System.Text.Json;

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
    }
}
