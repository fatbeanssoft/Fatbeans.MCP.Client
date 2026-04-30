using Newtonsoft.Json;

namespace Fatbeans.MCP.Client.Features.ResponserFeature
{
    public class ResponserRuleResult
    {
        [JsonProperty("ruleId")]
        public string RuleId { get; set; }

        [JsonProperty("ruleName")]
        public string RuleName { get; set; }

        [JsonProperty("sortId")]
        public int SortId { get; set; }

        [JsonProperty("isEnable")]
        public bool IsEnable { get; set; }

        [JsonProperty("srcIP")]
        public string SrcIP { get; set; }

        [JsonProperty("srcPort")]
        public int SrcPort { get; set; }

        [JsonProperty("delayTime")]
        public int DelayTime { get; set; }

        [JsonProperty("searchHex")]
        public string SearchHex { get; set; }

        [JsonProperty("responseHex")]
        public string ResponseHex { get; set; }

        [JsonProperty("responseByteLength")]
        public int ResponseByteLength { get; set; }

        [JsonProperty("advStepRuleCount")]
        public int AdvStepRuleCount { get; set; }

        [JsonProperty("summary")]
        public string Summary { get; set; }

        [JsonProperty("ruleJson")]
        public string RuleJson { get; set; }
    }
}
