using Newtonsoft.Json;
using System.Collections.Generic;

namespace Fatbeans.MCP.Client.Features.ModifyFeature
{
    public class ModifyRuleListResult
    {
        [JsonProperty("totalCount")]
        public int TotalCount { get; set; }

        [JsonProperty("enabledCount")]
        public int EnabledCount { get; set; }

        [JsonProperty("normalRuleCount")]
        public int NormalRuleCount { get; set; }

        [JsonProperty("httpRuleCount")]
        public int HttpRuleCount { get; set; }

        [JsonProperty("items")]
        public List<ModifyRuleResult> Items { get; set; }
    }
}
