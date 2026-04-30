using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;

namespace Fatbeans.MCP.Pipe
{
    /// <summary>
    /// Pipe 请求消息对象。
    /// </summary>
    /// <remarks>
    /// 该对象对应主程序与 MCP Host 之间的标准请求结构，推荐 JSON 形态如下：
    /// {
    ///   "id": "req-001",
    ///   "type": "request",
    ///   "version": 1,
    ///   "method": "packet.send",
    ///   "params": { ... }
    /// }
    /// 其中：
    /// - id：请求唯一标识，用于响应匹配。
    /// - type：固定为 request。
    /// - version：协议版本号。
    /// - method：调用的方法名，例如 capture.start、packet.list。
    /// - params：方法参数，使用 JObject 保存，便于不同方法复用同一个请求结构。
    /// </remarks>
    public class PipeRequest
    {
        /// <summary>
        /// 请求唯一标识。E
        /// </summary>
        /// <remarks>
        /// 调用方应保证同一连接中的请求 id 唯一，服务端返回响应时应回填相同 id，便于调用方进行配对。
        /// </remarks>
        [JsonProperty("id")]
        public string Id { get; set; }

        /// <summary>
        /// 消息类型。
        /// </summary>
        /// <remarks>
        /// 对于请求消息，此值固定为 request。
        /// 默认值由 <see cref="PipeProtocolConstants.RequestType" /> 提供。
        /// </remarks>
        [JsonProperty("type")]
        public string Type { get; set; } = PipeProtocolConstants.RequestType;

        /// <summary>
        /// 协议版本号。
        /// </summary>
        [JsonProperty("version")]
        public int Version { get; set; } = PipeProtocolConstants.CurrentVersion;

        /// <summary>
        /// 调用的方法名。
        /// </summary>
        /// <remarks>
        /// 建议统一使用“领域.动作”的命名方式，例如：
        /// - system.ping
        /// - capture.status
        /// - packet.send
        /// </remarks>
        [JsonProperty("method")]
        public string Method { get; set; }

        /// <summary>
        /// 请求参数。
        /// </summary>
        /// <remarks>
        /// 这里使用 <see cref="JObject" /> 作为通用容器，避免为每一种方法定义独立请求外壳。
        /// 实际业务层可通过 <see cref="GetParams{T}" /> 转换为强类型对象。
        /// </remarks>
        [JsonProperty("params")]
        public JObject Params { get; set; }

        /// <summary>
        /// 将当前请求中的参数转换成指定的强类型对象。
        /// </summary>
        /// <typeparam name="T">目标参数类型。</typeparam>
        /// <returns>转换后的对象；当 <see cref="Params" /> 为空时返回 null。</returns>
        public T GetParams<T>() where T : class
        {
            if (Params == null)
                return null;

            return Params.ToObject<T>();
        }

        /// <summary>
        /// 创建一个标准 Pipe 请求对象。
        /// </summary>
        /// <param name="method">请求方法名。</param>
        /// <param name="parameters">请求参数对象，会自动转换为 <see cref="JObject" />。</param>
        /// <param name="id">可选的请求 id；如果不传则自动生成 GUID。</param>
        /// <returns>构造完成的请求对象。</returns>
        public static PipeRequest Create(string method, object parameters = null, string id = null)
        {
            return new PipeRequest()
            {
                Id = string.IsNullOrWhiteSpace(id) ? Guid.NewGuid().ToString("N") : id,
                Method = method,
                Params = ToJObject(parameters)
            };
        }

        /// <summary>
        /// 将任意对象转换为 <see cref="JObject" />。
        /// </summary>
        /// <param name="value">待转换对象。</param>
        /// <returns>转换后的 <see cref="JObject" />；如果传入为空则返回 null。</returns>
        private static JObject ToJObject(object value)
        {
            if (value == null)
                return null;

            var jobject = value as JObject;
            if (jobject != null)
                return jobject;

            return JObject.FromObject(value);
        }
    }
}
