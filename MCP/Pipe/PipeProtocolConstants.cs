using System;

namespace Fatbeans.MCP.Pipe
{
    /// <summary>
    /// Pipe 协议基础常量定义。
    /// </summary>
    /// <remarks>
    /// 该类用于集中管理 Named Pipe 通讯协议中会反复使用到的固定值，避免魔法字符串和硬编码数字散落在各个类中。
    /// 后续如果协议版本、消息类型或默认限制发生变更，只需要修改此处即可。
    /// </remarks>
    internal static class PipeProtocolConstants
    {
        /// <summary>
        /// 当前 Pipe 协议版本号。
        /// </summary>
        /// <remarks>
        /// 请求与响应中都会带上该版本号，用于后续协议升级时做兼容判断。
        /// 第一版固定为 1。
        /// </remarks>
        internal const int CurrentVersion = 1;

        /// <summary>
        /// 单条消息默认允许的最大字节数。
        /// </summary>
        /// <remarks>
        /// Pipe 通讯采用“4字节长度前缀 + UTF8 JSON 正文”的方式传输。
        /// 这里用于限制单次读取的消息大小，防止异常输入或错误调用导致内存占用过大。
        /// 当前默认值为 4MB。
        /// </remarks>
        internal const int DefaultMaxMessageSize = 4 * 1024 * 1024;

        /// <summary>
        /// 请求消息类型标识。
        /// </summary>
        internal const string RequestType = "request";

        /// <summary>
        /// 响应消息类型标识。
        /// </summary>
        internal const string ResponseType = "response";
    }
}
