using Newtonsoft.Json;
using System.Collections.Generic;

namespace Fatbeans.MCP.Client.Features.PacketFeature
{
    public class PacketNoteListResult
    {
        [JsonProperty("guid")]
        public string Guid { get; set; }

        [JsonProperty("sortId")]
        public int SortId { get; set; }

        [JsonProperty("protocol")]
        public string Protocol { get; set; }

        [JsonProperty("returnedCount")]
        public int ReturnedCount { get; set; }

        [JsonProperty("items")]
        public List<PacketNoteResult> Items { get; set; }
    }
}
