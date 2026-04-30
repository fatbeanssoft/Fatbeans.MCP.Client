using Newtonsoft.Json;
using System.Collections.Generic;

namespace Fatbeans.MCP.Client.Features.PacketFeature
{
    public class PacketListResult
    {
        [JsonProperty("pageIndex")]
        public int PageIndex { get; set; }

        [JsonProperty("pageSize")]
        public int PageSize { get; set; }

        [JsonProperty("totalCount")]
        public int TotalCount { get; set; }

        [JsonProperty("returnedCount")]
        public int ReturnedCount { get; set; }

        [JsonProperty("items")]
        public List<PacketSummaryResult> Items { get; set; }
    }
}
