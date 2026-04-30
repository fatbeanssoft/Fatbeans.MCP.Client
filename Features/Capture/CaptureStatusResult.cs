using System.Collections.Generic;
using Newtonsoft.Json;

namespace Fatbeans.MCP.Client.Features.CaptureFeature
{
    public sealed class CaptureStatusResult
    {
        [JsonProperty("isCapturing")]
        public bool IsCapturing { get; set; }

        [JsonProperty("isPaused")]
        public bool IsPaused { get; set; }

        [JsonProperty("isTrafficEnabled")]
        public bool IsTrafficEnabled { get; set; }

        [JsonProperty("runMode")]
        public string RunMode { get; set; }

        [JsonProperty("driverType")]
        public string DriverType { get; set; }

        [JsonProperty("currentConfigId")]
        public string CurrentConfigId { get; set; }

        [JsonProperty("currentConfigName")]
        public string CurrentConfigName { get; set; }

        [JsonProperty("currentCaptureExpression")]
        public string CurrentCaptureExpression { get; set; }

        [JsonProperty("targetMode")]
        public string TargetMode { get; set; }

        [JsonProperty("targetDisplayText")]
        public string TargetDisplayText { get; set; }

        [JsonProperty("targetProcessIds")]
        public List<int> TargetProcessIds { get; set; }

        [JsonProperty("targetProcessNames")]
        public List<string> TargetProcessNames { get; set; }

        [JsonProperty("packetCount")]
        public int PacketCount { get; set; }

        [JsonProperty("packetGroupCount")]
        public int PacketGroupCount { get; set; }

        [JsonProperty("maxPacketLimit")]
        public int MaxPacketLimit { get; set; }
    }
}
