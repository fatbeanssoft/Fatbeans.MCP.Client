using Fatbeans.MCP.Client.Configuration;
using Fatbeans.MCP.Client.Features.CaptureFeature;
using Fatbeans.MCP.Client.Features.HttpSenderFeature;
using Fatbeans.MCP.Client.Features.ArchiveFeature;
using Fatbeans.MCP.Client.Features.InterceptFeature;
using Fatbeans.MCP.Client.Features.ModifyFeature;
using Fatbeans.MCP.Client.Features.PacketFeature;
using Fatbeans.MCP.Client.Features.ProxyFeature;
using Fatbeans.MCP.Client.Features.RedirectFeature;
using Fatbeans.MCP.Client.Features.ResponserFeature;
using Fatbeans.MCP.Client.Features.SystemFeature;
using Fatbeans.MCP.Client.Features.ToolboxFeature;
using Fatbeans.MCP.Client.Features.ValueFeature;
using Fatbeans.MCP.Client.Infrastructure.Pipe;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ModelContextProtocol.Server;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.ComponentModel;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace Fatbeans.MCP.Client.Features.Mcp
{
    internal static class McpServerHost
    {
        internal static Task RunAsync(McpOptions options, CancellationToken cancellationToken = default)
        {
            HostApplicationBuilder builder = Host.CreateApplicationBuilder();
            builder.Logging.ClearProviders();
            builder.Services.AddSingleton(options);
            var mcpBuilder = builder.Services
                .AddMcpServer()
                .WithStdioServerTransport();

            if (options.CompactToolMode)
            {
                mcpBuilder.WithTools<CompactMcpTools>();
            }
            else
            {
                mcpBuilder
                    .WithTools<PipeMcpTools>()
                    .WithTools<HttpSenderMcpTools>()
                    .WithTools<ValueMcpTools>()
                    .WithTools<ProxyMcpTools>()
                    .WithTools<RedirectMcpTools>()
                    .WithTools<ToolboxMcpTools>();
            }

            IHost host = builder.Build();
            return host.RunAsync(cancellationToken);
        }
    }

    [McpServerToolType]
    public sealed class CompactMcpTools
    {
        private readonly PipeMcpTools _pipeTools;

        public CompactMcpTools(McpOptions options)
        {
            _pipeTools = new PipeMcpTools(options);
        }

        [McpServerTool, Description(McpMethodDescriptions.SystemPing)]
        public object SystemPing()
        {
            return _pipeTools.SystemPing();
        }

        [McpServerTool, Description(McpMethodDescriptions.SystemVersion)]
        public object SystemVersion()
        {
            return _pipeTools.SystemVersion();
        }

        [McpServerTool, Description(McpMethodDescriptions.SystemStatus)]
        public object SystemStatus()
        {
            return _pipeTools.SystemStatus();
        }

        [McpServerTool, Description(McpMethodDescriptions.SystemModeGet)]
        public object SystemModeGet()
        {
            return _pipeTools.SystemModeGet();
        }

        [McpServerTool, Description(McpMethodDescriptions.SystemLogsGet)]
        public object SystemLogsGet(
            [Description("可选，指定返回最近多少行日志；不传时使用默认行数。")] int? lines = null)
        {
            return _pipeTools.SystemLogsGet(lines);
        }

        [McpServerTool, Description(McpMethodDescriptions.ListMethods)]
        public object ListMethods()
        {
            return _pipeTools.ListMethods();
        }

        [McpServerTool, Description(McpMethodDescriptions.GetMethodHelp)]
        public object GetMethodHelp(
            [Description("可选，指定要查询帮助的方法名，例如 system.ping；不传时返回总览帮助。")] string method = null)
        {
            return _pipeTools.GetMethodHelp(method);
        }

        [McpServerTool, Description(McpMethodDescriptions.PipeInvoke)]
        public object PipeInvoke(
            [Description("必填，要调用的 Pipe 方法名，例如 system.status 或 capture.start。")] string method,
            [Description("可选，作为请求参数传入的 JSON 对象。兼容两种传法：1）JSON 对象字符串；2）直接传 JSON 对象。")] JsonElement? parametersJson = null)
        {
            return _pipeTools.PipeInvoke(method, parametersJson);
        }
    }

    [McpServerToolType]
    public sealed class PipeMcpTools
    {
        private readonly McpOptions _options;

        public PipeMcpTools(McpOptions options)
        {
            _options = options;
        }

        [McpServerTool, Description(McpMethodDescriptions.SystemPing)]
        public object SystemPing()
        {
            using (PipeInvoker pipeInvoker = CreateInvoker())
            {
                SystemServiceClient systemClient = new SystemServiceClient(pipeInvoker);
                return NormalizeToolResult(systemClient.Ping());
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.SystemVersion)]
        public object SystemVersion()
        {
            using (PipeInvoker pipeInvoker = CreateInvoker())
            {
                SystemServiceClient systemClient = new SystemServiceClient(pipeInvoker);
                return NormalizeToolResult(systemClient.Version());
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.SystemStatus)]
        public object SystemStatus()
        {
            using (PipeInvoker pipeInvoker = CreateInvoker())
            {
                SystemServiceClient systemClient = new SystemServiceClient(pipeInvoker);
                return NormalizeToolResult(systemClient.Status());
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.SystemModeGet)]
        public object SystemModeGet()
        {
            using (PipeInvoker pipeInvoker = CreateInvoker())
            {
                SystemServiceClient systemClient = new SystemServiceClient(pipeInvoker);
                return NormalizeToolResult(systemClient.ModeGet());
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.SystemLogsGet)]
        public object SystemLogsGet(
            [Description("可选，指定返回最近多少行日志；不传时使用默认行数。")]
            int? lines = null)
        {
            using (PipeInvoker pipeInvoker = CreateInvoker())
            {
                SystemServiceClient systemClient = new SystemServiceClient(pipeInvoker);
                return systemClient.LogsGet(lines);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.CaptureStart)]
        public object CaptureStart()
        {
            using (PipeInvoker pipeInvoker = CreateInvoker())
            {
                CaptureServiceClient captureClient = new CaptureServiceClient(pipeInvoker);
                return captureClient.Start();
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.CaptureStop)]
        public object CaptureStop()
        {
            using (PipeInvoker pipeInvoker = CreateInvoker())
            {
                CaptureServiceClient captureClient = new CaptureServiceClient(pipeInvoker);
                return captureClient.Stop();
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.CapturePause)]
        public object CapturePause()
        {
            using (PipeInvoker pipeInvoker = CreateInvoker())
            {
                CaptureServiceClient captureClient = new CaptureServiceClient(pipeInvoker);
                return captureClient.Pause();
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.CaptureResume)]
        public object CaptureResume()
        {
            using (PipeInvoker pipeInvoker = CreateInvoker())
            {
                CaptureServiceClient captureClient = new CaptureServiceClient(pipeInvoker);
                return captureClient.Resume();
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.CaptureReset)]
        public object CaptureReset()
        {
            using (PipeInvoker pipeInvoker = CreateInvoker())
            {
                CaptureServiceClient captureClient = new CaptureServiceClient(pipeInvoker);
                return captureClient.Reset();
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.CaptureClear)]
        public object CaptureClear()
        {
            using (PipeInvoker pipeInvoker = CreateInvoker())
            {
                CaptureServiceClient captureClient = new CaptureServiceClient(pipeInvoker);
                return captureClient.Clear();
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.CaptureStatus)]
        public object CaptureStatus()
        {
            using (PipeInvoker pipeInvoker = CreateInvoker())
            {
                CaptureServiceClient captureClient = new CaptureServiceClient(pipeInvoker);
                return captureClient.Status();
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.CaptureConfigList)]
        public object CaptureConfigList()
        {
            using (PipeInvoker pipeInvoker = CreateInvoker())
            {
                CaptureServiceClient captureClient = new CaptureServiceClient(pipeInvoker);
                return captureClient.ConfigList();
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.CaptureConfigSelect)]
        public object CaptureConfigSelect(
            [Description("可选，抓包配置 ID；传入后会优先按配置 ID 查找。")]
            string configId = null,
            [Description("可选，抓包配置名称；当未提供 configId 时可按名称查找。")]
            string configName = null)
        {
            using (PipeInvoker pipeInvoker = CreateInvoker())
            {
                CaptureServiceClient captureClient = new CaptureServiceClient(pipeInvoker);
                return captureClient.ConfigSelect(configId, configName);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.CaptureConfigCreate)]
        public object CaptureConfigCreate(
            [Description("可选，新配置名称；不传时使用默认名称。")]
            string configName = null,
            [Description("可选，自定义抓包表达式。支持使用 and、or、括号进行组合；支持比较运算符 ==、!=、<、<=、>、>=；支持函数 Contains(...)、!Contains(...)、Regular(...)、!Regular(...)。常见字段包括 ip.SrcAddr、tcp.SrcPort、ip.DstAddr、tcp.DstPort、udp.SrcPort、udp.DstPort、URL、RequestMethod、RequestBodyText、ResponseBodyText。示例：tcp.SrcPort == 8089 or tcp.DstPort == 8089；Contains(RequestBodyText, \"token=\")；Regular(ResponseBodyText, \"id=(\\d+)\")。")]
            string expression = null,
            [Description("可选，抓包范围类型，例如 All、OnlySend、OnlyRev、CustomCondition。")]
            string rangeType = null,
            [Description("可选，是否启用 TCP 抓包。")]
            bool? tcp = null,
            [Description("可选，是否启用 UDP 抓包。")]
            bool? udp = null,
            [Description("可选，是否启用 IPv6 抓包。")]
            bool? ipv6 = null,
            [Description("可选，是否启用 ICMP 抓包。")]
            bool? icmp = null,
            [Description("可选，是否启用 WebSocket 抓包。")]
            bool? webSocket = null,
            [Description("可选，是否启用 HTTP/HTTPS 抓包。")]
            bool? http = null,
            [Description("可选，创建后是否自动切换为当前配置；不传时默认自动切换。")]
            bool? selectAfterCreate = null)
        {
            using (PipeInvoker pipeInvoker = CreateInvoker())
            {
                CaptureServiceClient captureClient = new CaptureServiceClient(pipeInvoker);
                return captureClient.ConfigCreate(configName, expression, rangeType, tcp, udp, ipv6, icmp, webSocket, http, selectAfterCreate);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.CaptureConfigGet)]
        public object CaptureConfigGet()
        {
            using (PipeInvoker pipeInvoker = CreateInvoker())
            {
                CaptureServiceClient captureClient = new CaptureServiceClient(pipeInvoker);
                return captureClient.ConfigGet();
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.CaptureTargetAll)]
        public object CaptureTargetAll()
        {
            using (PipeInvoker pipeInvoker = CreateInvoker())
            {
                CaptureServiceClient captureClient = new CaptureServiceClient(pipeInvoker);
                return captureClient.TargetAll();
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.CaptureTargetProcessIds)]
        public object CaptureTargetProcessIds(
            [Description("可选，一个或多个进程 PID。")]
            int[] processIds = null,
            [Description("可选，单个进程 PID；当未提供 processIds 时可使用该参数。")]
            int? processId = null)
        {
            using (PipeInvoker pipeInvoker = CreateInvoker())
            {
                CaptureServiceClient captureClient = new CaptureServiceClient(pipeInvoker);
                return captureClient.TargetProcessIds(processIds, processId);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.CaptureTargetProcessNames)]
        public object CaptureTargetProcessNames(
            [Description("可选，一个或多个进程名，不要带 .exe 扩展名。")]
            string[] processNames = null,
            [Description("可选，单个进程名；当未提供 processNames 时可使用该参数。")]
            string processName = null)
        {
            using (PipeInvoker pipeInvoker = CreateInvoker())
            {
                CaptureServiceClient captureClient = new CaptureServiceClient(pipeInvoker);
                return captureClient.TargetProcessNames(processNames, processName);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.CaptureTargetSelf)]
        public object CaptureTargetSelf()
        {
            using (PipeInvoker pipeInvoker = CreateInvoker())
            {
                CaptureServiceClient captureClient = new CaptureServiceClient(pipeInvoker);
                return captureClient.TargetSelf();
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.CaptureTargetLaunchAndStart)]
        public object CaptureTargetLaunchAndStart(
            [Description("必填，要启动的目标程序完整路径。")]
            string filePath,
            [Description("可选，启动目标程序时附带的命令行参数。")]
            string arguments = null)
        {
            using (PipeInvoker pipeInvoker = CreateInvoker())
            {
                CaptureServiceClient captureClient = new CaptureServiceClient(pipeInvoker);
                return captureClient.TargetLaunchAndStart(filePath, arguments);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.PacketList)]
        public object PacketList(
            [Description("可选，页码，从 1 开始；不传时使用默认页码。")]
            int? pageIndex = null,
            [Description("可选，每页返回的封包数量；不传时使用默认数量。")]
            int? pageSize = null)
        {
            using (PipeInvoker pipeInvoker = CreateInvoker())
            {
                PacketServiceClient packetClient = new PacketServiceClient(pipeInvoker);
                return packetClient.List(pageIndex, pageSize);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.PacketSummaryGet)]
        public object PacketSummaryGet(
            [Description("可选，封包 GUID；传入后会优先按 GUID 查找。")]
            string guid = null,
            [Description("可选，封包索引；当未提供 GUID 时可按当前列表索引查找。")]
            int? index = null)
        {
            using (PipeInvoker pipeInvoker = CreateInvoker())
            {
                PacketServiceClient packetClient = new PacketServiceClient(pipeInvoker);
                return packetClient.SummaryGet(guid, index);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.PacketSearch)]
        public object PacketSearch(
            [Description("必填，搜索内容，例如 token=、0AFFE8D6。")]
            string searchValue,
            [Description("可选，搜索类型，可用值包括 Text、Hex、HexRegularExpressions、TextRegularExpressions。")]
            string searchType = null,
            [Description("可选，从哪个列表索引开始搜索；不传时默认从 0 开始。")]
            int? startIndex = null,
            [Description("可选，是否全字匹配，仅 Text 搜索时有意义。")]
            bool? isMatchWord = null,
            [Description("可选，是否区分大小写。")]
            bool? isCaseSensitive = null)
        {
            using (PipeInvoker pipeInvoker = CreateInvoker())
            {
                PacketServiceClient packetClient = new PacketServiceClient(pipeInvoker);
                return packetClient.Search(searchValue, searchType, startIndex, isMatchWord, isCaseSensitive);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.PacketMemoGet)]
        public object PacketMemoGet(
            [Description("可选，单个封包 GUID；传入后会优先按 GUID 查找。")]
            string guid = null,
            [Description("可选，单个封包索引；当未提供 GUID 时可按当前列表索引查找。")]
            int? index = null,
            [Description("可选，多个封包 GUID。")]
            string[] guids = null,
            [Description("可选，多个封包索引。")]
            int[] indexes = null)
        {
            using (PipeInvoker pipeInvoker = CreateInvoker())
            {
                PacketServiceClient packetClient = new PacketServiceClient(pipeInvoker);
                return packetClient.MemoGet(guid, index, guids, indexes);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.PacketMemoSet)]
        public object PacketMemoSet(
            [Description("必填，要写入的备注文本。")]
            string memo,
            [Description("可选，单个封包 GUID；传入后会优先按 GUID 查找。")]
            string guid = null,
            [Description("可选，单个封包索引；当未提供 GUID 时可按当前列表索引查找。")]
            int? index = null,
            [Description("可选，多个封包 GUID。")]
            string[] guids = null,
            [Description("可选，多个封包索引。")]
            int[] indexes = null)
        {
            using (PipeInvoker pipeInvoker = CreateInvoker())
            {
                PacketServiceClient packetClient = new PacketServiceClient(pipeInvoker);
                return packetClient.MemoSet(memo, guid, index, guids, indexes);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.PacketResend)]
        public object PacketResend(
            [Description("可选，单个封包 GUID；传入后会优先按 GUID 查找。")]
            string guid = null,
            [Description("可选，单个封包索引；当未提供 GUID 时可按当前列表索引查找。")]
            int? index = null,
            [Description("可选，多个封包 GUID。")]
            string[] guids = null,
            [Description("可选，多个封包索引。")]
            int[] indexes = null)
        {
            using (PipeInvoker pipeInvoker = CreateInvoker())
            {
                PacketServiceClient packetClient = new PacketServiceClient(pipeInvoker);
                return packetClient.Resend(guid, index, guids, indexes);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.PacketModifyAndResend)]
        public object PacketModifyAndResend(
            [Description("可选，封包 GUID；传入后会优先按 GUID 查找。")]
            string guid = null,
            [Description("可选，封包索引；当未提供 GUID 时可按当前列表索引查找。")]
            int? index = null,
            [Description("可选，新的十六进制数据。适用于非 HTTP 的原始数据修改。")]
            string hexData = null,
            [Description("可选，新的 Base64 数据。适用于非 HTTP 的原始数据修改。")]
            string base64Data = null,
            [Description("可选，新的文本数据。适用于非 HTTP 的原始数据修改。")]
            string textData = null,
            [Description("可选，textData 或 requestBodyText 使用的编码名称，例如 UTF-8、GBK。")]
            string textEncoding = null,
            [Description("可选，HTTP/Https 请求的新方法，例如 GET、POST。")]
            string requestMethod = null,
            [Description("可选，HTTP/Https 请求的新 URL。")]
            string url = null,
            [Description("可选，HTTP/Https 请求头完整文本。")]
            string requestHeaders = null,
            [Description("可选，HTTP/Https 请求体新的十六进制数据。")]
            string requestBodyHex = null,
            [Description("可选，HTTP/Https 请求体新的 Base64 数据。")]
            string requestBodyBase64 = null,
            [Description("可选，HTTP/Https 请求体新的文本内容。")]
            string requestBodyText = null)
        {
            using (PipeInvoker pipeInvoker = CreateInvoker())
            {
                PacketServiceClient packetClient = new PacketServiceClient(pipeInvoker);
                return packetClient.ModifyAndResend(guid, index, hexData, base64Data, textData, textEncoding, requestMethod, url, requestHeaders, requestBodyHex, requestBodyBase64, requestBodyText);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.PacketConvert)]
        public object PacketConvert(
            [Description("必填，目标格式，例如 Hex、Base64、Text、CSharpArray。")]
            string format,
            [Description("可选，封包 GUID；传入后会优先按 GUID 查找。")]
            string guid = null,
            [Description("可选，封包索引；当未提供 GUID 时可按当前列表索引查找。")]
            int? index = null,
            [Description("可选，Text 格式转换时使用的编码名称，例如 UTF-8、GBK。")]
            string textEncoding = null)
        {
            using (PipeInvoker pipeInvoker = CreateInvoker())
            {
                PacketServiceClient packetClient = new PacketServiceClient(pipeInvoker);
                return packetClient.Convert(format, guid, index, textEncoding);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.PacketListNote)]
        public object PacketListNote(
            [Description("可选，封包 GUID；传入后会优先按 GUID 查找。")]
            string guid = null,
            [Description("可选，封包索引；当未提供 GUID 时可按当前列表索引查找。")]
            int? index = null)
        {
            using (PipeInvoker pipeInvoker = CreateInvoker())
            {
                PacketServiceClient packetClient = new PacketServiceClient(pipeInvoker);
                return packetClient.ListNote(guid, index);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.PacketEditNote)]
        public object PacketEditNote(
            [Description("必填，注释文本。")]
            string memo,
            [Description("必填，注释开始偏移。")]
            int startOffset,
            [Description("必填，注释结束偏移。")]
            int endOffset,
            [Description("可选，封包 GUID；传入后会优先按 GUID 查找。")]
            string guid = null,
            [Description("可选，封包索引；当未提供 GUID 时可按当前列表索引查找。")]
            int? index = null)
        {
            using (PipeInvoker pipeInvoker = CreateInvoker())
            {
                PacketServiceClient packetClient = new PacketServiceClient(pipeInvoker);
                return packetClient.EditNote(memo, startOffset, endOffset, guid, index);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.PacketDelNote)]
        public object PacketDelNote(
            [Description("必填，注释开始偏移。")]
            int startOffset,
            [Description("必填，注释结束偏移。")]
            int endOffset,
            [Description("可选，封包 GUID；传入后会优先按 GUID 查找。")]
            string guid = null,
            [Description("可选，封包索引；当未提供 GUID 时可按当前列表索引查找。")]
            int? index = null)
        {
            using (PipeInvoker pipeInvoker = CreateInvoker())
            {
                PacketServiceClient packetClient = new PacketServiceClient(pipeInvoker);
                return packetClient.DelNote(startOffset, endOffset, guid, index);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.PacketSetColor)]
        public object PacketSetColor(
            [Description("必填，颜色标识，0 表示默认颜色，1-8 表示不同颜色。")]
            int colorFlag,
            [Description("可选，单个封包 GUID；传入后会优先按 GUID 查找。")]
            string guid = null,
            [Description("可选，单个封包索引；当未提供 GUID 时可按当前列表索引查找。")]
            int? index = null,
            [Description("可选，多个封包 GUID。")]
            string[] guids = null,
            [Description("可选，多个封包索引。")]
            int[] indexes = null)

        {
            using (PipeInvoker pipeInvoker = CreateInvoker())
            {
                PacketServiceClient packetClient = new PacketServiceClient(pipeInvoker);
                return packetClient.SetColor(colorFlag, guid, index, guids, indexes);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.InterceptRuleList)]
        public object InterceptRuleList()
        {
            using (PipeInvoker pipeInvoker = CreateInvoker())
            {
                InterceptServiceClient interceptClient = new InterceptServiceClient(pipeInvoker);
                return interceptClient.RuleList();
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.InterceptRuleCreate)]
        public object InterceptRuleCreate(
            [Description("可选，规则 ID；不传时自动生成。")]
            string ruleId = null,
            [Description("可选，规则名称；不传时使用默认名称。")]
            string ruleName = null,
            [Description("必填，拦截条件表达式。")]
            string interceptExpression = null,
            [Description("可选，放行条件表达式。")]
            string passExpression = null,
            [Description("可选，是否创建后立即启用；不传时默认启用。")]
            bool? isEnable = null)
        {
            using (PipeInvoker pipeInvoker = CreateInvoker())
            {
                InterceptServiceClient interceptClient = new InterceptServiceClient(pipeInvoker);
                return interceptClient.RuleCreate(ruleName, interceptExpression, passExpression, isEnable, ruleId);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.InterceptRuleUpdate)]
        public object InterceptRuleUpdate(
            [Description("必填，要修改的规则 ID。")]
            string ruleId,
            [Description("可选，新的规则名称。")]
            string ruleName = null,
            [Description("可选，新的拦截条件表达式。")]
            string interceptExpression = null,
            [Description("可选，新的放行条件表达式；传空字符串可清空放行条件。")]
            string passExpression = null,
            [Description("可选，是否启用该规则。")]
            bool? isEnable = null)
        {
            using (PipeInvoker pipeInvoker = CreateInvoker())
            {
                InterceptServiceClient interceptClient = new InterceptServiceClient(pipeInvoker);
                return interceptClient.RuleUpdate(ruleId, ruleName, interceptExpression, passExpression, isEnable);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.InterceptRuleDelete)]
        public object InterceptRuleDelete(
            [Description("可选，单个规则 ID。")]
            string ruleId = null,
            [Description("可选，多个规则 ID。")]
            string[] ruleIds = null)
        {
            using (PipeInvoker pipeInvoker = CreateInvoker())
            {
                InterceptServiceClient interceptClient = new InterceptServiceClient(pipeInvoker);
                return interceptClient.RuleDelete(ruleId, ruleIds);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.InterceptRuleEnable)]
        public object InterceptRuleEnable(
            [Description("可选，单个规则 ID。")]
            string ruleId = null,
            [Description("可选，多个规则 ID。")]
            string[] ruleIds = null)
        {
            using (PipeInvoker pipeInvoker = CreateInvoker())
            {
                InterceptServiceClient interceptClient = new InterceptServiceClient(pipeInvoker);
                return interceptClient.RuleEnable(ruleId, ruleIds);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.InterceptRuleDisable)]
        public object InterceptRuleDisable(
            [Description("可选，单个规则 ID。")]
            string ruleId = null,
            [Description("可选，多个规则 ID。")]
            string[] ruleIds = null)
        {
            using (PipeInvoker pipeInvoker = CreateInvoker())
            {
                InterceptServiceClient interceptClient = new InterceptServiceClient(pipeInvoker);
                return interceptClient.RuleDisable(ruleId, ruleIds);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.InterceptRuleClone)]
        public object InterceptRuleClone(
            [Description("可选，单个规则 ID。")]
            string ruleId = null,
            [Description("可选，多个规则 ID。")]
            string[] ruleIds = null,
            [Description("可选，复制后的新规则名称；通常用于单条复制。")]
            string newRuleName = null)
        {
            using (PipeInvoker pipeInvoker = CreateInvoker())
            {
                InterceptServiceClient interceptClient = new InterceptServiceClient(pipeInvoker);
                return interceptClient.RuleClone(ruleId, ruleIds, newRuleName);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.ModifyRuleList)]
        public object ModifyRuleList()
        {
            using (PipeInvoker pipeInvoker = CreateInvoker())
            {
                ModifyServiceClient modifyClient = new ModifyServiceClient(pipeInvoker);
                return modifyClient.RuleList();
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.ModifyRuleCreate)]
        public object ModifyRuleCreate(
            [Description(McpMethodDescriptions.ModifyRuleRuleIdOptional)]
            string ruleId = null,
            [Description(McpMethodDescriptions.ModifyRuleRuleNameOptional)]
            string ruleName = null,
            [Description(McpMethodDescriptions.ModifyRuleSortIdOptional)]
            int? sortId = null,
            [Description(McpMethodDescriptions.ModifyRuleReplaceNumberOptional)]
            int? replaceNumber = null,
            [Description(McpMethodDescriptions.ModifyRuleCurrReplaceNumberOptional)]
            int? currReplaceNumber = null,
            [Description(McpMethodDescriptions.ModifyRuleIsEnableOptional)]
            bool? isEnable = null,
            [Description(McpMethodDescriptions.ModifyRuleRuleTypeOptional)]
            string ruleType = null,
            [Description(McpMethodDescriptions.ModifyRuleSearchTypeOptional)]
            string searchType = null,
            [Description(McpMethodDescriptions.ModifyRuleReplaceTypeOptional)]
            string replaceType = null,
            [Description(McpMethodDescriptions.ModifyRuleExpressionOptional)]
            string expression = null,
            [Description(McpMethodDescriptions.ModifyRuleSearchContentOptional)]
            string searchContent = null,
            [Description(McpMethodDescriptions.ModifyRuleReplaceContentOptional)]
            string replaceContent = null,
            [Description(McpMethodDescriptions.ModifyRuleGridJsonOptional)]
            string searchGridJson = null,
            [Description(McpMethodDescriptions.ModifyRuleGridJsonOptional)]
            string replaceGridJson = null,
            [Description(McpMethodDescriptions.ModifyRuleStepRuleJsonOptional)]
            string advStepRuleJson = null,
            [Description(McpMethodDescriptions.ModifyRuleGridJsonOptional)]
            string fullReplaceGridJson = null,
            [Description(McpMethodDescriptions.ModifyRuleStepRuleJsonOptional)]
            string fullAdvStepRuleJson = null,
            [Description(McpMethodDescriptions.ModifyRuleGridJsonOptional)]
            string wpeSearchGridJson = null,
            [Description(McpMethodDescriptions.ModifyRuleGridJsonOptional)]
            string wpeReplaceGridJson = null,
            [Description(McpMethodDescriptions.ModifyRuleStepRuleJsonOptional)]
            string wpeAdvStepRuleJson = null,
            [Description(McpMethodDescriptions.ModifyRuleGridJsonOptional)]
            string wpeSearchGridExcludeJson = null,
            [Description(McpMethodDescriptions.ModifyRuleWpeChkHeadOptional)]
            bool? wpeChkHead = null,
            [Description(McpMethodDescriptions.ModifyRuleWpeTxtHeadHexOptional)]
            string wpeTxtHeadHex = null,
            [Description(McpMethodDescriptions.ModifyRuleWpeChkPacketLenOptional)]
            bool? wpeChkPacketLen = null,
            [Description(McpMethodDescriptions.ModifyRuleWpeTxtMinPacketLenOptional)]
            int? wpeTxtMinPacketLen = null,
            [Description(McpMethodDescriptions.ModifyRuleWpeTxtMaxPacketLenOptional)]
            int? wpeTxtMaxPacketLen = null,
            [Description(McpMethodDescriptions.ModifyRuleWpeChkSrcIPOptional)]
            bool? wpeChkSrcIP = null,
            [Description(McpMethodDescriptions.ModifyRuleWpeTxtSrcIPOptional)]
            string wpeTxtSrcIP = null,
            [Description(McpMethodDescriptions.ModifyRuleWpeChkDstIPOptional)]
            bool? wpeChkDstIP = null,
            [Description(McpMethodDescriptions.ModifyRuleWpeTxtDstIPOptional)]
            string wpeTxtDstIP = null,
            [Description(McpMethodDescriptions.ModifyRuleWpeChkSrcPortOptional)]
            bool? wpeChkSrcPort = null,
            [Description(McpMethodDescriptions.ModifyRuleWpeTxtSrcPortOptional)]
            int? wpeTxtSrcPort = null,
            [Description(McpMethodDescriptions.ModifyRuleWpeChkDstPortOptional)]
            bool? wpeChkDstPort = null,
            [Description(McpMethodDescriptions.ModifyRuleWpeTxtDstPortOptional)]
            int? wpeTxtDstPort = null,
            [Description(McpMethodDescriptions.ModifyRuleWpeTxtSearchHexOptional)]
            string wpeTxtSearchHex = null,
            [Description(McpMethodDescriptions.ModifyRuleWpeRbModifyLocationOptional)]
            string wpeRbModifyLocation = null,
            [Description(McpMethodDescriptions.ModifyRuleWpetxtModifyLocation2OffsetOptional)]
            int? wpetxtModifyLocation2Offset = null,
            [Description(McpMethodDescriptions.ModifyRuleWpeIsOnlyReplaceOneOptional)]
            bool? wpeIsOnlyReplaceOne = null,
            [Description(McpMethodDescriptions.ModifyRuleWpeChkHeadExcludeOptional)]
            bool? wpeChkHeadExclude = null,
            [Description(McpMethodDescriptions.ModifyRuleWpeTxtHeadHexExcludeOptional)]
            string wpeTxtHeadHexExclude = null,
            [Description(McpMethodDescriptions.ModifyRuleWpeChkPacketLenExcludeOptional)]
            bool? wpeChkPacketLenExclude = null,
            [Description(McpMethodDescriptions.ModifyRuleWpeTxtMinPacketLenExcludeOptional)]
            int? wpeTxtMinPacketLenExclude = null,
            [Description(McpMethodDescriptions.ModifyRuleWpeTxtMaxPacketLenExcludeOptional)]
            int? wpeTxtMaxPacketLenExclude = null,
            [Description(McpMethodDescriptions.ModifyRuleWpeChkSrcIPExcludeOptional)]
            bool? wpeChkSrcIPExclude = null,
            [Description(McpMethodDescriptions.ModifyRuleWpeTxtSrcIPExcludeOptional)]
            string wpeTxtSrcIPExclude = null,
            [Description(McpMethodDescriptions.ModifyRuleWpeChkDstIPExcludeOptional)]
            bool? wpeChkDstIPExclude = null,
            [Description(McpMethodDescriptions.ModifyRuleWpeTxtDstIPExcludeOptional)]
            string wpeTxtDstIPExclude = null,
            [Description(McpMethodDescriptions.ModifyRuleWpeChkSrcPortExcludeOptional)]
            bool? wpeChkSrcPortExclude = null,
            [Description(McpMethodDescriptions.ModifyRuleWpeTxtSrcPortExcludeOptional)]
            int? wpeTxtSrcPortExclude = null,
            [Description(McpMethodDescriptions.ModifyRuleWpeChkDstPortExcludeOptional)]
            bool? wpeChkDstPortExclude = null,
            [Description(McpMethodDescriptions.ModifyRuleWpeTxtDstPortExcludeOptional)]
            int? wpeTxtDstPortExclude = null)
        {
            using (PipeInvoker pipeInvoker = CreateInvoker())
            {
                ModifyServiceClient modifyClient = new ModifyServiceClient(pipeInvoker);
                return modifyClient.RuleCreate(ruleId, ruleName, sortId, replaceNumber, currReplaceNumber, isEnable, ruleType, searchType, replaceType, expression, searchContent, replaceContent, searchGridJson, replaceGridJson, advStepRuleJson, fullReplaceGridJson, fullAdvStepRuleJson, wpeSearchGridJson, wpeReplaceGridJson, wpeAdvStepRuleJson, wpeSearchGridExcludeJson, wpeChkHead, wpeTxtHeadHex, wpeChkPacketLen, wpeTxtMinPacketLen, wpeTxtMaxPacketLen, wpeChkSrcIP, wpeTxtSrcIP, wpeChkDstIP, wpeTxtDstIP, wpeChkSrcPort, wpeTxtSrcPort, wpeChkDstPort, wpeTxtDstPort, wpeTxtSearchHex, wpeRbModifyLocation, wpetxtModifyLocation2Offset, wpeIsOnlyReplaceOne, wpeChkHeadExclude, wpeTxtHeadHexExclude, wpeChkPacketLenExclude, wpeTxtMinPacketLenExclude, wpeTxtMaxPacketLenExclude, wpeChkSrcIPExclude, wpeTxtSrcIPExclude, wpeChkDstIPExclude, wpeTxtDstIPExclude, wpeChkSrcPortExclude, wpeTxtSrcPortExclude, wpeChkDstPortExclude, wpeTxtDstPortExclude);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.ModifyRuleUpdate)]
        public object ModifyRuleUpdate(
            [Description(McpMethodDescriptions.ModifyRuleRuleIdRequired)]
            string ruleId,
            [Description(McpMethodDescriptions.ModifyRuleRuleNameOptional)]
            string ruleName = null,
            [Description(McpMethodDescriptions.ModifyRuleSortIdOptional)]
            int? sortId = null,
            [Description(McpMethodDescriptions.ModifyRuleReplaceNumberOptional)]
            int? replaceNumber = null,
            [Description(McpMethodDescriptions.ModifyRuleCurrReplaceNumberOptional)]
            int? currReplaceNumber = null,
            [Description(McpMethodDescriptions.ModifyRuleIsEnableOptional)]
            bool? isEnable = null,
            [Description(McpMethodDescriptions.ModifyRuleRuleTypeOptional)]
            string ruleType = null,
            [Description(McpMethodDescriptions.ModifyRuleSearchTypeOptional)]
            string searchType = null,
            [Description(McpMethodDescriptions.ModifyRuleReplaceTypeOptional)]
            string replaceType = null,
            [Description(McpMethodDescriptions.ModifyRuleExpressionOptional)]
            string expression = null,
            [Description(McpMethodDescriptions.ModifyRuleSearchContentOptional)]
            string searchContent = null,
            [Description(McpMethodDescriptions.ModifyRuleReplaceContentOptional)]
            string replaceContent = null,
            [Description(McpMethodDescriptions.ModifyRuleGridJsonOptional)]
            string searchGridJson = null,
            [Description(McpMethodDescriptions.ModifyRuleGridJsonOptional)]
            string replaceGridJson = null,
            [Description(McpMethodDescriptions.ModifyRuleStepRuleJsonOptional)]
            string advStepRuleJson = null,
            [Description(McpMethodDescriptions.ModifyRuleGridJsonOptional)]
            string fullReplaceGridJson = null,
            [Description(McpMethodDescriptions.ModifyRuleStepRuleJsonOptional)]
            string fullAdvStepRuleJson = null,
            [Description(McpMethodDescriptions.ModifyRuleGridJsonOptional)]
            string wpeSearchGridJson = null,
            [Description(McpMethodDescriptions.ModifyRuleGridJsonOptional)]
            string wpeReplaceGridJson = null,
            [Description(McpMethodDescriptions.ModifyRuleStepRuleJsonOptional)]
            string wpeAdvStepRuleJson = null,
            [Description(McpMethodDescriptions.ModifyRuleGridJsonOptional)]
            string wpeSearchGridExcludeJson = null,
            [Description(McpMethodDescriptions.ModifyRuleWpeChkHeadOptional)]
            bool? wpeChkHead = null,
            [Description(McpMethodDescriptions.ModifyRuleWpeTxtHeadHexOptional)]
            string wpeTxtHeadHex = null,
            [Description(McpMethodDescriptions.ModifyRuleWpeChkPacketLenOptional)]
            bool? wpeChkPacketLen = null,
            [Description(McpMethodDescriptions.ModifyRuleWpeTxtMinPacketLenOptional)]
            int? wpeTxtMinPacketLen = null,
            [Description(McpMethodDescriptions.ModifyRuleWpeTxtMaxPacketLenOptional)]
            int? wpeTxtMaxPacketLen = null,
            [Description(McpMethodDescriptions.ModifyRuleWpeChkSrcIPOptional)]
            bool? wpeChkSrcIP = null,
            [Description(McpMethodDescriptions.ModifyRuleWpeTxtSrcIPOptional)]
            string wpeTxtSrcIP = null,
            [Description(McpMethodDescriptions.ModifyRuleWpeChkDstIPOptional)]
            bool? wpeChkDstIP = null,
            [Description(McpMethodDescriptions.ModifyRuleWpeTxtDstIPOptional)]
            string wpeTxtDstIP = null,
            [Description(McpMethodDescriptions.ModifyRuleWpeChkSrcPortOptional)]
            bool? wpeChkSrcPort = null,
            [Description(McpMethodDescriptions.ModifyRuleWpeTxtSrcPortOptional)]
            int? wpeTxtSrcPort = null,
            [Description(McpMethodDescriptions.ModifyRuleWpeChkDstPortOptional)]
            bool? wpeChkDstPort = null,
            [Description(McpMethodDescriptions.ModifyRuleWpeTxtDstPortOptional)]
            int? wpeTxtDstPort = null,
            [Description(McpMethodDescriptions.ModifyRuleWpeTxtSearchHexOptional)]
            string wpeTxtSearchHex = null,
            [Description(McpMethodDescriptions.ModifyRuleWpeRbModifyLocationOptional)]
            string wpeRbModifyLocation = null,
            [Description(McpMethodDescriptions.ModifyRuleWpetxtModifyLocation2OffsetOptional)]
            int? wpetxtModifyLocation2Offset = null,
            [Description(McpMethodDescriptions.ModifyRuleWpeIsOnlyReplaceOneOptional)]
            bool? wpeIsOnlyReplaceOne = null,
            [Description(McpMethodDescriptions.ModifyRuleWpeChkHeadExcludeOptional)]
            bool? wpeChkHeadExclude = null,
            [Description(McpMethodDescriptions.ModifyRuleWpeTxtHeadHexExcludeOptional)]
            string wpeTxtHeadHexExclude = null,
            [Description(McpMethodDescriptions.ModifyRuleWpeChkPacketLenExcludeOptional)]
            bool? wpeChkPacketLenExclude = null,
            [Description(McpMethodDescriptions.ModifyRuleWpeTxtMinPacketLenExcludeOptional)]
            int? wpeTxtMinPacketLenExclude = null,
            [Description(McpMethodDescriptions.ModifyRuleWpeTxtMaxPacketLenExcludeOptional)]
            int? wpeTxtMaxPacketLenExclude = null,
            [Description(McpMethodDescriptions.ModifyRuleWpeChkSrcIPExcludeOptional)]
            bool? wpeChkSrcIPExclude = null,
            [Description(McpMethodDescriptions.ModifyRuleWpeTxtSrcIPExcludeOptional)]
            string wpeTxtSrcIPExclude = null,
            [Description(McpMethodDescriptions.ModifyRuleWpeChkDstIPExcludeOptional)]
            bool? wpeChkDstIPExclude = null,
            [Description(McpMethodDescriptions.ModifyRuleWpeTxtDstIPExcludeOptional)]
            string wpeTxtDstIPExclude = null,
            [Description(McpMethodDescriptions.ModifyRuleWpeChkSrcPortExcludeOptional)]
            bool? wpeChkSrcPortExclude = null,
            [Description(McpMethodDescriptions.ModifyRuleWpeTxtSrcPortExcludeOptional)]
            int? wpeTxtSrcPortExclude = null,
            [Description(McpMethodDescriptions.ModifyRuleWpeChkDstPortExcludeOptional)]
            bool? wpeChkDstPortExclude = null,
            [Description(McpMethodDescriptions.ModifyRuleWpeTxtDstPortExcludeOptional)]
            int? wpeTxtDstPortExclude = null)
        {
            using (PipeInvoker pipeInvoker = CreateInvoker())
            {
                ModifyServiceClient modifyClient = new ModifyServiceClient(pipeInvoker);
                return modifyClient.RuleUpdate(ruleId, ruleName, sortId, replaceNumber, currReplaceNumber, isEnable, ruleType, searchType, replaceType, expression, searchContent, replaceContent, searchGridJson, replaceGridJson, advStepRuleJson, fullReplaceGridJson, fullAdvStepRuleJson, wpeSearchGridJson, wpeReplaceGridJson, wpeAdvStepRuleJson, wpeSearchGridExcludeJson, wpeChkHead, wpeTxtHeadHex, wpeChkPacketLen, wpeTxtMinPacketLen, wpeTxtMaxPacketLen, wpeChkSrcIP, wpeTxtSrcIP, wpeChkDstIP, wpeTxtDstIP, wpeChkSrcPort, wpeTxtSrcPort, wpeChkDstPort, wpeTxtDstPort, wpeTxtSearchHex, wpeRbModifyLocation, wpetxtModifyLocation2Offset, wpeIsOnlyReplaceOne, wpeChkHeadExclude, wpeTxtHeadHexExclude, wpeChkPacketLenExclude, wpeTxtMinPacketLenExclude, wpeTxtMaxPacketLenExclude, wpeChkSrcIPExclude, wpeTxtSrcIPExclude, wpeChkDstIPExclude, wpeTxtDstIPExclude, wpeChkSrcPortExclude, wpeTxtSrcPortExclude, wpeChkDstPortExclude, wpeTxtDstPortExclude);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.ModifyRuleCreateHttp)]
        public object ModifyRuleCreateHttp(
            [Description(McpMethodDescriptions.ModifyRuleRuleIdOptional)]
            string ruleId = null,
            [Description(McpMethodDescriptions.ModifyRuleRuleNameOptional)]
            string ruleName = null,
            [Description(McpMethodDescriptions.ModifyRuleSortIdOptional)]
            int? sortId = null,
            [Description(McpMethodDescriptions.ModifyRuleReplaceNumberOptional)]
            int? replaceNumber = null,
            [Description(McpMethodDescriptions.ModifyRuleCurrReplaceNumberOptional)]
            int? currReplaceNumber = null,
            [Description(McpMethodDescriptions.ModifyRuleIsEnableOptional)]
            bool? isEnable = null,
            [Description(McpMethodDescriptions.ModifyRuleExpressionOptional)]
            string expression = null,
            [Description(McpMethodDescriptions.ModifyRuleRequestReplaceTypeOptional)]
            string requestReplaceType = null,
            [Description(McpMethodDescriptions.ModifyRuleRequestSearchTextOptional)]
            string requestSearchText = null,
            [Description(McpMethodDescriptions.ModifyRuleRequestReplaceTextOptional)]
            string requestReplaceText = null,
            [Description(McpMethodDescriptions.ModifyRuleRequestSearchHexJsonOptional)]
            string requestSearchHexJson = null,
            [Description(McpMethodDescriptions.ModifyRuleRequestReplaceHexJsonOptional)]
            string requestReplaceHexJson = null,
            [Description(McpMethodDescriptions.ModifyRuleResponseReplaceTypeOptional)]
            string responseReplaceType = null,
            [Description(McpMethodDescriptions.ModifyRuleResponseSearchTextOptional)]
            string responseSearchText = null,
            [Description(McpMethodDescriptions.ModifyRuleResponseReplaceTextOptional)]
            string responseReplaceText = null,
            [Description(McpMethodDescriptions.ModifyRuleResponseSearchHexJsonOptional)]
            string responseSearchHexJson = null,
            [Description(McpMethodDescriptions.ModifyRuleResponseReplaceHexJsonOptional)]
            string responseReplaceHexJson = null,
            [Description(McpMethodDescriptions.ModifyRuleUrlQueryReplacesJsonOptional)]
            string urlQueryReplacesJson = null,
            [Description(McpMethodDescriptions.ModifyRuleRequestHeadReplacesJsonOptional)]
            string requestHeadReplacesJson = null,
            [Description(McpMethodDescriptions.ModifyRuleResponseHeadReplacesJsonOptional)]
            string responseHeadReplacesJson = null)
        {
            using (PipeInvoker pipeInvoker = CreateInvoker())
            {
                ModifyServiceClient modifyClient = new ModifyServiceClient(pipeInvoker);
                return modifyClient.RuleCreateHttp(ruleId, ruleName, sortId, replaceNumber, currReplaceNumber, isEnable, expression, requestReplaceType, requestSearchText, requestReplaceText, requestSearchHexJson, requestReplaceHexJson, responseReplaceType, responseSearchText, responseReplaceText, responseSearchHexJson, responseReplaceHexJson, urlQueryReplacesJson, requestHeadReplacesJson, responseHeadReplacesJson);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.ModifyRuleUpdateHttp)]
        public object ModifyRuleUpdateHttp(
            [Description(McpMethodDescriptions.ModifyRuleRuleIdRequired)]
            string ruleId,
            [Description(McpMethodDescriptions.ModifyRuleRuleNameOptional)]
            string ruleName = null,
            [Description(McpMethodDescriptions.ModifyRuleSortIdOptional)]
            int? sortId = null,
            [Description(McpMethodDescriptions.ModifyRuleReplaceNumberOptional)]
            int? replaceNumber = null,
            [Description(McpMethodDescriptions.ModifyRuleCurrReplaceNumberOptional)]
            int? currReplaceNumber = null,
            [Description(McpMethodDescriptions.ModifyRuleIsEnableOptional)]
            bool? isEnable = null,
            [Description(McpMethodDescriptions.ModifyRuleExpressionOptional)]
            string expression = null,
            [Description(McpMethodDescriptions.ModifyRuleRequestReplaceTypeOptional)]
            string requestReplaceType = null,
            [Description(McpMethodDescriptions.ModifyRuleRequestSearchTextOptional)]
            string requestSearchText = null,
            [Description(McpMethodDescriptions.ModifyRuleRequestReplaceTextOptional)]
            string requestReplaceText = null,
            [Description(McpMethodDescriptions.ModifyRuleRequestSearchHexJsonOptional)]
            string requestSearchHexJson = null,
            [Description(McpMethodDescriptions.ModifyRuleRequestReplaceHexJsonOptional)]
            string requestReplaceHexJson = null,
            [Description(McpMethodDescriptions.ModifyRuleResponseReplaceTypeOptional)]
            string responseReplaceType = null,
            [Description(McpMethodDescriptions.ModifyRuleResponseSearchTextOptional)]
            string responseSearchText = null,
            [Description(McpMethodDescriptions.ModifyRuleResponseReplaceTextOptional)]
            string responseReplaceText = null,
            [Description(McpMethodDescriptions.ModifyRuleResponseSearchHexJsonOptional)]
            string responseSearchHexJson = null,
            [Description(McpMethodDescriptions.ModifyRuleResponseReplaceHexJsonOptional)]
            string responseReplaceHexJson = null,
            [Description(McpMethodDescriptions.ModifyRuleUrlQueryReplacesJsonOptional)]
            string urlQueryReplacesJson = null,
            [Description(McpMethodDescriptions.ModifyRuleRequestHeadReplacesJsonOptional)]
            string requestHeadReplacesJson = null,
            [Description(McpMethodDescriptions.ModifyRuleResponseHeadReplacesJsonOptional)]
            string responseHeadReplacesJson = null)
        {
            using (PipeInvoker pipeInvoker = CreateInvoker())
            {
                ModifyServiceClient modifyClient = new ModifyServiceClient(pipeInvoker);
                return modifyClient.RuleUpdateHttp(ruleId, ruleName, sortId, replaceNumber, currReplaceNumber, isEnable, expression, requestReplaceType, requestSearchText, requestReplaceText, requestSearchHexJson, requestReplaceHexJson, responseReplaceType, responseSearchText, responseReplaceText, responseSearchHexJson, responseReplaceHexJson, urlQueryReplacesJson, requestHeadReplacesJson, responseHeadReplacesJson);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.ModifyRuleDelete)]
        public object ModifyRuleDelete(
            [Description(McpMethodDescriptions.ModifyRuleRuleIdOptional)]
            string ruleId = null,
            [Description(McpMethodDescriptions.ModifyRuleRuleIdsOptional)]
            string[] ruleIds = null)
        {
            using (PipeInvoker pipeInvoker = CreateInvoker())
            {
                ModifyServiceClient modifyClient = new ModifyServiceClient(pipeInvoker);
                return modifyClient.RuleDelete(ruleId, ruleIds);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.ModifyRuleEnable)]
        public object ModifyRuleEnable(
            [Description(McpMethodDescriptions.ModifyRuleRuleIdOptional)]
            string ruleId = null,
            [Description(McpMethodDescriptions.ModifyRuleRuleIdsOptional)]
            string[] ruleIds = null)
        {
            using (PipeInvoker pipeInvoker = CreateInvoker())
            {
                ModifyServiceClient modifyClient = new ModifyServiceClient(pipeInvoker);
                return modifyClient.RuleEnable(ruleId, ruleIds);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.ModifyRuleDisable)]
        public object ModifyRuleDisable(
            [Description(McpMethodDescriptions.ModifyRuleRuleIdOptional)]
            string ruleId = null,
            [Description(McpMethodDescriptions.ModifyRuleRuleIdsOptional)]
            string[] ruleIds = null)
        {
            using (PipeInvoker pipeInvoker = CreateInvoker())
            {
                ModifyServiceClient modifyClient = new ModifyServiceClient(pipeInvoker);
                return modifyClient.RuleDisable(ruleId, ruleIds);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.ModifyRuleClone)]
        public object ModifyRuleClone(
            [Description(McpMethodDescriptions.ModifyRuleRuleIdOptional)]
            string ruleId = null,
            [Description(McpMethodDescriptions.ModifyRuleRuleIdsOptional)]
            string[] ruleIds = null,
            [Description(McpMethodDescriptions.ModifyRuleNewRuleNameOptional)]
            string newRuleName = null)
        {
            using (PipeInvoker pipeInvoker = CreateInvoker())
            {
                ModifyServiceClient modifyClient = new ModifyServiceClient(pipeInvoker);
                return modifyClient.RuleClone(ruleId, ruleIds, newRuleName);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.ResponserRuleList)]
        public object ResponserRuleList()
        {
            using (PipeInvoker pipeInvoker = CreateInvoker())
            {
                ResponserServiceClient responserClient = new ResponserServiceClient(pipeInvoker);
                return responserClient.RuleList();
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.ResponserRuleCreate)]
        public object ResponserRuleCreate(
            [Description(McpMethodDescriptions.ResponserRuleRuleIdOptional)]
            string ruleId = null,
            [Description(McpMethodDescriptions.ResponserRuleRuleNameOptional)]
            string ruleName = null,
            [Description(McpMethodDescriptions.ResponserRuleSortIdOptional)]
            int? sortId = null,
            [Description(McpMethodDescriptions.ResponserRuleSrcIPOptional)]
            string srcIP = null,
            [Description(McpMethodDescriptions.ResponserRuleSrcPortOptional)]
            int? srcPort = null,
            [Description(McpMethodDescriptions.ResponserRuleDelayTimeOptional)]
            int? delayTime = null,
            [Description(McpMethodDescriptions.ResponserRuleIsEnableOptional)]
            bool? isEnable = null,
            [Description(McpMethodDescriptions.ResponserRuleSearchGridJsonOptional)]
            string searchGridJson = null,
            [Description(McpMethodDescriptions.ResponserRuleSearchHexOptional)]
            string searchHex = null,
            [Description(McpMethodDescriptions.ResponserRuleResponseHexOptional)]
            string responseHex = null,
            [Description(McpMethodDescriptions.ResponserRuleAdvStepRuleJsonOptional)]
            string advStepRuleJson = null)
        {
            using (PipeInvoker pipeInvoker = CreateInvoker())
            {
                ResponserServiceClient responserClient = new ResponserServiceClient(pipeInvoker);
                return responserClient.RuleCreate(ruleId, ruleName, sortId, srcIP, srcPort, delayTime, isEnable, searchGridJson, searchHex, responseHex, advStepRuleJson);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.ResponserRuleUpdate)]
        public object ResponserRuleUpdate(
            [Description(McpMethodDescriptions.ResponserRuleRuleIdRequired)]
            string ruleId,
            [Description(McpMethodDescriptions.ResponserRuleRuleNameOptional)]
            string ruleName = null,
            [Description(McpMethodDescriptions.ResponserRuleSortIdOptional)]
            int? sortId = null,
            [Description(McpMethodDescriptions.ResponserRuleSrcIPOptional)]
            string srcIP = null,
            [Description(McpMethodDescriptions.ResponserRuleSrcPortOptional)]
            int? srcPort = null,
            [Description(McpMethodDescriptions.ResponserRuleDelayTimeOptional)]
            int? delayTime = null,
            [Description(McpMethodDescriptions.ResponserRuleIsEnableOptional)]
            bool? isEnable = null,
            [Description(McpMethodDescriptions.ResponserRuleSearchGridJsonOptional)]
            string searchGridJson = null,
            [Description(McpMethodDescriptions.ResponserRuleSearchHexOptional)]
            string searchHex = null,
            [Description(McpMethodDescriptions.ResponserRuleResponseHexOptional)]
            string responseHex = null,
            [Description(McpMethodDescriptions.ResponserRuleAdvStepRuleJsonOptional)]
            string advStepRuleJson = null)
        {
            using (PipeInvoker pipeInvoker = CreateInvoker())
            {
                ResponserServiceClient responserClient = new ResponserServiceClient(pipeInvoker);
                return responserClient.RuleUpdate(ruleId, ruleName, sortId, srcIP, srcPort, delayTime, isEnable, searchGridJson, searchHex, responseHex, advStepRuleJson);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.ResponserRuleDelete)]
        public object ResponserRuleDelete(
            [Description(McpMethodDescriptions.ResponserRuleRuleIdOptional)]
            string ruleId = null,
            [Description(McpMethodDescriptions.ResponserRuleRuleIdsOptional)]
            string[] ruleIds = null)
        {
            using (PipeInvoker pipeInvoker = CreateInvoker())
            {
                ResponserServiceClient responserClient = new ResponserServiceClient(pipeInvoker);
                return responserClient.RuleDelete(ruleId, ruleIds);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.ResponserRuleEnable)]
        public object ResponserRuleEnable(
            [Description(McpMethodDescriptions.ResponserRuleRuleIdOptional)]
            string ruleId = null,
            [Description(McpMethodDescriptions.ResponserRuleRuleIdsOptional)]
            string[] ruleIds = null)
        {
            using (PipeInvoker pipeInvoker = CreateInvoker())
            {
                ResponserServiceClient responserClient = new ResponserServiceClient(pipeInvoker);
                return responserClient.RuleEnable(ruleId, ruleIds);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.ResponserRuleDisable)]
        public object ResponserRuleDisable(
            [Description(McpMethodDescriptions.ResponserRuleRuleIdOptional)]
            string ruleId = null,
            [Description(McpMethodDescriptions.ResponserRuleRuleIdsOptional)]
            string[] ruleIds = null)
        {
            using (PipeInvoker pipeInvoker = CreateInvoker())
            {
                ResponserServiceClient responserClient = new ResponserServiceClient(pipeInvoker);
                return responserClient.RuleDisable(ruleId, ruleIds);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.ResponserRuleClone)]
        public object ResponserRuleClone(
            [Description(McpMethodDescriptions.ResponserRuleRuleIdOptional)]
            string ruleId = null,
            [Description(McpMethodDescriptions.ResponserRuleRuleIdsOptional)]
            string[] ruleIds = null,
            [Description(McpMethodDescriptions.ResponserRuleNewRuleNameOptional)]
            string newRuleName = null)
        {
            using (PipeInvoker pipeInvoker = CreateInvoker())
            {
                ResponserServiceClient responserClient = new ResponserServiceClient(pipeInvoker);
                return responserClient.RuleClone(ruleId, ruleIds, newRuleName);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.PacketGet)]
        public object PacketGet(
            [Description("可选，封包 GUID；传入后会优先按 GUID 查找。")]
            string guid = null,
            [Description("可选，封包索引；当未提供 GUID 时可按当前列表索引查找。")]
            int? index = null)
        {
            using (PipeInvoker pipeInvoker = CreateInvoker())
            {
                PacketServiceClient packetClient = new PacketServiceClient(pipeInvoker);
                return packetClient.Get(guid, index);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.PacketCount)]
        public object PacketCount()
        {
            using (PipeInvoker pipeInvoker = CreateInvoker())
            {
                PacketServiceClient packetClient = new PacketServiceClient(pipeInvoker);
                return packetClient.Count();
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.ListMethods)]
        public object ListMethods()
        {
            return NormalizeToolResult(SystemIntrospection.ExecutePayload(Fatbeans.MCP.System.SystemMethodNames.ListMethods, null));
        }

        [McpServerTool, Description(McpMethodDescriptions.GetMethodHelp)]
        public object GetMethodHelp(
            [Description("可选，指定要查询帮助的方法名，例如 system.ping；不传时返回总览帮助。")]
            string method = null)
        {
            JObject parameters = string.IsNullOrWhiteSpace(method)
                ? null
                : new JObject(new JProperty("method", method));

            return SystemIntrospection.ExecutePayload(Fatbeans.MCP.System.SystemMethodNames.Help, parameters);
        }

        [McpServerTool, Description(McpMethodDescriptions.PipeInvoke)]
        public object PipeInvoke(
            [Description("必填，要调用的 Pipe 方法名，例如 system.status 或 capture.start。")]
            string method,
            [Description("可选，作为请求参数传入的 JSON 对象。兼容两种传法：1）JSON 对象字符串；2）直接传 JSON 对象。")]
            JsonElement? parametersJson = null)
        {
            if (string.IsNullOrWhiteSpace(method))
                throw new ArgumentException("method is required.", nameof(method));

            JObject parameters = ParseParameters(parametersJson);
            object localResponse = SystemIntrospection.Execute(method, parameters);
            if (localResponse != null)
                return NormalizeToolResult(localResponse);

            using (PipeInvoker pipeInvoker = CreateInvoker())
            {
                return NormalizeToolResult(pipeInvoker.Invoke(method, parameters));
            }
        }

        private PipeInvoker CreateInvoker()
        {
            PipeInvoker pipeInvoker = new PipeInvoker(_options.PipeName, _options.ServerName);
            pipeInvoker.Connect(_options.TimeoutMilliseconds);
            return pipeInvoker;
        }

        private static JObject ParseParameters(JsonElement? parametersJson)
        {
            if (!parametersJson.HasValue)
                return null;

            JsonElement jsonElement = parametersJson.Value;
            if (jsonElement.ValueKind == JsonValueKind.Null || jsonElement.ValueKind == JsonValueKind.Undefined)
                return null;

            if (jsonElement.ValueKind == JsonValueKind.String)
            {
                string stringValue = jsonElement.GetString();
                if (string.IsNullOrWhiteSpace(stringValue))
                    return null;

                try
                {
                    return JObject.Parse(stringValue);
                }
                catch (Exception ex)
                {
                    throw new ArgumentException("parametersJson must be a valid JSON object string or JSON object. " + ex.Message, nameof(parametersJson));
                }
            }

            if (jsonElement.ValueKind == JsonValueKind.Object)
            {
                try
                {
                    return JObject.Parse(jsonElement.GetRawText());
                }
                catch (Exception ex)
                {
                    throw new ArgumentException("parametersJson must be a valid JSON object string or JSON object. " + ex.Message, nameof(parametersJson));
                }
            }

            throw new ArgumentException("parametersJson must be a JSON object string or JSON object.", nameof(parametersJson));
        }

        private static object NormalizeToolResult(object value)
        {
            if (value == null)
                return null;

            string json = JsonConvert.SerializeObject(value);
            return global::System.Text.Json.JsonSerializer.Deserialize<JsonElement>(json);
        }
    }
}
