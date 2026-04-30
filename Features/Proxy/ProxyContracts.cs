using Newtonsoft.Json;
using System.Collections.Generic;

namespace Fatbeans.MCP.Client.Features.ProxyFeature
{
    internal static class ProxyMethodNames
    {
        internal const string Socks5Status = "proxy.socks5.status";
        internal const string Socks5Toggle = "proxy.socks5.toggle";
        internal const string Socks5ConfigGet = "proxy.socks5.config.get";
        internal const string Socks5ConfigSet = "proxy.socks5.config.set";
        internal const string Level2Set = "proxy.level2.set";
    }

    public sealed class ProxySocks5StatusResult
    {
        [JsonProperty("isOpen")]
        public bool IsOpen { get; set; }

        [JsonProperty("isRunning")]
        public bool IsRunning { get; set; }

        [JsonProperty("serverIP")]
        public string ServerIP { get; set; }

        [JsonProperty("serverPort")]
        public int ServerPort { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }
    }

    public sealed class ProxySocks5ConfigResult
    {
        [JsonProperty("serverIP")]
        public string ServerIP { get; set; }

        [JsonProperty("serverPort")]
        public int ServerPort { get; set; }

        [JsonProperty("password")]
        public string Password { get; set; }

        [JsonProperty("isOpen")]
        public bool IsOpen { get; set; }

        [JsonProperty("configJson")]
        public string ConfigJson { get; set; }
    }

    public sealed class ProxyLevel2Result
    {
        [JsonProperty("configId")]
        public string ConfigId { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("serverIP")]
        public string ServerIP { get; set; }

        [JsonProperty("serverPort")]
        public int ServerPort { get; set; }

        [JsonProperty("userName")]
        public string UserName { get; set; }

        [JsonProperty("password")]
        public string Password { get; set; }

        [JsonProperty("limitType")]
        public string LimitType { get; set; }

        [JsonProperty("limitList")]
        public List<string> LimitList { get; set; }

        [JsonProperty("isEnable")]
        public bool IsEnable { get; set; }

        [JsonProperty("fullUrl")]
        public string FullUrl { get; set; }

        [JsonProperty("configJson")]
        public string ConfigJson { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }
    }
}
