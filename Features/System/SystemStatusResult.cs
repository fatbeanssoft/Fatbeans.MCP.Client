using System.Collections.Generic;
using Newtonsoft.Json;

namespace Fatbeans.MCP.Client.Features.SystemFeature
{
    public sealed class SystemStatusResult
    {
        [JsonProperty("appENName")]
        public string AppENName { get; set; }

        [JsonProperty("appCNName")]
        public string AppCNName { get; set; }

        [JsonProperty("appShortName")]
        public string AppShortName { get; set; }

        [JsonProperty("appVersion")]
        public string AppVersion { get; set; }

        [JsonProperty("pipeProtocolVersion")]
        public int PipeProtocolVersion { get; set; }

        [JsonProperty("runMode")]
        public string RunMode { get; set; }

        [JsonProperty("driverType")]
        public string DriverType { get; set; }

        [JsonProperty("isCapturing")]
        public bool IsCapturing { get; set; }

        [JsonProperty("isPaused")]
        public bool IsPaused { get; set; }

        [JsonProperty("isTrafficEnabled")]
        public bool IsTrafficEnabled { get; set; }

        [JsonProperty("currentConfigId")]
        public string CurrentConfigId { get; set; }

        [JsonProperty("currentConfigName")]
        public string CurrentConfigName { get; set; }

        [JsonProperty("currentCaptureExpression")]
        public string CurrentCaptureExpression { get; set; }

        [JsonProperty("isUseTargetProcessNames")]
        public bool IsUseTargetProcessNames { get; set; }

        [JsonProperty("targetProcessNames")]
        public List<string> TargetProcessNames { get; set; }

        [JsonProperty("packetCount")]
        public int PacketCount { get; set; }

        [JsonProperty("maxPacketLimit")]
        public int MaxPacketLimit { get; set; }

        [JsonProperty("isApiServerRunning")]
        public bool IsApiServerRunning { get; set; }

        [JsonProperty("apiServerPort")]
        public int ApiServerPort { get; set; }

        [JsonProperty("isWebHookEnabled")]
        public bool IsWebHookEnabled { get; set; }

        [JsonProperty("webHookUrl")]
        public string WebHookUrl { get; set; }

        [JsonProperty("isSocks5ProxyEnabled")]
        public bool IsSocks5ProxyEnabled { get; set; }

        [JsonProperty("socks5ProxyAddress")]
        public string Socks5ProxyAddress { get; set; }

        [JsonProperty("mainFormAvailable")]
        public bool MainFormAvailable { get; set; }
    }
}
