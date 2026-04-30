using System;
using System.IO;
using System.IO.Pipes;

namespace Fatbeans.MCP.Pipe
{
    /// <summary>
    /// Pipe 客户端封装类。
    /// </summary>
    /// <remarks>
    /// 该类通常由 MCP Host 使用，用于连接主程序暴露出来的 Named Pipe 服务。
    /// 典型使用流程：
    /// 1. 创建 <see cref="PipeClient" /> 实例。
    /// 2. 调用 <see cref="Connect" /> 建立连接。
    /// 3. 使用 <see cref="SendRequest" /> 发送请求并等待响应。
    /// 4. 完成后调用 <see cref="Dispose" /> 或 <see cref="Disconnect" /> 关闭连接。
    /// 
    /// 该类内部使用锁来保证同一实例上的请求发送和响应读取是串行进行的，避免消息交叉。
    /// </remarks>
    public class PipeClient : IDisposable
    {
        private readonly string _serverName;
        private readonly string _pipeName;
        private readonly object _syncRoot = new object();
        private NamedPipeClientStream _stream;

        /// <summary>
        /// 初始化 Pipe 客户端。
        /// </summary>
        /// <param name="pipeName">要连接的 Pipe 名称。</param>
        /// <param name="serverName">服务器名称，默认是本机“.”。</param>
        internal PipeClient(string pipeName, string serverName = ".")
        {
            if (string.IsNullOrWhiteSpace(pipeName))
                throw new ArgumentNullException("pipeName");

            _pipeName = pipeName;
            _serverName = string.IsNullOrWhiteSpace(serverName) ? "." : serverName;
        }

        /// <summary>
        /// 当前是否已连接到 Pipe 服务端。
        /// </summary>
        internal bool IsConnected
        {
            get { return _stream != null && _stream.IsConnected; }
        }

        /// <summary>
        /// 连接到 Pipe 服务端。
        /// </summary>
        /// <param name="timeoutMilliseconds">连接超时时间，单位毫秒。</param>
        internal void Connect(int timeoutMilliseconds = 5000)
        {
            lock (_syncRoot)
            {
                if (IsConnected)
                    return;

                // 先确保旧连接被释放，再创建新连接。
                Disconnect();

                _stream = new NamedPipeClientStream(_serverName, _pipeName, PipeDirection.InOut, PipeOptions.None);
                _stream.Connect(timeoutMilliseconds);
                _stream.ReadMode = PipeTransmissionMode.Byte;
            }
        }

        /// <summary>
        /// 断开当前 Pipe 连接。
        /// </summary>
        internal void Disconnect()
        {
            lock (_syncRoot)
            {
                if (_stream != null)
                {
                    try
                    {
                        _stream.Dispose();
                    }
                    catch
                    {
                    }
                    finally
                    {
                        _stream = null;
                    }
                }
            }
        }

        /// <summary>
        /// 发送一个请求并同步等待服务端返回响应。
        /// </summary>
        /// <param name="request">待发送请求。</param>
        /// <param name="maxMessageSize">允许读取的最大响应大小。</param>
        /// <returns>服务端返回的响应对象。</returns>
        /// <remarks>
        /// 该方法是“请求-响应”模式的同步封装。
        /// 内部会先写请求，再立即阻塞读取对应响应。
        /// </remarks>
        internal PipeResponse SendRequest(PipeRequest request, int maxMessageSize = PipeProtocolConstants.DefaultMaxMessageSize)
        {
            if (request == null)
                throw new ArgumentNullException("request");

            lock (_syncRoot)
            {
                EnsureConnected();

                PipeMessageWriter.WriteRequest(_stream, request);
                PipeResponse response = PipeMessageReader.ReadResponse(_stream, maxMessageSize);

                // 如果请求携带了 id，则要求响应返回相同 id，避免消息错配。
                if (response != null && !string.IsNullOrWhiteSpace(request.Id) &&
                    !string.Equals(response.Id, request.Id, StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidDataException("The response id does not match the request id.");
                }

                return response;
            }
        }

        /// <summary>
        /// 确保当前连接处于可用状态。
        /// </summary>
        private void EnsureConnected()
        {
            if (!IsConnected)
                throw new InvalidOperationException("Pipe client is not connected.");
        }

        /// <summary>
        /// 释放客户端资源。
        /// </summary>
        public void Dispose()
        {
            Disconnect();
        }
    }
}
