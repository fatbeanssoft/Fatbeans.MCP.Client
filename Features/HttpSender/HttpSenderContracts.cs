using Newtonsoft.Json;
using System.Collections.Generic;

namespace Fatbeans.MCP.Client.Features.HttpSenderFeature
{
    internal static class HttpSenderMethodNames
    {
        internal const string SchemeList = "http_sender.scheme.list";
        internal const string SchemeCreate = "http_sender.scheme.create";
        internal const string SchemeDelete = "http_sender.scheme.delete";
        internal const string SchemeRename = "http_sender.scheme.rename";
        internal const string SchemeClone = "http_sender.scheme.clone";
        internal const string PacketList = "http_sender.packet.list";
        internal const string PacketAdd = "http_sender.packet.add";
        internal const string PacketUpdate = "http_sender.packet.update";
        internal const string PacketDelete = "http_sender.packet.delete";
        internal const string PacketClone = "http_sender.packet.clone";
        internal const string Start = "http_sender.start";
        internal const string Stop = "http_sender.stop";
        internal const string Status = "http_sender.status";
    }

    public sealed class HttpSenderSchemeResult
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

    public sealed class HttpSenderSchemeListResult
    {
        [JsonProperty("totalCount")]
        public int TotalCount { get; set; }
        [JsonProperty("items")]
        public List<HttpSenderSchemeResult> Items { get; set; }
    }

    public sealed class HttpSenderPacketResult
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
        [JsonProperty("requestMethod")]
        public string RequestMethod { get; set; }
        [JsonProperty("url")]
        public string Url { get; set; }
        [JsonProperty("protocol")]
        public string Protocol { get; set; }
        [JsonProperty("loops")]
        public int Loops { get; set; }
        [JsonProperty("bodyByteLength")]
        public int BodyByteLength { get; set; }
        [JsonProperty("summary")]
        public string Summary { get; set; }
        [JsonProperty("packetJson")]
        public string PacketJson { get; set; }
    }

    public sealed class HttpSenderPacketListResult
    {
        [JsonProperty("schemeId")]
        public string SchemeId { get; set; }
        [JsonProperty("totalCount")]
        public int TotalCount { get; set; }
        [JsonProperty("selectedCount")]
        public int SelectedCount { get; set; }
        [JsonProperty("items")]
        public List<HttpSenderPacketResult> Items { get; set; }
    }

    public sealed class HttpSenderActionResult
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

    public sealed class HttpSenderStatusResult
    {
        [JsonProperty("isCapturing")]
        public bool IsCapturing { get; set; }
        [JsonProperty("isSending")]
        public bool IsSending { get; set; }
        [JsonProperty("schemeId")]
        public string SchemeId { get; set; }
        [JsonProperty("schemeName")]
        public string SchemeName { get; set; }
        [JsonProperty("selectedPacketCount")]
        public int SelectedPacketCount { get; set; }
        [JsonProperty("message")]
        public string Message { get; set; }
    }
}
