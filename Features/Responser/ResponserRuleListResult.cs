using Newtonsoft.Json;
using System.Collections.Generic;

namespace Fatbeans.MCP.Client.Features.ResponserFeature
{
    public class ResponserRuleListResult
    {
        [JsonProperty("totalCount")]
        public int TotalCount { get; set; }

        [JsonProperty("enabledCount")]
        public int EnabledCount { get; set; }

        [JsonProperty("items")]
        public List<ResponserRuleResult> Items { get; set; }
    }
}
