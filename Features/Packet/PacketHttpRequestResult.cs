using Newtonsoft.Json;
using System.Collections.Generic;

namespace Fatbeans.MCP.Client.Features.PacketFeature
{
    public class PacketHttpRequestResult
    {
        [JsonProperty("method")]
        public string Method { get; set; }

        [JsonProperty("proto")]
        public string Proto { get; set; }

        [JsonProperty("url")]
        public string Url { get; set; }

        [JsonProperty("headers")]
        public string Headers { get; set; }

        [JsonProperty("headerList")]
        public Dictionary<string, string> HeaderList { get; set; }

        [JsonProperty("cookies")]
        public string Cookies { get; set; }

        [JsonProperty("cookieList")]
        public Dictionary<string, string> CookieList { get; set; }

        [JsonProperty("queryStringList")]
        public Dictionary<string, string> QueryStringList { get; set; }

        [JsonProperty("body")]
        public byte[] Body { get; set; }

        [JsonProperty("bodyText")]
        public string BodyText { get; set; }
    }
}
