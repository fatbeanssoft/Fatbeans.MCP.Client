using Newtonsoft.Json;
using System.Collections.Generic;

namespace Fatbeans.MCP.Client.Features.SenderFeature
{
    internal static class SenderMethodNames
    {
        internal const string SchemeList = "sender.scheme.list";
        internal const string SchemeCreate = "sender.scheme.create";
        internal const string SchemeDelete = "sender.scheme.delete";
        internal const string SchemeRename = "sender.scheme.rename";
        internal const string SchemeClone = "sender.scheme.clone";
        internal const string PacketList = "sender.packet.list";
        internal const string PacketAdd = "sender.packet.add";
        internal const string PacketUpdate = "sender.packet.update";
        internal const string PacketDelete = "sender.packet.delete";
        internal const string PacketClone = "sender.packet.clone";
        internal const string PacketAddFromPacket = "sender.packet.add_from_packet";
        internal const string Start = "sender.start";
        internal const string Stop = "sender.stop";
        internal const string Status = "sender.status";
        internal const string TargetTcpList = "sender.target.tcp.list";
        internal const string TargetTcpClear = "sender.target.tcp.clear";
        internal const string TargetUdpSet = "sender.target.udp.set";
        internal const string TargetWebSocketList = "sender.target.websocket.list";
        internal const string TargetWebSocketClear = "sender.target.websocket.clear";
    }

    public sealed class SenderSchemeResult
    {
        [JsonProperty("schemeId")]
        public string SchemeId { get; set; }
        [JsonProperty("schemeName")]
        public string SchemeName { get; set; }
        [JsonProperty("loopMode")]
        public string LoopMode { get; set; }
        [JsonProperty("sendNumber")]
        public int SendNumber { get; set; }
        [JsonProperty("sendIntervalMin")]
        public int SendIntervalMin { get; set; }
        [JsonProperty("sendIntervalMax")]
        public int SendIntervalMax { get; set; }
        [JsonProperty("packetCount")]
        public int PacketCount { get; set; }
        [JsonProperty("selectedPacketCount")]
        public int SelectedPacketCount { get; set; }
        [JsonProperty("summary")]
        public string Summary { get; set; }
        [JsonProperty("schemeJson")]
        public string SchemeJson { get; set; }
    }

    public sealed class SenderSchemeListResult
    {
        [JsonProperty("totalCount")]
        public int TotalCount { get; set; }
        [JsonProperty("items")]
        public List<SenderSchemeResult> Items { get; set; }
    }

    public sealed class SenderPacketResult
    {
        [JsonProperty("schemeId")]
        public string SchemeId { get; set; }
        [JsonProperty("packetId")]
        public string PacketId { get; set; }
        [JsonProperty("sortId")]
        public int SortId { get; set; }
        [JsonProperty("isSelect")]
        public bool IsSelect { get; set; }
        [JsonProperty("memo")]
        public string Memo { get; set; }
        [JsonProperty("isHex")]
        public bool IsHex { get; set; }
        [JsonProperty("data")]
        public string Data { get; set; }
        [JsonProperty("loops")]
        public int Loops { get; set; }
        [JsonProperty("dataByteLength")]
        public int DataByteLength { get; set; }
        [JsonProperty("advStepRuleCount")]
        public int AdvStepRuleCount { get; set; }
        [JsonProperty("summary")]
        public string Summary { get; set; }
        [JsonProperty("packetJson")]
        public string PacketJson { get; set; }
    }

    public sealed class SenderPacketListResult
    {
        [JsonProperty("schemeId")]
        public string SchemeId { get; set; }
        [JsonProperty("totalCount")]
        public int TotalCount { get; set; }
        [JsonProperty("selectedCount")]
        public int SelectedCount { get; set; }
        [JsonProperty("items")]
        public List<SenderPacketResult> Items { get; set; }
    }

    public sealed class SenderActionResult
    {
        [JsonProperty("operation")]
        public string Operation { get; set; }
        [JsonProperty("affectedCount")]
        public int AffectedCount { get; set; }
        [JsonProperty("schemeId")]
        public string SchemeId { get; set; }
        [JsonProperty("schemeName")]
        public string SchemeName { get; set; }
        [JsonProperty("packetId")]
        public string PacketId { get; set; }
        [JsonProperty("message")]
        public string Message { get; set; }
    }

    public sealed class SenderTargetResult
    {
        [JsonProperty("protocol")]
        public string Protocol { get; set; }
        [JsonProperty("targetKey")]
        public string TargetKey { get; set; }
        [JsonProperty("srcIP")]
        public string SrcIP { get; set; }
        [JsonProperty("srcPort")]
        public int SrcPort { get; set; }
        [JsonProperty("dstIP")]
        public string DstIP { get; set; }
        [JsonProperty("dstPort")]
        public int DstPort { get; set; }
        [JsonProperty("url")]
        public string Url { get; set; }
        [JsonProperty("sendTarget")]
        public int SendTarget { get; set; }
        [JsonProperty("displayText")]
        public string DisplayText { get; set; }
    }

    public sealed class SenderTargetListResult
    {
        [JsonProperty("protocol")]
        public string Protocol { get; set; }
        [JsonProperty("totalCount")]
        public int TotalCount { get; set; }
        [JsonProperty("items")]
        public List<SenderTargetResult> Items { get; set; }
    }

    public sealed class SenderStatusResult
    {
        [JsonProperty("isCapturing")]
        public bool IsCapturing { get; set; }
        [JsonProperty("isSending")]
        public bool IsSending { get; set; }
        [JsonProperty("protocol")]
        public string Protocol { get; set; }
        [JsonProperty("schemeId")]
        public string SchemeId { get; set; }
        [JsonProperty("schemeName")]
        public string SchemeName { get; set; }
        [JsonProperty("target")]
        public SenderTargetResult Target { get; set; }
        [JsonProperty("selectedPacketCount")]
        public int SelectedPacketCount { get; set; }
        [JsonProperty("message")]
        public string Message { get; set; }
    }
}
