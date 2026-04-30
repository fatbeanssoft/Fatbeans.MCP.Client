namespace Fatbeans.MCP.Capture
{
    /// <summary>
    /// Capture 领域的 Pipe/MCP 方法名常量。
    /// </summary>
    internal static class CaptureMethodNames
    {
        /// <summary>
        /// 开始抓包。
        /// </summary>
        internal const string Start = "capture.start";

        /// <summary>
        /// 停止抓包。
        /// </summary>
        internal const string Stop = "capture.stop";

        /// <summary>
        /// 暂停抓包显示。
        /// </summary>
        internal const string Pause = "capture.pause";

        /// <summary>
        /// 恢复抓包显示。
        /// </summary>
        internal const string Resume = "capture.resume";

        /// <summary>
        /// 重置抓包。
        /// </summary>
        internal const string Reset = "capture.reset";

        /// <summary>
        /// 清空当前抓包数据。
        /// </summary>
        internal const string Clear = "capture.clear";

        /// <summary>
        /// 获取抓包状态。
        /// </summary>
        internal const string Status = "capture.status";
        
        /// <summary>
        /// 获取抓包配置列表。
        /// </summary>
        internal const string ConfigList = "capture.config_list";
        
        /// <summary>
        /// 选择抓包配置。
        /// </summary>
        internal const string ConfigSelect = "capture.config_select";
        
        /// <summary>
        /// 创建抓包配置。
        /// </summary>
        internal const string ConfigCreate = "capture.config_create";
        
        /// <summary>
        /// 获取当前抓包配置。
        /// </summary>
        internal const string ConfigGet = "capture.config_get";

        /// <summary>
        /// 将抓包目标设置为所有进程。
        /// </summary>
        internal const string TargetAll = "capture.target_all";

        /// <summary>
        /// 将抓包目标设置为指定进程 ID。
        /// </summary>
        internal const string TargetProcessIds = "capture.target_process_ids";

        /// <summary>
        /// 将抓包目标设置为指定进程名。
        /// </summary>
        internal const string TargetProcessNames = "capture.target_process_names";

        /// <summary>
        /// 将抓包目标设置为程序自身相关进程。
        /// </summary>
        internal const string TargetSelf = "capture.target_self";

        /// <summary>
        /// 启动目标程序并立即开始定向抓包。
        /// </summary>
        internal const string TargetLaunchAndStart = "capture.target_launch_and_start";
    }
}
