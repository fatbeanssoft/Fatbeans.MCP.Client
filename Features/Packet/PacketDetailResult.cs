using Newtonsoft.Json;

namespace Fatbeans.MCP.Client.Features.PacketFeature
{
    public class PacketDetailResult : PacketSummaryResult
    {
        [JsonProperty("identification")]
        public ushort Identification { get; set; }

        [JsonProperty("fragmentOffset")]
        public ushort FragmentOffset { get; set; }

        [JsonProperty("seqNum")]
        public uint SeqNum { get; set; }

        [JsonProperty("ackNum")]
        public uint AckNum { get; set; }

        [JsonProperty("ttl")]
        public byte TTL { get; set; }

        [JsonProperty("typeOfService")]
        public byte TypeOfService { get; set; }

        [JsonProperty("moreFragments")]
        public bool MoreFragments { get; set; }

        [JsonProperty("dontFragments")]
        public bool DontFragments { get; set; }

        [JsonProperty("orgDataLength")]
        public int OrgDataLength { get; set; }

        [JsonProperty("data")]
        public byte[] Data { get; set; }

        [JsonProperty("hexData")]
        public string HexData { get; set; }

        [JsonProperty("textData")]
        public string TextData { get; set; }

        [JsonProperty("httpRequest")]
        public PacketHttpRequestResult HttpRequest { get; set; }

        [JsonProperty("httpResponse")]
        public PacketHttpResponseResult HttpResponse { get; set; }

        [JsonProperty("resolvedBy")]
        public string ResolvedBy { get; set; }

        [JsonProperty("requestedGuid")]
        public string RequestedGuid { get; set; }

        [JsonProperty("requestedIndex")]
        public int? RequestedIndex { get; set; }
    }
}
