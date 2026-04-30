using Newtonsoft.Json;

namespace Fatbeans.MCP.Client.Features.InterceptFeature
{
    public class InterceptRuleResult
    {
        [JsonProperty("ruleId")]
        public string RuleId { get; set; }

        [JsonProperty("ruleName")]
        public string RuleName { get; set; }

        [JsonProperty("isEnable")]
        public bool IsEnable { get; set; }

        [JsonProperty("interceptExpression")]
        public string InterceptExpression { get; set; }

        [JsonProperty("interceptExpressionCn")]
        public string InterceptExpressionCn { get; set; }

        [JsonProperty("passExpression")]
        public string PassExpression { get; set; }

        [JsonProperty("passExpressionCn")]
        public string PassExpressionCn { get; set; }
    }
}
