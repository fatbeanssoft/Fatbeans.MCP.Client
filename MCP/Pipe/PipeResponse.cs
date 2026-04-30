using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Fatbeans.MCP.Pipe
{
    /// <summary>
    /// Pipe 响应消息对象。
    /// </summary>
    /// <remarks>
    /// 该对象与 <see cref="PipeRequest" /> 配套使用，用于承载服务端对请求的处理结果。
    /// 推荐 JSON 结构如下：
    /// {
    ///   "id": "req-001",
    ///   "type": "response",
    ///   "version": 1,
    ///   "success": true,
    ///   "errorCode": 0,
    ///   "message": "OK",
    ///   "result": { ... }
    /// }
    /// </remarks>
    public class PipeResponse
    {
        /// <summary>
        /// 与请求对应的唯一标识。
        /// </summary>
        /// <remarks>
        /// 响应中的 id 应与请求中的 id 保持一致，方便调用方进行配对。
        /// </remarks>
        [JsonProperty("id")]
        public string Id { get; set; }

        /// <summary>
        /// 消息类型。
        /// </summary>
        /// <remarks>
        /// 对于响应消息，此值固定为 response。
        /// </remarks>
        [JsonProperty("type")]
        public string Type { get; set; } = PipeProtocolConstants.ResponseType;

        /// <summary>
        /// 协议版本号。
        /// </summary>
        [JsonProperty("version")]
        public int Version { get; set; } = PipeProtocolConstants.CurrentVersion;

        /// <summary>
        /// 是否调用成功。
        /// </summary>
        [JsonProperty("success")]
        public bool Success { get; set; }

        /// <summary>
        /// 错误码。
        /// </summary>
        /// <remarks>
        /// 成功时通常为 0；失败时使用负数或预定义错误码。
        /// </remarks>
        [JsonProperty("errorCode")]
        public int ErrorCode { get; set; }

        /// <summary>
        /// 响应说明文本。
        /// </summary>
        [JsonProperty("message")]
        public string Message { get; set; }

        /// <summary>
        /// 响应结果对象。
        /// </summary>
        /// <remarks>
        /// 当请求成功时可携带业务结果；失败时通常为 null。
        /// </remarks>
        [JsonProperty("result")]
        public JObject Result { get; set; }

        /// <summary>
        /// 将响应结果转换为指定的强类型对象。
        /// </summary>
        /// <typeparam name="T">目标类型。</typeparam>
        /// <returns>转换后的对象；当 <see cref="Result" /> 为空时返回 null。</returns>
        public T GetResult<T>() where T : class
        {
            if (Result == null)
                return null;

            return Result.ToObject<T>();
        }

        /// <summary>
        /// 创建成功响应。
        /// </summary>
        /// <param name="id">对应请求 id。</param>
        /// <param name="result">可选的业务结果。</param>
        /// <param name="message">可选提示信息，默认返回 OK。</param>
        /// <returns>成功响应对象。</returns>
        public static PipeResponse CreateSuccess(string id, object result = null, string message = null)
        {
            return new PipeResponse()
            {
                Id = id,
                Success = true,
                ErrorCode = 0,
                Message = string.IsNullOrWhiteSpace(message) ? "OK" : message,
                Result = ToJObject(result)
            };
        }

        /// <summary>
        /// 创建失败响应。
        /// </summary>
        /// <param name="id">对应请求 id。</param>
        /// <param name="errorCode">错误码。</param>
        /// <param name="message">错误描述。</param>
        /// <returns>失败响应对象。</returns>
        public static PipeResponse CreateFailure(string id, int errorCode, string message)
        {
            return new PipeResponse()
            {
                Id = id,
                Success = false,
                ErrorCode = errorCode,
                Message = message,
                Result = null
            };
        }

        /// <summary>
        /// 将任意对象转换为 <see cref="JObject" />。
        /// </summary>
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
