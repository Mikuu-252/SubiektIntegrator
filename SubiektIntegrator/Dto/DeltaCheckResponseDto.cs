using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace SubiektIntegrator.Dto
{
    internal class DeltaCheckResponseDto
    {
        [JsonPropertyName("outdatedIds")]
        public List<int> OutdatedIds { get; set; }
    }
}
