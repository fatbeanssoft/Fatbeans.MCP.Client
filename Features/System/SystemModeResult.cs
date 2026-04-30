using System.Collections.Generic;
using Newtonsoft.Json;

namespace Fatbeans.MCP.Client.Features.SystemFeature
{
    public sealed class SystemModeResult
    {
        [JsonProperty("runMode")]
        public string RunMode { get; set; }

        [JsonProperty("driverType")]
        public string DriverType { get; set; }

        [JsonProperty("isCapturing")]
        public bool IsCapturing { get; set; }

        [JsonProperty("isUseTargetProcessNames")]
        public bool IsUseTargetProcessNames { get; set; }

        [JsonProperty("targetProcessNames")]
        public List<string> TargetProcessNames { get; set; }
    }
}
