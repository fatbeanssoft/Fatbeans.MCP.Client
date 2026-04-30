using Newtonsoft.Json;
using System.Collections.Generic;

namespace Fatbeans.MCP.Client.Features.PacketFeature
{
    public class PacketMemoGetResult
    {
        [JsonProperty("returnedCount")]
        public int ReturnedCount { get; set; }

        [JsonProperty("items")]
        public List<PacketMemoItemResult> Items { get; set; }
    }
}
