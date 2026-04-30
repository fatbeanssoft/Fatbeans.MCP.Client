using Newtonsoft.Json;

namespace Fatbeans.MCP.Client.Features.PacketFeature
{
    public class PacketMemoItemResult
    {
        [JsonProperty("guid")]
        public string Guid { get; set; }

        [JsonProperty("sortId")]
        public int SortId { get; set; }

        [JsonProperty("memo")]
        public string Memo { get; set; }
    }
}
