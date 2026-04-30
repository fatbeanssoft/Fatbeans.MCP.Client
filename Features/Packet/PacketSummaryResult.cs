using Newtonsoft.Json;
using System;

namespace Fatbeans.MCP.Client.Features.PacketFeature
{
    public class PacketSummaryResult
    {
        [JsonProperty("guid")]
        public string Guid { get; set; }

        [JsonProperty("sortId")]
        public int SortId { get; set; }

        [JsonProperty("protocol")]
        public string Protocol { get; set; }

        [JsonProperty("direct")]
        public string Direct { get; set; }

        [JsonProperty("srcIP")]
        public string SrcIP { get; set; }

        [JsonProperty("srcPort")]
        public int SrcPort { get; set; }

        [JsonProperty("dstIP")]
        public string DstIP { get; set; }

        [JsonProperty("dstPort")]
        public int DstPort { get; set; }

        [JsonProperty("pid")]
        public int PID { get; set; }

        [JsonProperty("processName")]
        public string ProcessName { get; set; }

        [JsonProperty("captureTime")]
        public DateTime CaptureTime { get; set; }

        [JsonProperty("captureTimestamp")]
        public long CaptureTimestamp { get; set; }

        [JsonProperty("dataLength")]
        public int DataLength { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("memo")]
        public string Memo { get; set; }

        [JsonProperty("url")]
        public string Url { get; set; }

        [JsonProperty("isLoopback")]
        public bool IsLoopback { get; set; }

        [JsonProperty("colorFlag")]
        public int ColorFlag { get; set; }
    }
}
