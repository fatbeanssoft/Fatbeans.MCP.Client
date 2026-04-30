using Newtonsoft.Json;
using System.Collections.Generic;

namespace Fatbeans.MCP.Client.Features.PacketFeature
{
    public class PacketActionResult
    {
        [JsonProperty("operation")]
        public string Operation { get; set; }

        [JsonProperty("requestedCount")]
        public int RequestedCount { get; set; }

        [JsonProperty("successCount")]
        public int SuccessCount { get; set; }

        [JsonProperty("items")]
        public List<PacketSummaryResult> Items { get; set; }
    }
}
