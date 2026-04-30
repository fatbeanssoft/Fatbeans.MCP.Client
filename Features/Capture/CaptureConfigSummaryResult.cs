using Newtonsoft.Json;

namespace Fatbeans.MCP.Client.Features.CaptureFeature
{
    public class CaptureConfigSummaryResult
    {
        [JsonProperty("configId")]
        public string ConfigId { get; set; }

        [JsonProperty("configName")]
        public string ConfigName { get; set; }

        [JsonProperty("isSelected")]
        public bool IsSelected { get; set; }

        [JsonProperty("rangeType")]
        public string RangeType { get; set; }

        [JsonProperty("rangeTypeValue")]
        public int RangeTypeValue { get; set; }

        [JsonProperty("expression")]
        public string Expression { get; set; }

        [JsonProperty("captureExpression")]
        public string CaptureExpression { get; set; }

        [JsonProperty("tcp")]
        public bool Tcp { get; set; }

        [JsonProperty("udp")]
        public bool Udp { get; set; }

        [JsonProperty("ipv6")]
        public bool Ipv6 { get; set; }

        [JsonProperty("icmp")]
        public bool Icmp { get; set; }

        [JsonProperty("webSocket")]
        public bool WebSocket { get; set; }

        [JsonProperty("http")]
        public bool Http { get; set; }
    }
}
