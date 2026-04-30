using Fatbeans.MCP.Client.Configuration;
using Fatbeans.MCP.Client.Features.Mcp;
using Fatbeans.MCP.Client.Infrastructure.Pipe;
using ModelContextProtocol.Server;
using System.ComponentModel;

namespace Fatbeans.MCP.Client.Features.HttpSenderFeature
{
    [McpServerToolType]
    public sealed class HttpSenderMcpTools
    {
        private readonly McpOptions _options;

        public HttpSenderMcpTools(McpOptions options)
        {
            _options = options;
        }

        [McpServerTool, Description(McpMethodDescriptions.HttpSenderSchemeList)]
        public object HttpSenderSchemeList()
        {
            using (PipeInvoker invoker = CreateInvoker())
            {
                return new HttpSenderServiceClient(invoker).SchemeList();
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.HttpSenderSchemeCreate)]
        public object HttpSenderSchemeCreate(
            [Description("可选，方案名称。用于在方案列表中识别该 HTTP 发送任务；不传时服务端通常会生成默认名称。")]
            string schemeName = null,
            [Description("可选，循环模式，常见值为 ListLoop 或 OneLoop。用于控制方案内请求是循环列表发送还是单轮发送。")]
            string loopMode = null,
            [Description("可选，发送次数。<=0 通常表示无限次；具体含义会结合 loopMode 一起生效。")]
            int? sendNumber = null,
            [Description("可选，发送最小间隔，单位毫秒。用于控制两次发送之间的最小等待时间。")]
            int? sendIntervalMin = null,
            [Description("可选，发送最大间隔，单位毫秒。若与最小间隔同时提供，服务端通常会在区间内取值。")]
            int? sendIntervalMax = null)
        {
            using (PipeInvoker invoker = CreateInvoker())
            {
                return new HttpSenderServiceClient(invoker).SchemeCreate(schemeName, loopMode, sendNumber, sendIntervalMin, sendIntervalMax);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.HttpSenderSchemeDelete)]
        public object HttpSenderSchemeDelete(
            [Description("必填，要删除的方案 ID。建议先通过 http_sender.scheme.list 获取，避免按名称猜测目标方案。")]
            string schemeId)
        {
            using (PipeInvoker invoker = CreateInvoker())
            {
                return new HttpSenderServiceClient(invoker).SchemeDelete(schemeId);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.HttpSenderSchemeRename)]
        public object HttpSenderSchemeRename(
            [Description("必填，要重命名的方案 ID。用于精确定位现有 HTTP 发送方案。")]
            string schemeId,
            [Description("必填，新方案名称。只修改显示名称，不会改变方案中的请求内容和循环配置。")]
            string newSchemeName)
        {
            using (PipeInvoker invoker = CreateInvoker())
            {
                return new HttpSenderServiceClient(invoker).SchemeRename(schemeId, newSchemeName);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.HttpSenderSchemeClone)]
        public object HttpSenderSchemeClone(
            [Description("必填，要复制的源方案 ID。复制时会连同其中全部请求项一起复制。")]
            string schemeId,
            [Description("可选，复制后的新方案名称。不传时系统通常会自动生成带“复制”含义的新名称。")]
            string newSchemeName = null)
        {
            using (PipeInvoker invoker = CreateInvoker())
            {
                return new HttpSenderServiceClient(invoker).SchemeClone(schemeId, newSchemeName);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.HttpSenderPacketList)]
        public object HttpSenderPacketList(
            [Description("必填，要查看的方案 ID。用于返回该方案下全部请求项及其顺序、勾选状态等信息。")]
            string schemeId)
        {
            using (PipeInvoker invoker = CreateInvoker())
            {
                return new HttpSenderServiceClient(invoker).PacketList(schemeId);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.HttpSenderPacketAdd)]
        public object HttpSenderPacketAdd(
            [Description("必填，目标方案 ID。新请求会被添加到该 HTTP 发送方案中。")]
            string schemeId,
            [Description("可选，请求备注。用于在方案列表中区分请求用途，例如“登录接口”“刷新令牌”。")]
            string memo = null,
            [Description("可选，完整原始 HTTP 请求文本。若提供，通常可直接构造完整请求，不必再分别传 method、url、headers、body。")]
            string rawRequest = null,
            [Description("可选，请求方法。未提供 rawRequest 时可用，常见值如 GET、POST、PUT、DELETE。")]
            string requestMethod = null,
            [Description("可选，请求 URL，必须是 http:// 或 https://。未提供 rawRequest 时，通常需与 requestMethod 一起构造请求。")]
            string url = null,
            [Description("可选，请求协议版本，例如 HTTP/1.1。仅在自行构造请求时通常有意义。")]
            string proto = null,
            [Description("可选，请求头文本。通常使用多行 Header 文本格式，例如 Content-Type、Authorization 等。")]
            string headers = null,
            [Description("可选，请求体文本，通常按 UTF-8 编码处理。适合表单、JSON、XML 等文本请求体。")]
            string bodyText = null,
            [Description("可选，排序号。用于控制该请求在方案中的显示顺序，某些模式下也可能影响发送顺序。")]
            int? sortId = null,
            [Description("可选，是否勾选发送。true 表示该请求默认参与方案执行，false 表示先保留但不发送。")]
            bool? isSelect = null,
            [Description("可选，请求自身循环次数。用于控制该请求在方案执行中的单项重复次数。")]
            int? loops = null,
            [Description("可选，从抓包导入时使用的 GUID。适合从已抓到的 HTTP/HTTPS 封包稳定导入请求。")]
            string guid = null,
            [Description("可选，从抓包导入时使用的列表索引，从 1 开始。仅在当前封包列表稳定时适合使用，通常不如 guid 稳定。")]
            int? index = null)
        {
            using (PipeInvoker invoker = CreateInvoker())
            {
                return new HttpSenderServiceClient(invoker).PacketAdd(schemeId, memo, rawRequest, requestMethod, url, proto, headers, bodyText, sortId, isSelect, loops, guid, index);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.HttpSenderPacketUpdate)]
        public object HttpSenderPacketUpdate(
            [Description("必填，所属方案 ID。用于定位该请求所在的 HTTP 发送方案。")]
            string schemeId,
            [Description("必填，要更新的请求 ID。建议先通过 http_sender.packet.list 获取。")]
            string packetId,
            [Description("可选，请求备注。用于更新该请求在列表中的说明文字或用途标识。")]
            string memo = null,
            [Description("可选，完整原始 HTTP 请求文本。若提供，通常可整体覆盖请求内容。")]
            string rawRequest = null,
            [Description("可选，请求方法。未提供 rawRequest 时可单独更新方法，例如 GET、POST。")]
            string requestMethod = null,
            [Description("可选，请求 URL，必须是 http:// 或 https://。未提供 rawRequest 时可单独更新。")]
            string url = null,
            [Description("可选，请求协议版本，例如 HTTP/1.1。用于自行维护请求行版本。")]
            string proto = null,
            [Description("可选，请求头文本。适合更新 Authorization、Content-Type、自定义 Header 等。")]
            string headers = null,
            [Description("可选，请求体文本，通常按 UTF-8 编码处理。适合更新 JSON、表单或 XML 内容。")]
            string bodyText = null,
            [Description("可选，排序号。可用于调整该请求在方案中的位置。")]
            int? sortId = null,
            [Description("可选，是否勾选发送。用于控制该请求是否参与方案执行。")]
            bool? isSelect = null,
            [Description("可选，请求自身循环次数。用于更新该请求的单项重复发送次数。")]
            int? loops = null,
            [Description("可选，从抓包导入时使用的 GUID。若希望用现有抓包内容覆盖请求，可提供该值。")]
            string guid = null,
            [Description("可选，从抓包导入时使用的列表索引，从 1 开始。用于按当前封包列表位置导入或覆盖请求。")]
            int? index = null)
        {
            using (PipeInvoker invoker = CreateInvoker())
            {
                return new HttpSenderServiceClient(invoker).PacketUpdate(schemeId, packetId, memo, rawRequest, requestMethod, url, proto, headers, bodyText, sortId, isSelect, loops, guid, index);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.HttpSenderPacketDelete)]
        public object HttpSenderPacketDelete(
            [Description("必填，所属方案 ID。用于定位要删除请求所在的方案。")]
            string schemeId,
            [Description("必填，要删除的请求 ID。删除后该请求将不再出现在方案中。")]
            string packetId)
        {
            using (PipeInvoker invoker = CreateInvoker())
            {
                return new HttpSenderServiceClient(invoker).PacketDelete(schemeId, packetId);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.HttpSenderPacketClone)]
        public object HttpSenderPacketClone(
            [Description("必填，所属方案 ID。用于确定请求复制后仍保存在哪个方案中。")]
            string schemeId,
            [Description("必填，要复制的请求 ID。复制后通常会生成新的 packetId。")]
            string packetId)
        {
            using (PipeInvoker invoker = CreateInvoker())
            {
                return new HttpSenderServiceClient(invoker).PacketClone(schemeId, packetId);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.HttpSenderStart)]
        public object HttpSenderStart(
            [Description("必填，要启动执行的方案 ID。调用前通常应先确认方案中已有可发送请求。")]
            string schemeId)
        {
            using (PipeInvoker invoker = CreateInvoker())
            {
                return new HttpSenderServiceClient(invoker).Start(schemeId);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.HttpSenderStop)]
        public object HttpSenderStop()
        {
            using (PipeInvoker invoker = CreateInvoker())
            {
                return new HttpSenderServiceClient(invoker).Stop();
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.HttpSenderStatus)]
        public object HttpSenderStatus()
        {
            using (PipeInvoker invoker = CreateInvoker())
            {
                return new HttpSenderServiceClient(invoker).Status();
            }
        }

        private PipeInvoker CreateInvoker()
        {
            PipeInvoker invoker = new PipeInvoker(_options.PipeName, _options.ServerName);
            invoker.Connect(_options.TimeoutMilliseconds);
            return invoker;
        }
    }
}
