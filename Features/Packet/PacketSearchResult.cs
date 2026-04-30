using Newtonsoft.Json;

namespace Fatbeans.MCP.Client.Features.PacketFeature
{
    public class PacketSearchResult : PacketSummaryResult
    {
        [JsonProperty("matchedIndex")]
        public int MatchedIndex { get; set; }

        [JsonProperty("startIndex")]
        public int StartIndex { get; set; }

        [JsonProperty("wrapped")]
        public bool Wrapped { get; set; }

        [JsonProperty("searchType")]
        public string SearchType { get; set; }

        [JsonProperty("searchValue")]
        public string SearchValue { get; set; }

        [JsonProperty("isMatchWord")]
        public bool IsMatchWord { get; set; }

        [JsonProperty("isCaseSensitive")]
        public bool IsCaseSensitive { get; set; }
    }
}
