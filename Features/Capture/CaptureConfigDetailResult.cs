using Newtonsoft.Json;

namespace Fatbeans.MCP.Client.Features.CaptureFeature
{
    public sealed class CaptureConfigDetailResult : CaptureConfigSummaryResult
    {
        [JsonProperty("selectedConfigName")]
        public string SelectedConfigName { get; set; }
    }
}
