namespace Fatbeans.MCP.System
{
    /// <summary>
    /// System 领域的 Pipe/MCP 方法名常量。
    /// </summary>
    /// <remarks>
    /// 将 method 名称集中定义，避免在注册和调用时直接写字符串，后续新增 system 相关命令时也方便统一维护。
    /// </remarks>
    internal static class SystemMethodNames
    {
        /// <summary>
        /// 心跳检测方法。
        /// </summary>
        internal const string Ping = "system.ping";

        /// <summary>
        /// 获取主程序版本信息方法。
        /// </summary>
        internal const string Version = "system.version";
        
        /// <summary>
        /// 获取当前系统状态。
        /// </summary>
        internal const string Status = "system.status";
        
        /// <summary>
        /// 获取当前模式信息。
        /// </summary>
        internal const string ModeGet = "system.mode.get";
        
        /// <summary>
        /// 获取当前日志数据。
        /// </summary>
        internal const string LogsGet = "system.logs.get";

        /// <summary>
        /// 获取当前客户端内置可发现方法列表。
        /// </summary>
        internal const string ListMethods = "system.listMethods";

        /// <summary>
        /// 获取指定方法的帮助信息。
        /// </summary>
        internal const string Help = "system.help";
    }
}
