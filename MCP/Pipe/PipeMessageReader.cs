using Newtonsoft.Json;
using System;
using System.IO;
using System.Text;

namespace Fatbeans.MCP.Pipe
{
    /// <summary>
    /// Pipe 消息读取辅助类。
    /// </summary>
    /// <remarks>
    /// 与 <see cref="PipeMessageWriter" /> 配套使用。
    /// 读取流程如下：
    /// 1. 先读取 4 字节长度前缀。
    /// 2. 根据长度前缀读取完整 JSON 正文。
    /// 3. 将 UTF8 字节解码为字符串。
    /// 4. 反序列化为请求或响应对象。
    /// </remarks>
    internal static class PipeMessageReader
    {
        /// <summary>
        /// 从流中读取一条请求消息。
        /// </summary>
        /// <param name="stream">来源流。</param>
        /// <param name="maxMessageSize">允许读取的最大消息大小。</param>
        /// <returns>解析后的请求对象；当读取到空内容时返回 null。</returns>
        internal static PipeRequest ReadRequest(Stream stream, int maxMessageSize = PipeProtocolConstants.DefaultMaxMessageSize)
        {
            string json = ReadJson(stream, maxMessageSize);
            if (string.IsNullOrWhiteSpace(json))
                return null;

            return JsonConvert.DeserializeObject<PipeRequest>(json);
        }

        /// <summary>
        /// 从流中读取一条响应消息。
        /// </summary>
        /// <param name="stream">来源流。</param>
        /// <param name="maxMessageSize">允许读取的最大消息大小。</param>
        /// <returns>解析后的响应对象；当读取到空内容时返回 null。</returns>
        internal static PipeResponse ReadResponse(Stream stream, int maxMessageSize = PipeProtocolConstants.DefaultMaxMessageSize)
        {
            string json = ReadJson(stream, maxMessageSize);
            if (string.IsNullOrWhiteSpace(json))
                return null;

            return JsonConvert.DeserializeObject<PipeResponse>(json);
        }

        /// <summary>
        /// 从流中读取原始 JSON 字符串。
        /// </summary>
        /// <param name="stream">来源流。</param>
        /// <param name="maxMessageSize">允许读取的最大消息大小。</param>
        /// <returns>读取到的 JSON 字符串。</returns>
        /// <exception cref="ArgumentNullException">流为空时抛出。</exception>
        /// <exception cref="InvalidDataException">消息长度非法或超过限制时抛出。</exception>
        internal static string ReadJson(Stream stream, int maxMessageSize = PipeProtocolConstants.DefaultMaxMessageSize)
        {
            if (stream == null)
                throw new ArgumentNullException("stream");

            // 先读取 4 字节长度前缀。
            byte[] lengthBytes = new byte[sizeof(int)];
            ReadExact(stream, lengthBytes, 0, lengthBytes.Length);

            int payloadLength = BitConverter.ToInt32(lengthBytes, 0);
            if (payloadLength <= 0)
                throw new InvalidDataException("Pipe message length must be greater than zero.");
            if (payloadLength > maxMessageSize)
                throw new InvalidDataException("Pipe message exceeds the allowed maximum size.");

            // 按长度前缀继续读取消息正文。
            byte[] payload = new byte[payloadLength];
            ReadExact(stream, payload, 0, payloadLength);

            return Encoding.UTF8.GetString(payload);
        }

        /// <summary>
        /// 从流中精确读取指定字节数。
        /// </summary>
        /// <param name="stream">来源流。</param>
        /// <param name="buffer">目标缓冲区。</param>
        /// <param name="offset">写入偏移。</param>
        /// <param name="count">需要读取的总字节数。</param>
        /// <remarks>
        /// Pipe/Socket/Stream 的一次 Read 调用不保证能读满，因此这里循环读取直到满足目标长度。
        /// 如果读取过程中流被关闭，则抛出 <see cref="EndOfStreamException" />。
        /// </remarks>
        private static void ReadExact(Stream stream, byte[] buffer, int offset, int count)
        {
            int readCount = 0;
            while (readCount < count)
            {
                int len = stream.Read(buffer, offset + readCount, count - readCount);
                if (len <= 0)
                    throw new EndOfStreamException("The pipe stream was closed before the message was fully read.");

                readCount += len;
            }
        }
    }
}
