using Newtonsoft.Json;

namespace Fatbeans.MCP.Client.Features.PacketFeature
{
    public class PacketNoteEditResult
    {
        [JsonProperty("operation")]
        public string Operation { get; set; }

        [JsonProperty("guid")]
        public string Guid { get; set; }

        [JsonProperty("sortId")]
        public int SortId { get; set; }

        [JsonProperty("protocol")]
        public string Protocol { get; set; }

        [JsonProperty("note")]
        public PacketNoteResult Note { get; set; }

        [JsonProperty("remainingCount")]
        public int RemainingCount { get; set; }
    }
}
