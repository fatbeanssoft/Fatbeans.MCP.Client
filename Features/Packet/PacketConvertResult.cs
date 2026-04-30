using Newtonsoft.Json;

namespace Fatbeans.MCP.Client.Features.PacketFeature
{
    public class PacketConvertResult
    {
        [JsonProperty("requestedGuid")]
        public string RequestedGuid { get; set; }

        [JsonProperty("requestedIndex")]
        public int? RequestedIndex { get; set; }

        [JsonProperty("resolvedBy")]
        public string ResolvedBy { get; set; }

        [JsonProperty("format")]
        public string Format { get; set; }

        [JsonProperty("content")]
        public string Content { get; set; }

        [JsonProperty("dataLength")]
        public int DataLength { get; set; }

        [JsonProperty("guid")]
        public string Guid { get; set; }

        [JsonProperty("sortId")]
        public int SortId { get; set; }
    }
}
