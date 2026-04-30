using Fatbeans.MCP.Client.Configuration;
using Fatbeans.MCP.Client.Features.Mcp;
using Fatbeans.MCP.Client.Infrastructure.Pipe;
using ModelContextProtocol.Server;
using System.ComponentModel;

namespace Fatbeans.MCP.Client.Features.SenderFeature
{
    [McpServerToolType]
    public sealed class SenderMcpTools
    {
        private readonly McpOptions _options;

        public SenderMcpTools(McpOptions options)
        {
            _options = options;
        }

        [McpServerTool, Description(McpMethodDescriptions.SenderSchemeList)]
        public object SenderSchemeList()
        {
            using (PipeInvoker invoker = CreateInvoker())
            {
                return new SenderServiceClient(invoker).SchemeList();
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.SenderSchemeCreate)]
        public object SenderSchemeCreate(
            [Description("可选，方案名称。用于在方案列表中识别该发送任务；不传时服务端通常会生成默认名称。")]
            string schemeName = null,
            [Description("可选，循环模式，常见值为 ListLoop 或 OneLoop。用于控制方案内封包的循环发送方式。")]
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
                return new SenderServiceClient(invoker).SchemeCreate(schemeName, loopMode, sendNumber, sendIntervalMin, sendIntervalMax);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.SenderSchemeDelete)]
        public object SenderSchemeDelete(
            [Description("必填，要删除的方案 ID。建议先通过 sender.scheme.list 获取，避免按名称猜测目标方案。")]
            string schemeId)
        {
            using (PipeInvoker invoker = CreateInvoker())
            {
                return new SenderServiceClient(invoker).SchemeDelete(schemeId);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.SenderSchemeRename)]
        public object SenderSchemeRename(
            [Description("必填，要重命名的方案 ID。用于精确定位现有发送方案。")]
            string schemeId,
            [Description("必填，新方案名称。只修改显示名称，不会改变方案中的封包内容和循环配置。")]
            string newSchemeName)
        {
            using (PipeInvoker invoker = CreateInvoker())
            {
                return new SenderServiceClient(invoker).SchemeRename(schemeId, newSchemeName);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.SenderSchemeClone)]
        public object SenderSchemeClone(
            [Description("必填，要复制的源方案 ID。复制时会连同其中全部封包内容一起复制。")]
            string schemeId,
            [Description("可选，复制后的新方案名称。不传时系统通常会自动生成带“复制”含义的新名称。")]
            string newSchemeName = null)
        {
            using (PipeInvoker invoker = CreateInvoker())
            {
                return new SenderServiceClient(invoker).SchemeClone(schemeId, newSchemeName);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.SenderPacketList)]
        public object SenderPacketList(
            [Description("必填，要查看的方案 ID。用于返回该方案下全部封包项及其顺序、勾选状态等信息。")]
            string schemeId)
        {
            using (PipeInvoker invoker = CreateInvoker())
            {
                return new SenderServiceClient(invoker).PacketList(schemeId);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.SenderPacketAdd)]
        public object SenderPacketAdd(
            [Description("必填，目标方案 ID。新封包会被添加到该发送方案中。")]
            string schemeId,
            [Description("可选，封包备注。用于在列表中区分该发送项用途，例如“登录包”“心跳包”。")]
            string memo = null,
            [Description("可选，是否为 HEX 数据。true 时通常按十六进制文本解释内容，false 时按原始或文本数据处理。")]
            bool? isHex = null,
            [Description("可选，原始 data。适合直接传已有的原始字符串形式内容。")]
            string data = null,
            [Description("可选，HEX 数据。例如 0A FF E8 D6。适合二进制发送场景。")]
            string hexData = null,
            [Description("可选，文本数据。适合普通文本消息，通常会由服务端按既定编码转换。")]
            string textData = null,
            [Description("可选，排序号。用于控制该封包在方案中的显示顺序，某些模式下也可能影响发送顺序。")]
            int? sortId = null,
            [Description("可选，是否勾选发送。true 表示该封包默认参与方案执行，false 表示先保留但不发送。")]
            bool? isSelect = null,
            [Description("可选，循环次数。用于控制该封包在方案执行中的单项重复次数。")]
            int? loops = null,
            [Description("可选，步进规则 JSON 数组。用于发送前对指定字节范围做递增、随机或取值器联动替换。")]
            string advStepRuleJson = null)
        {
            using (PipeInvoker invoker = CreateInvoker())
            {
                return new SenderServiceClient(invoker).PacketAdd(schemeId, null, sortId, isSelect, memo, isHex, data, hexData, textData, loops, advStepRuleJson);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.SenderPacketUpdate)]
        public object SenderPacketUpdate(
            [Description("必填，所属方案 ID。用于定位该封包所在的发送方案。")]
            string schemeId,
            [Description("必填，要更新的封包 ID。建议先通过 sender.packet.list 获取。")]
            string packetId,
            [Description("可选，封包备注。用于更新该发送项在列表中的说明文字。")]
            string memo = null,
            [Description("可选，是否为 HEX 数据。用于调整当前封包内容的解释方式。")]
            bool? isHex = null,
            [Description("可选，原始 data。可用于整体更新该封包的原始内容。")]
            string data = null,
            [Description("可选，HEX 数据。适合将该发送项更新为新的十六进制内容。")]
            string hexData = null,
            [Description("可选，文本数据。适合更新为新的文本消息内容。")]
            string textData = null,
            [Description("可选，排序号。可用于调整该封包在方案中的位置。")]
            int? sortId = null,
            [Description("可选，是否勾选发送。用于控制该封包是否参与方案执行。")]
            bool? isSelect = null,
            [Description("可选，循环次数。用于更新该封包的单项重复发送次数。")]
            int? loops = null,
            [Description("可选，步进规则 JSON 数组。用于更新发送前的动态替换规则。")]
            string advStepRuleJson = null)
        {
            using (PipeInvoker invoker = CreateInvoker())
            {
                return new SenderServiceClient(invoker).PacketUpdate(schemeId, packetId, sortId, isSelect, memo, isHex, data, hexData, textData, loops, advStepRuleJson);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.SenderPacketDelete)]
        public object SenderPacketDelete(
            [Description("必填，所属方案 ID。用于定位要删除封包所在的方案。")]
            string schemeId,
            [Description("必填，要删除的封包 ID。删除后该封包将不再出现在方案中。")]
            string packetId)
        {
            using (PipeInvoker invoker = CreateInvoker())
            {
                return new SenderServiceClient(invoker).PacketDelete(schemeId, packetId);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.SenderPacketClone)]
        public object SenderPacketClone(
            [Description("必填，所属方案 ID。用于确定封包复制后仍保存在哪个方案中。")]
            string schemeId,
            [Description("必填，要复制的封包 ID。复制后通常会生成新的 packetId。")]
            string packetId)
        {
            using (PipeInvoker invoker = CreateInvoker())
            {
                return new SenderServiceClient(invoker).PacketClone(schemeId, packetId);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.SenderPacketAddFromPacket)]
        public object SenderPacketAddFromPacket(
            [Description("必填，目标方案 ID。抓包导入后的发送项会被添加到该方案中。")]
            string schemeId,
            [Description("可选，抓包 GUID。适合在封包列表可能变化时稳定定位要导入的封包。")]
            string guid = null,
            [Description("可选，抓包列表索引，从 1 开始。仅在当前列表稳定时适合使用，通常不如 guid 稳定。")]
            int? index = null)
        {
            using (PipeInvoker invoker = CreateInvoker())
            {
                return new SenderServiceClient(invoker).PacketAddFromPacket(schemeId, guid, index);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.SenderStart)]
        public object SenderStart(
            [Description("必填，要启动执行的方案 ID。调用前通常应先确认方案中已有可发送封包。")]
            string schemeId,
            [Description("必填，协议：Tcp、Udp、WebSocket。决定发送上下文和目标定位方式。")]
            string protocol,
            [Description("可选，目标 Key。TCP 或 WebSocket 发送时通常应先通过目标列表接口获取。")]
            string targetKey = null,
            [Description("可选，发送方向，1=客户端，2=服务器。用于指定向哪一侧发送数据。")]
            int? sendTarget = null,
            [Description("可选，源 IP。UDP 发送时可直接指定。")]
            string srcIP = null,
            [Description("可选，源端口。UDP 发送时可直接指定。")]
            int? srcPort = null,
            [Description("可选，目标 IP。UDP 发送时可直接指定。")]
            string dstIP = null,
            [Description("可选，目标端口。UDP 发送时可直接指定。")]
            int? dstPort = null,
            [Description("可选，WebSocket URL。某些 WebSocket 发送场景下可用于补充或定位目标上下文。")]
            string url = null)
        {
            using (PipeInvoker invoker = CreateInvoker())
            {
                return new SenderServiceClient(invoker).Start(schemeId, protocol, targetKey, sendTarget, srcIP, srcPort, dstIP, dstPort, url);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.SenderStop)]
        public object SenderStop()
        {
            using (PipeInvoker invoker = CreateInvoker())
            {
                return new SenderServiceClient(invoker).Stop();
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.SenderStatus)]
        public object SenderStatus()
        {
            using (PipeInvoker invoker = CreateInvoker())
            {
                return new SenderServiceClient(invoker).Status();
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.SenderTargetTcpList)]
        public object SenderTargetTcpList()
        {
            using (PipeInvoker invoker = CreateInvoker())
            {
                return new SenderServiceClient(invoker).TargetTcpList();
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.SenderTargetTcpClear)]
        public object SenderTargetTcpClear()
        {
            using (PipeInvoker invoker = CreateInvoker())
            {
                return new SenderServiceClient(invoker).TargetTcpClear();
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.SenderTargetUdpSet)]
        public object SenderTargetUdpSet(
            [Description("必填，源 IP。用于确定 UDP 发送上下文中的源地址。")]
            string srcIP,
            [Description("必填，源端口。用于确定 UDP 发送上下文中的源端口。")]
            int srcPort,
            [Description("必填，目标 IP。用于确定要发送到的 UDP 目标地址。")]
            string dstIP,
            [Description("必填，目标端口。用于确定要发送到的 UDP 目标端口。")]
            int dstPort,
            [Description("可选，发送方向，1=客户端，2=服务器。用于标识从哪一侧视角发送。")]
            int? sendTarget = null)
        {
            using (PipeInvoker invoker = CreateInvoker())
            {
                return new SenderServiceClient(invoker).TargetUdpSet(srcIP, srcPort, dstIP, dstPort, sendTarget);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.SenderTargetWebSocketList)]
        public object SenderTargetWebSocketList()
        {
            using (PipeInvoker invoker = CreateInvoker())
            {
                return new SenderServiceClient(invoker).TargetWebSocketList();
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.SenderTargetWebSocketClear)]
        public object SenderTargetWebSocketClear()
        {
            using (PipeInvoker invoker = CreateInvoker())
            {
                return new SenderServiceClient(invoker).TargetWebSocketClear();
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
