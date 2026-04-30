using Newtonsoft.Json;
using System;
using System.IO;
using System.Text;

namespace Fatbeans.MCP.Pipe
{
    /// <summary>
    /// Pipe 消息写入辅助类。
    /// </summary>
    /// <remarks>
    /// 当前协议采用“4字节长度前缀 + UTF8 JSON 正文”的写入方式：
    /// 1. 先将对象序列化为 JSON 字符串。
    /// 2. 将 JSON 转换为 UTF8 字节数组。
    /// 3. 先写入 4 字节消息长度。
    /// 4. 再写入消息正文。
    /// 这样接收方就可以准确地从流中读取一条完整消息，而不依赖换行符等分隔符。
    /// </remarks>
    internal static class PipeMessageWriter
    {
        /// <summary>
        /// 将请求对象写入 Pipe 流。
        /// </summary>
        /// <param name="stream">目标流。</param>
        /// <param name="request">请求对象。</param>
        internal static void WriteRequest(Stream stream, PipeRequest request)
        {
            WriteObject(stream, request);
        }

        /// <summary>
        /// 将响应对象写入 Pipe 流。
        /// </summary>
        /// <param name="stream">目标流。</param>
        /// <param name="response">响应对象。</param>
        internal static void WriteResponse(Stream stream, PipeResponse response)
        {
            WriteObject(stream, response);
        }

        /// <summary>
        /// 将任意对象按协议格式写入流。
        /// </summary>
        /// <param name="stream">目标流。</param>
        /// <param name="message">待写入的对象。</param>
        /// <exception cref="ArgumentNullException">当流或对象为空时抛出。</exception>
        internal static void WriteObject(Stream stream, object message)
        {
            if (stream == null)
                throw new ArgumentNullException("stream");
            if (message == null)
                throw new ArgumentNullException("message");

            // 将对象序列化为 JSON，并编码为 UTF8 字节数组。
            string json = JsonConvert.SerializeObject(message);
            byte[] payload = Encoding.UTF8.GetBytes(json);

            // 长度前缀使用 4 字节整型，便于接收方准确读取一条完整消息。
            byte[] lengthBytes = BitConverter.GetBytes(payload.Length);

            stream.Write(lengthBytes, 0, lengthBytes.Length);
            stream.Write(payload, 0, payload.Length);

            // 立即刷新，确保消息尽快送达对端。
            stream.Flush();
        }
    }
}
