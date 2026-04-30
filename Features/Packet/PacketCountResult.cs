using Newtonsoft.Json;

namespace Fatbeans.MCP.Client.Features.PacketFeature
{
    public class PacketCountResult
    {
        [JsonProperty("capturedCount")]
        public int CapturedCount { get; set; }

        [JsonProperty("displayedCount")]
        public int DisplayedCount { get; set; }

        [JsonProperty("interceptedCount")]
        public int InterceptedCount { get; set; }

        [JsonProperty("modifiedCount")]
        public int ModifiedCount { get; set; }

        [JsonProperty("sentCount")]
        public int SentCount { get; set; }

        [JsonProperty("redirectedCount")]
        public int RedirectedCount { get; set; }
    }
}
