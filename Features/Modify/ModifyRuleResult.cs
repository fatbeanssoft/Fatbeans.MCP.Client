using Newtonsoft.Json;
using System.Collections.Generic;

namespace Fatbeans.MCP.Client.Features.ModifyFeature
{
    public sealed class ModifyRuleResult
    {
        [JsonProperty("ruleId")]
        public string RuleId { get; set; }

        [JsonProperty("ruleName")]
        public string RuleName { get; set; }

        [JsonProperty("sortId")]
        public int SortId { get; set; }

        [JsonProperty("isEnable")]
        public bool IsEnable { get; set; }

        [JsonProperty("ruleProtocal")]
        public string RuleProtocal { get; set; }

        [JsonProperty("ruleType")]
        public string RuleType { get; set; }

        [JsonProperty("replaceNumber")]
        public int ReplaceNumber { get; set; }

        [JsonProperty("currReplaceNumber")]
        public int CurrReplaceNumber { get; set; }

        [JsonProperty("expression")]
        public string Expression { get; set; }

        [JsonProperty("expressionCn")]
        public string ExpressionCn { get; set; }

        [JsonProperty("summary")]
        public string Summary { get; set; }

        [JsonProperty("searchType")]
        public string SearchType { get; set; }

        [JsonProperty("replaceType")]
        public string ReplaceType { get; set; }

        [JsonProperty("searchContent")]
        public string SearchContent { get; set; }

        [JsonProperty("replaceContent")]
        public string ReplaceContent { get; set; }

        [JsonProperty("requestReplaceType")]
        public string RequestReplaceType { get; set; }

        [JsonProperty("responseReplaceType")]
        public string ResponseReplaceType { get; set; }

        [JsonProperty("urlQueryReplaces")]
        public Dictionary<string, string> UrlQueryReplaces { get; set; }

        [JsonProperty("requestHeadReplaces")]
        public Dictionary<string, string> RequestHeadReplaces { get; set; }

        [JsonProperty("responseHeadReplaces")]
        public Dictionary<string, string> ResponseHeadReplaces { get; set; }

        [JsonProperty("ruleJson")]
        public string RuleJson { get; set; }
    }
}
