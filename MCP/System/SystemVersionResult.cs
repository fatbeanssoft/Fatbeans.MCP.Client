using Newtonsoft.Json;

namespace Fatbeans.MCP.System
{
    /// <summary>
    /// <c>system.version</c> 方法返回结果。
    /// </summary>
    /// <remarks>
    /// 该对象用于向 MCP Host 暴露主程序的基础版本信息。
    /// 后续如果需要增加更多能力探测字段，也可继续扩展该对象。
    /// </remarks>
    public class SystemVersionResult
    {
        /// <summary>
        /// 程序英文名。
        /// </summary>
        [JsonProperty("appENName")]
        public string AppENName { get; set; }

        /// <summary>
        /// 程序中文名。
        /// </summary>
        [JsonProperty("appCNName")]
        public string AppCNName { get; set; }

        /// <summary>
        /// 程序短名称。
        /// </summary>
        [JsonProperty("appShortName")]
        public string AppShortName { get; set; }

        /// <summary>
        /// 当前程序版本号文本。
        /// </summary>
        [JsonProperty("appVersion")]
        public string AppVersion { get; set; }

        /// <summary>
        /// 当前程序版本号数字值。
        /// </summary>
        [JsonProperty("appVersionNumber")]
        public int AppVersionNumber { get; set; }

        /// <summary>
        /// 当前 Pipe 协议版本号。
        /// </summary>
        [JsonProperty("pipeProtocolVersion")]
        public int PipeProtocolVersion { get; set; }

        /// <summary>
        /// 当前是否为子应用模式。
        /// </summary>
        [JsonProperty("isSubAppMode")]
        public bool IsSubAppMode { get; set; }

        /// <summary>
        /// 当前运行模式文本。
        /// </summary>
        [JsonProperty("runMode")]
        public string RunMode { get; set; }
    }
}
