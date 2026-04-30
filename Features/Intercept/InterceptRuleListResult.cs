using Newtonsoft.Json;
using System.Collections.Generic;

namespace Fatbeans.MCP.Client.Features.InterceptFeature
{
    public class InterceptRuleListResult
    {
        [JsonProperty("totalCount")]
        public int TotalCount { get; set; }

        [JsonProperty("enabledCount")]
        public int EnabledCount { get; set; }

        [JsonProperty("items")]
        public List<InterceptRuleResult> Items { get; set; }
    }
}
