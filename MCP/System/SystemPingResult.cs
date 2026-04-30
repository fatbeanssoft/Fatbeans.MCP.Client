using Newtonsoft.Json;
using System;

namespace Fatbeans.MCP.System
{
    /// <summary>
    /// <c>system.ping</c> 方法返回结果。
    /// </summary>
    /// <remarks>
    /// 该结果用于给 MCP Host 或其他调用方做连通性检测，确认：
    /// 1. Pipe 服务端可访问；
    /// 2. 当前协议版本号正确；
    /// 3. 主程序处于正常响应状态。
    /// </remarks>
    public class SystemPingResult
    {
        /// <summary>
        /// 固定返回 pong。
        /// </summary>
        [JsonProperty("status")]
        public string Status { get; set; }

        /// <summary>
        /// 服务端当前时间。
        /// </summary>
        [JsonProperty("serverTime")]
        public DateTime ServerTime { get; set; }

        /// <summary>
        /// 当前 Pipe 协议版本号。
        /// </summary>
        [JsonProperty("pipeProtocolVersion")]
        public int PipeProtocolVersion { get; set; }
    }
}
