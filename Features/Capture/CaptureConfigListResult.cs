using Newtonsoft.Json;
using System.Collections.Generic;

namespace Fatbeans.MCP.Client.Features.CaptureFeature
{
    public sealed class CaptureConfigListResult
    {
        [JsonProperty("totalCount")]
        public int TotalCount { get; set; }

        [JsonProperty("selectedConfigId")]
        public string SelectedConfigId { get; set; }

        [JsonProperty("items")]
        public List<CaptureConfigSummaryResult> Items { get; set; }
    }
}
