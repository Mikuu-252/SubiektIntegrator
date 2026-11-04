using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace SubiektIntegrator.Dto
{
    internal class DeltaCheckResponseDto
    {
        [JsonPropertyName("outdatedIds")]
        public List<int> OutdatedIds { get; set; }
    }
}
