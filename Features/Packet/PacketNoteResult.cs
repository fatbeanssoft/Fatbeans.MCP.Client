using Newtonsoft.Json;

namespace Fatbeans.MCP.Client.Features.PacketFeature
{
    public class PacketNoteResult
    {
        [JsonProperty("startOffset")]
        public int StartOffset { get; set; }

        [JsonProperty("endOffset")]
        public int EndOffset { get; set; }

        [JsonProperty("memo")]
        public string Memo { get; set; }
    }
}
