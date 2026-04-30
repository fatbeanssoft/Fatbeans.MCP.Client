using System;
using System.Collections.Generic;
using Ref = System.Reflection;

namespace Fatbeans.MCP.Pipe
{
    /// <summary>
    /// Pipe 请求处理委托。
    /// </summary>
    /// <param name="request">收到的请求对象。</param>
    /// <returns>返回给客户端的响应对象。</returns>
    internal delegate PipeResponse PipeRequestHandler(PipeRequest request);

    /// <summary>
    /// Pipe 方法分发器。
    /// </summary>
    /// <remarks>
    /// 该类用于统一管理 method 与处理函数之间的映射关系，避免在 PipeServer 内部直接堆积大量 if/else 或 switch。
    /// 
    /// 建议使用方式：
    /// 1. 主程序启动时创建一个分发器实例。
    /// 2. 通过 <see cref="Register" /> 注册 method 对应的处理函数。
    /// 3. PipeServer 收到请求后调用 <see cref="Dispatch" /> 自动分发。
    /// 
    /// 当前返回值统一为 <see cref="PipeResponse" />，这样每个处理器只需关注业务逻辑本身。
    /// </remarks>
    internal class PipeMethodDispatcher
    {
        private readonly Dictionary<string, PipeRequestHandler> _handlers =
            new Dictionary<string, PipeRequestHandler>(StringComparer.OrdinalIgnoreCase);

        /// <summary>
        /// 注册一个 method 处理器。
        /// </summary>
        /// <param name="method">方法名，例如 system.ping、packet.send。</param>
        /// <param name="handler">对应的处理函数。</param>
        /// <param name="overwrite">当 method 已存在时是否覆盖。</param>
        /// <exception cref="ArgumentNullException">方法名或处理器为空时抛出。</exception>
        /// <exception cref="InvalidOperationException">method 已存在且不允许覆盖时抛出。</exception>
        internal void Register(string method, PipeRequestHandler handler, bool overwrite = false)
        {
            if (string.IsNullOrWhiteSpace(method))
                throw new ArgumentNullException("method");
            if (handler == null)
                throw new ArgumentNullException("handler");

            if (_handlers.ContainsKey(method))
            {
                if (!overwrite)
                    throw new InvalidOperationException("The specified pipe method has already been registered: " + method);

                _handlers[method] = handler;
                return;
            }

            _handlers.Add(method, handler);
        }

        /// <summary>
        /// 注销一个 method 处理器。
        /// </summary>
        /// <param name="method">要移除的方法名。</param>
        /// <returns>如果移除成功返回 true，否则返回 false。</returns>
        internal bool Unregister(string method)
        {
            if (string.IsNullOrWhiteSpace(method))
                return false;

            return _handlers.Remove(method);
        }

        /// <summary>
        /// 判断指定 method 是否已注册。
        /// </summary>
        /// <param name="method">方法名。</param>
        /// <returns>存在则返回 true，否则返回 false。</returns>
        internal bool Contains(string method)
        {
            if (string.IsNullOrWhiteSpace(method))
                return false;

            return _handlers.ContainsKey(method);
        }

        /// <summary>
        /// 分发一个 Pipe 请求。
        /// </summary>
        /// <param name="request">收到的请求对象。</param>
        /// <returns>处理后的响应对象。</returns>
        /// <remarks>
        /// 该方法会先根据 request.method 查找已注册的处理器：
        /// - 找到时，调用对应处理器；
        /// - 找不到时，返回“method 未实现”错误；
        /// - 请求本身无效时，返回参数错误。
        /// </remarks>
        [Ref.ObfuscationAttribute(Feature = "Virtualization", Exclude = false)]
        internal PipeResponse Dispatch(PipeRequest request)
        {
            if (request == null)
                return PipeResponse.CreateFailure(null, -1, "Pipe request cannot be null.");

            if (string.IsNullOrWhiteSpace(request.Method))
                return PipeResponse.CreateFailure(request.Id, -1, "Pipe request method cannot be empty.");


            PipeRequestHandler handler;
            if (!_handlers.TryGetValue(request.Method, out handler) || handler == null)
                return PipeResponse.CreateFailure(request.Id, -6, "Pipe method is not implemented: " + request.Method);

            return handler(request);
        }
    }
}
