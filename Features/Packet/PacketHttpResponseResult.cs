using Newtonsoft.Json;
using System.Collections.Generic;

namespace Fatbeans.MCP.Client.Features.PacketFeature
{
    public class PacketHttpResponseResult
    {
        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("proto")]
        public string Proto { get; set; }

        [JsonProperty("headers")]
        public string Headers { get; set; }

        [JsonProperty("headerList")]
        public Dictionary<string, string> HeaderList { get; set; }

        [JsonProperty("cookies")]
        public string Cookies { get; set; }

        [JsonProperty("serverAddress")]
        public string ServerAddress { get; set; }

        [JsonProperty("body")]
        public byte[] Body { get; set; }

        [JsonProperty("bodyText")]
        public string BodyText { get; set; }
    }
}
