using Newtonsoft.Json;
using System.Collections.Generic;

namespace Fatbeans.MCP.Client.Features.PacketFeature
{
    public class PacketMemoSetResult
    {
        [JsonProperty("updatedCount")]
        public int UpdatedCount { get; set; }

        [JsonProperty("memo")]
        public string Memo { get; set; }

        [JsonProperty("items")]
        public List<PacketMemoItemResult> Items { get; set; }
    }
}
