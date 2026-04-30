using Newtonsoft.Json;
using System.Collections.Generic;

namespace Fatbeans.MCP.Client.Features.RedirectFeature
{
    public class RedirectRuleResult
    {
        [JsonProperty("ruleId")]
        public string RuleId { get; set; }

        [JsonProperty("ruleName")]
        public string RuleName { get; set; }

        [JsonProperty("ruleProtocal")]
        public string RuleProtocal { get; set; }

        [JsonProperty("isEnable")]
        public bool IsEnable { get; set; }

        [JsonProperty("orgTarget")]
        public string OrgTarget { get; set; }

        [JsonProperty("orgTargetRegular")]
        public string OrgTargetRegular { get; set; }

        [JsonProperty("redirectTarget")]
        public string RedirectTarget { get; set; }

        [JsonProperty("excludeCount")]
        public int ExcludeCount { get; set; }

        [JsonProperty("excludes")]
        public List<string> Excludes { get; set; }

        [JsonProperty("summary")]
        public string Summary { get; set; }

        [JsonProperty("ruleJson")]
        public string RuleJson { get; set; }
    }

    public class RedirectRuleListResult
    {
        [JsonProperty("totalCount")]
        public int TotalCount { get; set; }

        [JsonProperty("enabledCount")]
        public int EnabledCount { get; set; }

        [JsonProperty("tcpCount")]
        public int TcpCount { get; set; }

        [JsonProperty("httpCount")]
        public int HttpCount { get; set; }

        [JsonProperty("items")]
        public List<RedirectRuleResult> Items { get; set; }
    }

    public class RedirectRuleActionResult
    {
        [JsonProperty("operation")]
        public string Operation { get; set; }

        [JsonProperty("requestedCount")]
        public int RequestedCount { get; set; }

        [JsonProperty("affectedCount")]
        public int AffectedCount { get; set; }

        [JsonProperty("items")]
        public List<RedirectRuleResult> Items { get; set; }
    }
}
