using Newtonsoft.Json;

namespace Fatbeans.MCP.Client.Features.SystemFeature
{
    public sealed class SystemLogsResult
    {
        [JsonProperty("requestedLines")]
        public int RequestedLines { get; set; }

        [JsonProperty("totalLines")]
        public int TotalLines { get; set; }

        [JsonProperty("returnedLines")]
        public int ReturnedLines { get; set; }

        [JsonProperty("lines")]
        public string[] Lines { get; set; }

        [JsonProperty("content")]
        public string Content { get; set; }
    }
}
