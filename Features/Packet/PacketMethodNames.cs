namespace Fatbeans.MCP.Client.Features.PacketFeature
{
    /// <summary>
    /// Packet 领域的方法名常量。
    /// </summary>
    internal static class PacketMethodNames
    {
        /// <summary>
        /// 获取封包列表。
        /// </summary>
        internal const string List = "packet.list";

        /// <summary>
        /// 获取单个封包详情。
        /// </summary>
        internal const string Get = "packet.get";

        /// <summary>
        /// 获取封包计数。
        /// </summary>
        internal const string Count = "packet.count";
        
        /// <summary>
        /// 获取封包摘要信息。
        /// </summary>
        internal const string SummaryGet = "packet.summary.get";
        
        /// <summary>
        /// 获取封包的搜索结果。
        /// </summary>
        internal const string Search = "packet.search";
        
        /// <summary>
        /// 获取封包的备注信息。
        /// </summary>
        internal const string MemoGet = "packet.memo.get";
        
        /// <summary>
        /// 为一个封包设置备注信息。
        /// </summary>
        internal const string MemoSet = "packet.memo.set";
        
        /// <summary>
        /// 重新发送封包。
        /// </summary>
        internal const string Resend = "packet.resend";
        
        /// <summary>
        /// 修改并重新发送封包。
        /// </summary>
        internal const string ModifyAndResend = "packet.modify_and_resend";
        
        /// <summary>
        /// 将封包转换为指定格式。
        /// </summary>
        internal const string Convert = "packet.convert";

        /// <summary>
        /// 获取指定封包的注释列表。
        /// </summary>
        internal const string ListNote = "packet.listnote";

        /// <summary>
        /// 添加或编辑封包注释。
        /// </summary>
        internal const string EditNote = "packet.editnote";

        /// <summary>
        /// 删除封包注释。
        /// </summary>
        internal const string DelNote = "packet.delnote";

        /// <summary>
        /// 设置封包颜色标识。
        /// </summary>
        internal const string SetColor = "packet.setcolor";
    }
}
