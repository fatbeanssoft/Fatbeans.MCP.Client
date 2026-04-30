using Newtonsoft.Json;
using System.Collections.Generic;

namespace Fatbeans.MCP.Client.Features.ModifyFeature
{
    public class ModifyRuleActionResult
    {
        [JsonProperty("operation")]
        public string Operation { get; set; }

        [JsonProperty("requestedCount")]
        public int RequestedCount { get; set; }

        [JsonProperty("affectedCount")]
        public int AffectedCount { get; set; }

        [JsonProperty("items")]
        public List<ModifyRuleResult> Items { get; set; }
    }
}
