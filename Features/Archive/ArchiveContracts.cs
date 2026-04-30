using Newtonsoft.Json;
using System.Collections.Generic;

namespace Fatbeans.MCP.Client.Features.ArchiveFeature
{
    public class ArchiveFileResult
    {
        [JsonProperty("operation")]
        public string Operation { get; set; }

        [JsonProperty("filePath")]
        public string FilePath { get; set; }

        [JsonProperty("packetCount")]
        public int PacketCount { get; set; }

        [JsonProperty("packetGroupCount")]
        public int PacketGroupCount { get; set; }

        [JsonProperty("sourceType")]
        public string SourceType { get; set; }

        [JsonProperty("exportType")]
        public string ExportType { get; set; }

        [JsonProperty("fileSize")]
        public long FileSize { get; set; }
    }

    public class ArchiveHistoryItemResult
    {
        [JsonProperty("filePath")]
        public string FilePath { get; set; }

        [JsonProperty("milliseconds")]
        public long Milliseconds { get; set; }

        [JsonProperty("openTime")]
        public string OpenTime { get; set; }
    }

    public class ArchiveHistoryListResult
    {
        [JsonProperty("totalCount")]
        public int TotalCount { get; set; }

        [JsonProperty("items")]
        public List<ArchiveHistoryItemResult> Items { get; set; }
    }

    public class ArchiveHistoryClearResult
    {
        [JsonProperty("operation")]
        public string Operation { get; set; }

        [JsonProperty("clearedCount")]
        public int ClearedCount { get; set; }
    }
}
