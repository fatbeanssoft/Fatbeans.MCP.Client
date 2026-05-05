using Fatbeans.MCP.Pipe;
using Fatbeans.MCP.Client.Features.Mcp;
using Fatbeans.MCP.Client.Features.ArchiveFeature;
using Fatbeans.MCP.Client.Features.HttpSenderFeature;
using Fatbeans.MCP.Client.Features.ToolboxFeature;
using Fatbeans.MCP.Client.Features.ValueFeature;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using Fatbeans.MCP.Client.Features.ModifyFeature;
using Fatbeans.MCP.Client.Features.RedirectFeature;
using Fatbeans.MCP.Responser;

namespace Fatbeans.MCP.Client.Features.SystemFeature
{
    internal static class SystemIntrospection
    {
        internal static bool IsLocalMethod(string method)
        {
            return string.Equals(method, Fatbeans.MCP.System.SystemMethodNames.ListMethods, StringComparison.OrdinalIgnoreCase)
                || string.Equals(method, Fatbeans.MCP.System.SystemMethodNames.Help, StringComparison.OrdinalIgnoreCase);
        }

        internal static object ExecutePayload(string method, JObject parameters)
        {
            if (string.Equals(method, Fatbeans.MCP.System.SystemMethodNames.ListMethods, StringComparison.OrdinalIgnoreCase))
                return CreateCompactListMethodsResult();

            if (string.Equals(method, Fatbeans.MCP.System.SystemMethodNames.Help, StringComparison.OrdinalIgnoreCase))
                return CreateStructuredHelpResult(parameters);

            return null;
        }

        internal static PipeResponse Execute(string method, JObject parameters)
        {
            object payload = ExecutePayload(method, parameters);
            if (payload != null)
                return PipeResponse.CreateSuccess(CreateLocalResponseId(), payload);

            return null;
        }

        private static object CreateCompactListMethodsResult()
        {
            JObject catalog = JObject.FromObject(CreateListMethodsResult());
            JArray methods = (JArray)catalog["methods"];

            return new
            {
                methods = methods
                    .Select(method => new
                    {
                        method = (string)method["name"],
                        category = GetMethodCategory((string)method["name"]),
                        summary = ExtractSummary((string)method["description"]),
                        riskLevel = GetRiskLevel((string)method["name"])
                    })
                    .ToArray()
            };
        }

        private static object CreateStructuredHelpResult(JObject parameters)
        {
            string method = parameters == null ? null : (string)parameters["method"];
            if (string.IsNullOrWhiteSpace(method))
            {
                JObject methodsPayload = JObject.FromObject(CreateCompactListMethodsResult());
                return new
                {
                    methods = methodsPayload["methods"],
                    note = "请先调用 system.listMethods 查看可用方法，再用 system.help 查询单个方法详情。"
                };
            }

            JObject help = JObject.FromObject(CreateHelpResult(parameters));
            string description = (string)help["description"];
            JObject paramsSchema = help["paramsSchema"] as JObject ?? new JObject();

            return new
            {
                method = method,
                category = GetMethodCategory(method),
                parameters = paramsSchema.Properties()
                    .Select(property => new
                    {
                        name = property.Name,
                        description = (string)property.Value,
                        required = IsRequiredParameter((string)property.Value)
                    })
                    .ToArray(),
                examples = ExtractExamples(description),
                limitations = ExtractLimitations(description),
                relatedMethods = GetRelatedMethods(method),
                mcpTool = (string)help["mcpTool"]
            };
        }

        private static object CreateListMethodsResult()
        {
            return new
            {
                methods = new object[]
                {
                    CreateMethodDescriptor(
                        Fatbeans.MCP.System.SystemMethodNames.Ping,
                        McpMethodDescriptions.SystemPing,
                        false,
                        null),
                    CreateMethodDescriptor(
                        Fatbeans.MCP.System.SystemMethodNames.Version,
                        McpMethodDescriptions.SystemVersion,
                        false,
                        null),
                    CreateMethodDescriptor(
                        Fatbeans.MCP.System.SystemMethodNames.Status,
                        McpMethodDescriptions.SystemStatus,
                        false,
                        null),
                    CreateMethodDescriptor(
                        Fatbeans.MCP.System.SystemMethodNames.ModeGet,
                        McpMethodDescriptions.SystemModeGet,
                        false,
                        null),
                    CreateMethodDescriptor(
                        Fatbeans.MCP.System.SystemMethodNames.LogsGet,
                        McpMethodDescriptions.SystemLogsGet,
                        false,
                        new
                        {
                            lines = "可选，指定返回最近多少行日志；不传时使用默认行数。"
                        }),
                    CreateMethodDescriptor(
                        Fatbeans.MCP.Capture.CaptureMethodNames.Start,
                        McpMethodDescriptions.CaptureStart,
                        false,
                        null),
                    CreateMethodDescriptor(
                        Fatbeans.MCP.Capture.CaptureMethodNames.Stop,
                        McpMethodDescriptions.CaptureStop,
                        false,
                        null),
                    CreateMethodDescriptor(
                        Fatbeans.MCP.Capture.CaptureMethodNames.Pause,
                        McpMethodDescriptions.CapturePause,
                        false,
                        null),
                    CreateMethodDescriptor(
                        Fatbeans.MCP.Capture.CaptureMethodNames.Resume,
                        McpMethodDescriptions.CaptureResume,
                        false,
                        null),
                    CreateMethodDescriptor(
                        Fatbeans.MCP.Capture.CaptureMethodNames.Reset,
                        McpMethodDescriptions.CaptureReset,
                        false,
                        null),
                    CreateMethodDescriptor(
                        Fatbeans.MCP.Capture.CaptureMethodNames.Clear,
                        McpMethodDescriptions.CaptureClear,
                        false,
                        null),
                    CreateMethodDescriptor(
                        Fatbeans.MCP.Capture.CaptureMethodNames.Status,
                        McpMethodDescriptions.CaptureStatus,
                        false,
                        null),
                    CreateMethodDescriptor(
                        Fatbeans.MCP.Capture.CaptureMethodNames.ConfigList,
                        McpMethodDescriptions.CaptureConfigList,
                        false,
                        null),
                    CreateMethodDescriptor(
                        Fatbeans.MCP.Capture.CaptureMethodNames.ConfigSelect,
                        McpMethodDescriptions.CaptureConfigSelect,
                        false,
                        new
                        {
                            configId = "可选，抓包配置 ID；传入后会优先按配置 ID 查找。",
                            configName = "可选，抓包配置名称；当未提供 configId 时可按名称查找。"
                        }),
                    CreateMethodDescriptor(
                        Fatbeans.MCP.Capture.CaptureMethodNames.ConfigCreate,
                        McpMethodDescriptions.CaptureConfigCreate,
                        false,
                        new
                        {
                            configName = "可选，新配置名称；不传时使用默认名称。",
                            expression = "可选，自定义抓包表达式。支持 and、or、括号、==、!=、<、<=、>、>=、Contains(...)、!Contains(...)、Regular(...)、!Regular(...)；常见字段包括 ip.SrcAddr、tcp.SrcPort、ip.DstAddr、tcp.DstPort、udp.SrcPort、udp.DstPort、URL、RequestMethod、RequestBodyText、ResponseBodyText。",
                            rangeType = "可选，抓包范围类型，例如 All、OnlySend、OnlyRev、CustomCondition。",
                            tcp = "可选，是否启用 TCP 抓包。",
                            udp = "可选，是否启用 UDP 抓包。",
                            ipv6 = "可选，是否启用 IPv6 抓包。",
                            icmp = "可选，是否启用 ICMP 抓包。",
                            webSocket = "可选，是否启用 WebSocket 抓包。",
                            http = "可选，是否启用 HTTP 抓包。",
                            selectAfterCreate = "可选，创建后是否自动切换为当前配置。"
                        }),
                    CreateMethodDescriptor(
                        Fatbeans.MCP.Capture.CaptureMethodNames.ConfigGet,
                        McpMethodDescriptions.CaptureConfigGet,
                        false,
                        null),
                    CreateMethodDescriptor(
                        Fatbeans.MCP.Capture.CaptureMethodNames.TargetAll,
                        McpMethodDescriptions.CaptureTargetAll,
                        false,
                        null),
                    CreateMethodDescriptor(
                        Fatbeans.MCP.Capture.CaptureMethodNames.TargetProcessIds,
                        McpMethodDescriptions.CaptureTargetProcessIds,
                        false,
                        new
                        {
                            processIds = "可选，一个或多个进程 PID。",
                            processId = "可选，单个进程 PID。"
                        }),
                    CreateMethodDescriptor(
                        Fatbeans.MCP.Capture.CaptureMethodNames.TargetProcessNames,
                        McpMethodDescriptions.CaptureTargetProcessNames,
                        false,
                        new
                        {
                            processNames = "可选，一个或多个进程名，不要带 .exe 扩展名。",
                            processName = "可选，单个进程名，不要带 .exe 扩展名。"
                        }),
                    CreateMethodDescriptor(
                        Fatbeans.MCP.Capture.CaptureMethodNames.TargetSelf,
                        McpMethodDescriptions.CaptureTargetSelf,
                        false,
                        null),
                    CreateMethodDescriptor(
                        Fatbeans.MCP.Capture.CaptureMethodNames.TargetLaunchAndStart,
                        McpMethodDescriptions.CaptureTargetLaunchAndStart,
                        false,
                        new
                        {
                            filePath = "必填，要启动的目标程序完整路径。",
                            arguments = "可选，启动目标程序时附带的命令行参数。"
                        }),
                    CreateMethodDescriptor(
                        Fatbeans.MCP.Client.Features.PacketFeature.PacketMethodNames.List,
                        McpMethodDescriptions.PacketList,
                        false,
                        new
                        {
                            pageIndex = "可选，页码，从 1 开始；不传时使用默认页码。",
                            pageSize = "可选，每页返回的封包数量；不传时使用默认数量。"
                        }),
                    CreateMethodDescriptor(
                        Fatbeans.MCP.Client.Features.PacketFeature.PacketMethodNames.SummaryGet,
                        McpMethodDescriptions.PacketSummaryGet,
                        false,
                        new
                        {
                            guid = "可选，封包 GUID；传入后会优先按 GUID 查找。",
                            index = "可选，封包索引；当未提供 GUID 时可按当前列表索引查找。"
                        }),
                    CreateMethodDescriptor(
                        Fatbeans.MCP.Client.Features.PacketFeature.PacketMethodNames.Search,
                        McpMethodDescriptions.PacketSearch,
                        false,
                        new
                        {
                            searchValue = "必填，搜索内容。",
                            searchType = "可选，搜索类型，可用值包括 Text、Hex、HexRegularExpressions、TextRegularExpressions。",
                            startIndex = "可选，从哪个列表索引开始搜索。",
                            isMatchWord = "可选，是否全字匹配，仅 Text 搜索时有意义。",
                            isCaseSensitive = "可选，是否区分大小写。"
                        }),
                    CreateMethodDescriptor(
                        Fatbeans.MCP.Client.Features.PacketFeature.PacketMethodNames.MemoGet,
                        McpMethodDescriptions.PacketMemoGet,
                        false,
                        new
                        {
                            guid = "可选，单个封包 GUID。",
                            index = "可选，单个封包索引。",
                            guids = "可选，多个封包 GUID。",
                            indexes = "可选，多个封包索引。"
                        }),
                    CreateMethodDescriptor(
                        Fatbeans.MCP.Client.Features.PacketFeature.PacketMethodNames.MemoSet,
                        McpMethodDescriptions.PacketMemoSet,
                        false,
                        new
                        {
                            memo = "必填，要写入的备注文本。",
                            guid = "可选，单个封包 GUID。",
                            index = "可选，单个封包索引。",
                            guids = "可选，多个封包 GUID。",
                            indexes = "可选，多个封包索引。"
                        }),
                    CreateMethodDescriptor(
                        Fatbeans.MCP.Client.Features.PacketFeature.PacketMethodNames.Resend,
                        McpMethodDescriptions.PacketResend,
                        false,
                        new
                        {
                            guid = "可选，单个封包 GUID。",
                            index = "可选，单个封包索引。",
                            guids = "可选，多个封包 GUID。",
                            indexes = "可选，多个封包索引。"
                        }),
                    CreateMethodDescriptor(
                        Fatbeans.MCP.Client.Features.PacketFeature.PacketMethodNames.ModifyAndResend,
                        McpMethodDescriptions.PacketModifyAndResend,
                        false,
                        new
                        {
                            guid = "可选，封包 GUID。",
                            index = "可选，封包索引。",
                            hexData = "可选，新的十六进制数据。",
                            base64Data = "可选，新的 Base64 数据。",
                            textData = "可选，新的文本数据。",
                            textEncoding = "可选，文本编码名称。",
                            requestMethod = "可选，HTTP/Https 请求的新方法。",
                            url = "可选，HTTP/Https 请求的新 URL。",
                            requestHeaders = "可选，HTTP/Https 请求头完整文本。",
                            requestBodyHex = "可选，HTTP/Https 请求体新的十六进制数据。",
                            requestBodyBase64 = "可选，HTTP/Https 请求体新的 Base64 数据。",
                            requestBodyText = "可选，HTTP/Https 请求体新的文本内容。"
                        }),
                    CreateMethodDescriptor(
                        Fatbeans.MCP.Client.Features.PacketFeature.PacketMethodNames.Convert,
                        McpMethodDescriptions.PacketConvert,
                        false,
                        new
                        {
                            format = "必填，目标格式，例如 Hex、Base64、Text、CSharpArray。",
                            guid = "可选，封包 GUID。",
                            index = "可选，封包索引。",
                            textEncoding = "可选，Text 格式转换时使用的编码名称。"
                        }),
                    CreateMethodDescriptor(
                        Fatbeans.MCP.Client.Features.PacketFeature.PacketMethodNames.ListNote,
                        McpMethodDescriptions.PacketListNote,
                        false,
                        new
                        {
                            guid = "可选，封包 GUID。",
                            index = "可选，封包索引。"
                        }),
                    CreateMethodDescriptor(
                        Fatbeans.MCP.Client.Features.PacketFeature.PacketMethodNames.EditNote,
                        McpMethodDescriptions.PacketEditNote,
                        false,
                        new
                        {
                            memo = "必填，注释文本。",
                            startOffset = "必填，注释开始偏移。",
                            endOffset = "必填，注释结束偏移。",
                            guid = "可选，封包 GUID。",
                            index = "可选，封包索引。"
                        }),
                    CreateMethodDescriptor(
                        Fatbeans.MCP.Client.Features.PacketFeature.PacketMethodNames.DelNote,
                        McpMethodDescriptions.PacketDelNote,
                        false,
                        new
                        {
                            startOffset = "必填，注释开始偏移。",
                            endOffset = "必填，注释结束偏移。",
                            guid = "可选，封包 GUID。",
                            index = "可选，封包索引。"
                        }),
                    CreateMethodDescriptor(
                        Fatbeans.MCP.Client.Features.PacketFeature.PacketMethodNames.SetColor,
                        McpMethodDescriptions.PacketSetColor,
                        false,
                        new
                        {
                            colorFlag = "必填，颜色标识，0 表示默认颜色，1-8 表示不同颜色。",
                            guid = "可选，单个封包 GUID。",
                            index = "可选，单个封包索引。",
                            guids = "可选，多个封包 GUID。",
                            indexes = "可选，多个封包索引。"
                        }),
                    CreateMethodDescriptor(
                        Fatbeans.MCP.Client.Features.InterceptFeature.InterceptMethodNames.RuleList,
                        McpMethodDescriptions.InterceptRuleList,
                        false,
                        null),
                    CreateMethodDescriptor(
                        Fatbeans.MCP.Client.Features.InterceptFeature.InterceptMethodNames.RuleCreate,
                        McpMethodDescriptions.InterceptRuleCreate,
                        false,
                        new
                        {
                            ruleId = "可选，规则 ID；不传时自动生成。",
                            ruleName = "可选，规则名称；不传时使用默认名称。",
                            interceptExpression = "必填，拦截条件表达式。",
                            passExpression = "可选，放行条件表达式。",
                            isEnable = "可选，是否创建后立即启用。"
                        }),
                    CreateMethodDescriptor(
                        Fatbeans.MCP.Client.Features.InterceptFeature.InterceptMethodNames.RuleUpdate,
                        McpMethodDescriptions.InterceptRuleUpdate,
                        false,
                        new
                        {
                            ruleId = "必填，要修改的规则 ID。",
                            ruleName = "可选，新的规则名称。",
                            interceptExpression = "可选，新的拦截条件表达式。",
                            passExpression = "可选，新的放行条件表达式；传空字符串可清空放行条件。",
                            isEnable = "可选，是否启用该规则。"
                        }),
                    CreateMethodDescriptor(
                        Fatbeans.MCP.Client.Features.InterceptFeature.InterceptMethodNames.RuleDelete,
                        McpMethodDescriptions.InterceptRuleDelete,
                        false,
                        new
                        {
                            ruleId = "可选，单个规则 ID。",
                            ruleIds = "可选，多个规则 ID。"
                        }),
                    CreateMethodDescriptor(
                        Fatbeans.MCP.Client.Features.InterceptFeature.InterceptMethodNames.RuleEnable,
                        McpMethodDescriptions.InterceptRuleEnable,
                        false,
                        new
                        {
                            ruleId = "可选，单个规则 ID。",
                            ruleIds = "可选，多个规则 ID。"
                        }),
                    CreateMethodDescriptor(
                        Fatbeans.MCP.Client.Features.InterceptFeature.InterceptMethodNames.RuleDisable,
                        McpMethodDescriptions.InterceptRuleDisable,
                        false,
                        new
                        {
                            ruleId = "可选，单个规则 ID。",
                            ruleIds = "可选，多个规则 ID。"
                        }),
                    CreateMethodDescriptor(
                        Fatbeans.MCP.Client.Features.InterceptFeature.InterceptMethodNames.RuleClone,
                        McpMethodDescriptions.InterceptRuleClone,
                        false,
                        new
                        {
                            ruleId = "可选，单个规则 ID。",
                            ruleIds = "可选，多个规则 ID。",
                            newRuleName = "可选，复制后的新规则名称。"
                        }),
                    CreateMethodDescriptor(
                        ModifyMethodNames.RuleList,
                        McpMethodDescriptions.ModifyRuleList,
                        false,
                        new
                        {
                            info = McpMethodDescriptions.ModifyRuleListParamNone
                        }),
                    CreateMethodDescriptor(
                        ModifyMethodNames.RuleCreate,
                        McpMethodDescriptions.ModifyRuleCreate,
                        false,
                        new
                        {
                            ruleId = McpMethodDescriptions.ModifyRuleRuleIdOptional,
                            ruleName = McpMethodDescriptions.ModifyRuleRuleNameOptional,
                            sortId = McpMethodDescriptions.ModifyRuleSortIdOptional,
                            replaceNumber = McpMethodDescriptions.ModifyRuleReplaceNumberOptional,
                            currReplaceNumber = McpMethodDescriptions.ModifyRuleCurrReplaceNumberOptional,
                            isEnable = McpMethodDescriptions.ModifyRuleIsEnableOptional,
                            ruleType = McpMethodDescriptions.ModifyRuleRuleTypeOptional,
                            searchType = McpMethodDescriptions.ModifyRuleSearchTypeOptional,
                            replaceType = McpMethodDescriptions.ModifyRuleReplaceTypeOptional,
                            expression = McpMethodDescriptions.ModifyRuleExpressionOptional,
                            searchContent = McpMethodDescriptions.ModifyRuleSearchContentOptional,
                            replaceContent = McpMethodDescriptions.ModifyRuleReplaceContentOptional,
                            searchGridJson = McpMethodDescriptions.ModifyRuleGridJsonOptional,
                            replaceGridJson = McpMethodDescriptions.ModifyRuleGridJsonOptional,
                            advStepRuleJson = McpMethodDescriptions.ModifyRuleStepRuleJsonOptional,
                            fullReplaceGridJson = McpMethodDescriptions.ModifyRuleGridJsonOptional,
                            fullAdvStepRuleJson = McpMethodDescriptions.ModifyRuleStepRuleJsonOptional,
                            wpeSearchGridJson = McpMethodDescriptions.ModifyRuleGridJsonOptional,
                            wpeReplaceGridJson = McpMethodDescriptions.ModifyRuleGridJsonOptional,
                            wpeAdvStepRuleJson = McpMethodDescriptions.ModifyRuleStepRuleJsonOptional,
                            wpeSearchGridExcludeJson = McpMethodDescriptions.ModifyRuleGridJsonOptional,
                            wpeChkHead = McpMethodDescriptions.ModifyRuleWpeChkHeadOptional,
                            wpeTxtHeadHex = McpMethodDescriptions.ModifyRuleWpeTxtHeadHexOptional,
                            wpeChkPacketLen = McpMethodDescriptions.ModifyRuleWpeChkPacketLenOptional,
                            wpeTxtMinPacketLen = McpMethodDescriptions.ModifyRuleWpeTxtMinPacketLenOptional,
                            wpeTxtMaxPacketLen = McpMethodDescriptions.ModifyRuleWpeTxtMaxPacketLenOptional,
                            wpeChkSrcIP = McpMethodDescriptions.ModifyRuleWpeChkSrcIPOptional,
                            wpeTxtSrcIP = McpMethodDescriptions.ModifyRuleWpeTxtSrcIPOptional,
                            wpeChkDstIP = McpMethodDescriptions.ModifyRuleWpeChkDstIPOptional,
                            wpeTxtDstIP = McpMethodDescriptions.ModifyRuleWpeTxtDstIPOptional,
                            wpeChkSrcPort = McpMethodDescriptions.ModifyRuleWpeChkSrcPortOptional,
                            wpeTxtSrcPort = McpMethodDescriptions.ModifyRuleWpeTxtSrcPortOptional,
                            wpeChkDstPort = McpMethodDescriptions.ModifyRuleWpeChkDstPortOptional,
                            wpeTxtDstPort = McpMethodDescriptions.ModifyRuleWpeTxtDstPortOptional,
                            wpeTxtSearchHex = McpMethodDescriptions.ModifyRuleWpeTxtSearchHexOptional,
                            wpeRbModifyLocation = McpMethodDescriptions.ModifyRuleWpeRbModifyLocationOptional,
                            wpetxtModifyLocation2Offset = McpMethodDescriptions.ModifyRuleWpetxtModifyLocation2OffsetOptional,
                            wpeIsOnlyReplaceOne = McpMethodDescriptions.ModifyRuleWpeIsOnlyReplaceOneOptional,
                            wpeChkHeadExclude = McpMethodDescriptions.ModifyRuleWpeChkHeadExcludeOptional,
                            wpeTxtHeadHexExclude = McpMethodDescriptions.ModifyRuleWpeTxtHeadHexExcludeOptional,
                            wpeChkPacketLenExclude = McpMethodDescriptions.ModifyRuleWpeChkPacketLenExcludeOptional,
                            wpeTxtMinPacketLenExclude = McpMethodDescriptions.ModifyRuleWpeTxtMinPacketLenExcludeOptional,
                            wpeTxtMaxPacketLenExclude = McpMethodDescriptions.ModifyRuleWpeTxtMaxPacketLenExcludeOptional,
                            wpeChkSrcIPExclude = McpMethodDescriptions.ModifyRuleWpeChkSrcIPExcludeOptional,
                            wpeTxtSrcIPExclude = McpMethodDescriptions.ModifyRuleWpeTxtSrcIPExcludeOptional,
                            wpeChkDstIPExclude = McpMethodDescriptions.ModifyRuleWpeChkDstIPExcludeOptional,
                            wpeTxtDstIPExclude = McpMethodDescriptions.ModifyRuleWpeTxtDstIPExcludeOptional,
                            wpeChkSrcPortExclude = McpMethodDescriptions.ModifyRuleWpeChkSrcPortExcludeOptional,
                            wpeTxtSrcPortExclude = McpMethodDescriptions.ModifyRuleWpeTxtSrcPortExcludeOptional,
                            wpeChkDstPortExclude = McpMethodDescriptions.ModifyRuleWpeChkDstPortExcludeOptional,
                            wpeTxtDstPortExclude = McpMethodDescriptions.ModifyRuleWpeTxtDstPortExcludeOptional
                        }),
                    CreateMethodDescriptor(
                        ModifyMethodNames.RuleUpdate,
                        McpMethodDescriptions.ModifyRuleUpdate,
                        false,
                        new
                        {
                            ruleId = McpMethodDescriptions.ModifyRuleRuleIdRequired,
                            ruleName = McpMethodDescriptions.ModifyRuleRuleNameOptional,
                            sortId = McpMethodDescriptions.ModifyRuleSortIdOptional,
                            replaceNumber = McpMethodDescriptions.ModifyRuleReplaceNumberOptional,
                            currReplaceNumber = McpMethodDescriptions.ModifyRuleCurrReplaceNumberOptional,
                            isEnable = McpMethodDescriptions.ModifyRuleIsEnableOptional,
                            ruleType = McpMethodDescriptions.ModifyRuleRuleTypeOptional,
                            searchType = McpMethodDescriptions.ModifyRuleSearchTypeOptional,
                            replaceType = McpMethodDescriptions.ModifyRuleReplaceTypeOptional,
                            expression = McpMethodDescriptions.ModifyRuleExpressionOptional,
                            searchContent = McpMethodDescriptions.ModifyRuleSearchContentOptional,
                            replaceContent = McpMethodDescriptions.ModifyRuleReplaceContentOptional,
                            searchGridJson = McpMethodDescriptions.ModifyRuleGridJsonOptional,
                            replaceGridJson = McpMethodDescriptions.ModifyRuleGridJsonOptional,
                            advStepRuleJson = McpMethodDescriptions.ModifyRuleStepRuleJsonOptional,
                            fullReplaceGridJson = McpMethodDescriptions.ModifyRuleGridJsonOptional,
                            fullAdvStepRuleJson = McpMethodDescriptions.ModifyRuleStepRuleJsonOptional,
                            wpeSearchGridJson = McpMethodDescriptions.ModifyRuleGridJsonOptional,
                            wpeReplaceGridJson = McpMethodDescriptions.ModifyRuleGridJsonOptional,
                            wpeAdvStepRuleJson = McpMethodDescriptions.ModifyRuleStepRuleJsonOptional,
                            wpeSearchGridExcludeJson = McpMethodDescriptions.ModifyRuleGridJsonOptional,
                            wpeChkHead = McpMethodDescriptions.ModifyRuleWpeChkHeadOptional,
                            wpeTxtHeadHex = McpMethodDescriptions.ModifyRuleWpeTxtHeadHexOptional,
                            wpeChkPacketLen = McpMethodDescriptions.ModifyRuleWpeChkPacketLenOptional,
                            wpeTxtMinPacketLen = McpMethodDescriptions.ModifyRuleWpeTxtMinPacketLenOptional,
                            wpeTxtMaxPacketLen = McpMethodDescriptions.ModifyRuleWpeTxtMaxPacketLenOptional,
                            wpeChkSrcIP = McpMethodDescriptions.ModifyRuleWpeChkSrcIPOptional,
                            wpeTxtSrcIP = McpMethodDescriptions.ModifyRuleWpeTxtSrcIPOptional,
                            wpeChkDstIP = McpMethodDescriptions.ModifyRuleWpeChkDstIPOptional,
                            wpeTxtDstIP = McpMethodDescriptions.ModifyRuleWpeTxtDstIPOptional,
                            wpeChkSrcPort = McpMethodDescriptions.ModifyRuleWpeChkSrcPortOptional,
                            wpeTxtSrcPort = McpMethodDescriptions.ModifyRuleWpeTxtSrcPortOptional,
                            wpeChkDstPort = McpMethodDescriptions.ModifyRuleWpeChkDstPortOptional,
                            wpeTxtDstPort = McpMethodDescriptions.ModifyRuleWpeTxtDstPortOptional,
                            wpeTxtSearchHex = McpMethodDescriptions.ModifyRuleWpeTxtSearchHexOptional,
                            wpeRbModifyLocation = McpMethodDescriptions.ModifyRuleWpeRbModifyLocationOptional,
                            wpetxtModifyLocation2Offset = McpMethodDescriptions.ModifyRuleWpetxtModifyLocation2OffsetOptional,
                            wpeIsOnlyReplaceOne = McpMethodDescriptions.ModifyRuleWpeIsOnlyReplaceOneOptional,
                            wpeChkHeadExclude = McpMethodDescriptions.ModifyRuleWpeChkHeadExcludeOptional,
                            wpeTxtHeadHexExclude = McpMethodDescriptions.ModifyRuleWpeTxtHeadHexExcludeOptional,
                            wpeChkPacketLenExclude = McpMethodDescriptions.ModifyRuleWpeChkPacketLenExcludeOptional,
                            wpeTxtMinPacketLenExclude = McpMethodDescriptions.ModifyRuleWpeTxtMinPacketLenExcludeOptional,
                            wpeTxtMaxPacketLenExclude = McpMethodDescriptions.ModifyRuleWpeTxtMaxPacketLenExcludeOptional,
                            wpeChkSrcIPExclude = McpMethodDescriptions.ModifyRuleWpeChkSrcIPExcludeOptional,
                            wpeTxtSrcIPExclude = McpMethodDescriptions.ModifyRuleWpeTxtSrcIPExcludeOptional,
                            wpeChkDstIPExclude = McpMethodDescriptions.ModifyRuleWpeChkDstIPExcludeOptional,
                            wpeTxtDstIPExclude = McpMethodDescriptions.ModifyRuleWpeTxtDstIPExcludeOptional,
                            wpeChkSrcPortExclude = McpMethodDescriptions.ModifyRuleWpeChkSrcPortExcludeOptional,
                            wpeTxtSrcPortExclude = McpMethodDescriptions.ModifyRuleWpeTxtSrcPortExcludeOptional,
                            wpeChkDstPortExclude = McpMethodDescriptions.ModifyRuleWpeChkDstPortExcludeOptional,
                            wpeTxtDstPortExclude = McpMethodDescriptions.ModifyRuleWpeTxtDstPortExcludeOptional
                        }),
                    CreateMethodDescriptor(
                        ModifyMethodNames.RuleCreateHttp,
                        McpMethodDescriptions.ModifyRuleCreateHttp,
                        false,
                        new
                        {
                            ruleId = McpMethodDescriptions.ModifyRuleRuleIdOptional,
                            ruleName = McpMethodDescriptions.ModifyRuleRuleNameOptional,
                            sortId = McpMethodDescriptions.ModifyRuleSortIdOptional,
                            replaceNumber = McpMethodDescriptions.ModifyRuleReplaceNumberOptional,
                            currReplaceNumber = McpMethodDescriptions.ModifyRuleCurrReplaceNumberOptional,
                            isEnable = McpMethodDescriptions.ModifyRuleIsEnableOptional,
                            expression = McpMethodDescriptions.ModifyRuleExpressionOptional,
                            requestReplaceType = McpMethodDescriptions.ModifyRuleRequestReplaceTypeOptional,
                            requestSearchText = McpMethodDescriptions.ModifyRuleRequestSearchTextOptional,
                            requestReplaceText = McpMethodDescriptions.ModifyRuleRequestReplaceTextOptional,
                            requestSearchHexJson = McpMethodDescriptions.ModifyRuleRequestSearchHexJsonOptional,
                            requestReplaceHexJson = McpMethodDescriptions.ModifyRuleRequestReplaceHexJsonOptional,
                            responseReplaceType = McpMethodDescriptions.ModifyRuleResponseReplaceTypeOptional,
                            responseSearchText = McpMethodDescriptions.ModifyRuleResponseSearchTextOptional,
                            responseReplaceText = McpMethodDescriptions.ModifyRuleResponseReplaceTextOptional,
                            responseSearchHexJson = McpMethodDescriptions.ModifyRuleResponseSearchHexJsonOptional,
                            responseReplaceHexJson = McpMethodDescriptions.ModifyRuleResponseReplaceHexJsonOptional,
                            urlQueryReplacesJson = McpMethodDescriptions.ModifyRuleUrlQueryReplacesJsonOptional,
                            requestHeadReplacesJson = McpMethodDescriptions.ModifyRuleRequestHeadReplacesJsonOptional,
                            responseHeadReplacesJson = McpMethodDescriptions.ModifyRuleResponseHeadReplacesJsonOptional
                        }),
                    CreateMethodDescriptor(
                        ModifyMethodNames.RuleUpdateHttp,
                        McpMethodDescriptions.ModifyRuleUpdateHttp,
                        false,
                        new
                        {
                            ruleId = McpMethodDescriptions.ModifyRuleRuleIdRequired,
                            ruleName = McpMethodDescriptions.ModifyRuleRuleNameOptional,
                            sortId = McpMethodDescriptions.ModifyRuleSortIdOptional,
                            replaceNumber = McpMethodDescriptions.ModifyRuleReplaceNumberOptional,
                            currReplaceNumber = McpMethodDescriptions.ModifyRuleCurrReplaceNumberOptional,
                            isEnable = McpMethodDescriptions.ModifyRuleIsEnableOptional,
                            expression = McpMethodDescriptions.ModifyRuleExpressionOptional,
                            requestReplaceType = McpMethodDescriptions.ModifyRuleRequestReplaceTypeOptional,
                            requestSearchText = McpMethodDescriptions.ModifyRuleRequestSearchTextOptional,
                            requestReplaceText = McpMethodDescriptions.ModifyRuleRequestReplaceTextOptional,
                            requestSearchHexJson = McpMethodDescriptions.ModifyRuleRequestSearchHexJsonOptional,
                            requestReplaceHexJson = McpMethodDescriptions.ModifyRuleRequestReplaceHexJsonOptional,
                            responseReplaceType = McpMethodDescriptions.ModifyRuleResponseReplaceTypeOptional,
                            responseSearchText = McpMethodDescriptions.ModifyRuleResponseSearchTextOptional,
                            responseReplaceText = McpMethodDescriptions.ModifyRuleResponseReplaceTextOptional,
                            responseSearchHexJson = McpMethodDescriptions.ModifyRuleResponseSearchHexJsonOptional,
                            responseReplaceHexJson = McpMethodDescriptions.ModifyRuleResponseReplaceHexJsonOptional,
                            urlQueryReplacesJson = McpMethodDescriptions.ModifyRuleUrlQueryReplacesJsonOptional,
                            requestHeadReplacesJson = McpMethodDescriptions.ModifyRuleRequestHeadReplacesJsonOptional,
                            responseHeadReplacesJson = McpMethodDescriptions.ModifyRuleResponseHeadReplacesJsonOptional
                        }),
                    CreateMethodDescriptor(
                        ModifyMethodNames.RuleDelete,
                        McpMethodDescriptions.ModifyRuleDelete,
                        false,
                        new
                        {
                            ruleId = McpMethodDescriptions.ModifyRuleRuleIdOptional,
                            ruleIds = McpMethodDescriptions.ModifyRuleRuleIdsOptional
                        }),
                    CreateMethodDescriptor(
                        ModifyMethodNames.RuleEnable,
                        McpMethodDescriptions.ModifyRuleEnable,
                        false,
                        new
                        {
                            ruleId = McpMethodDescriptions.ModifyRuleRuleIdOptional,
                            ruleIds = McpMethodDescriptions.ModifyRuleRuleIdsOptional
                        }),
                    CreateMethodDescriptor(
                        ModifyMethodNames.RuleDisable,
                        McpMethodDescriptions.ModifyRuleDisable,
                        false,
                        new
                        {
                            ruleId = McpMethodDescriptions.ModifyRuleRuleIdOptional,
                            ruleIds = McpMethodDescriptions.ModifyRuleRuleIdsOptional
                        }),
                    CreateMethodDescriptor(
                        ModifyMethodNames.RuleClone,
                        McpMethodDescriptions.ModifyRuleClone,
                        false,
                        new
                        {
                            ruleId = McpMethodDescriptions.ModifyRuleRuleIdOptional,
                            ruleIds = McpMethodDescriptions.ModifyRuleRuleIdsOptional,
                            newRuleName = McpMethodDescriptions.ModifyRuleNewRuleNameOptional
                        }),
                    CreateMethodDescriptor(
                        Fatbeans.MCP.Client.Features.PacketFeature.PacketMethodNames.Get,
                        "读取单个封包详情，可通过 GUID 或索引定位；返回原始数据、十六进制文本和协议相关明细，不会修改任何运行状态。",
                        false,
                        new
                        {
                            guid = "可选，封包 GUID；传入后会优先按 GUID 查找。",
                            index = "可选，封包索引；当未提供 GUID 时可按当前列表索引查找。"
                        }),
                    CreateMethodDescriptor(
                        Fatbeans.MCP.Client.Features.PacketFeature.PacketMethodNames.Count,
                        McpMethodDescriptions.PacketCount,
                        false,
                        null),
                    CreateMethodDescriptor(
                        HttpSenderMethodNames.SchemeList,
                        McpMethodDescriptions.HttpSenderSchemeList,
                        false,
                        null),
                    CreateMethodDescriptor(
                        HttpSenderMethodNames.SchemeCreate,
                        McpMethodDescriptions.HttpSenderSchemeCreate,
                        false,
                        new
                        {
                            schemeName = "可选，方案名称。",
                            loopMode = "可选，循环模式，ListLoop 或 OneLoop。",
                            sendNumber = "可选，发送次数，<=0 表示无限次。",
                            sendIntervalMin = "可选，发送最小间隔，毫秒。",
                            sendIntervalMax = "可选，发送最大间隔，毫秒。"
                        }),
                    CreateMethodDescriptor(
                        HttpSenderMethodNames.SchemeDelete,
                        McpMethodDescriptions.HttpSenderSchemeDelete,
                        false,
                        new
                        {
                            schemeId = "必填，方案 ID。"
                        }),
                    CreateMethodDescriptor(
                        HttpSenderMethodNames.SchemeRename,
                        McpMethodDescriptions.HttpSenderSchemeRename,
                        false,
                        new
                        {
                            schemeId = "必填，方案 ID。",
                            newSchemeName = "必填，新方案名称。"
                        }),
                    CreateMethodDescriptor(
                        HttpSenderMethodNames.SchemeClone,
                        McpMethodDescriptions.HttpSenderSchemeClone,
                        false,
                        new
                        {
                            schemeId = "必填，方案 ID。",
                            newSchemeName = "可选，新方案名称。"
                        }),
                    CreateMethodDescriptor(
                        HttpSenderMethodNames.PacketList,
                        McpMethodDescriptions.HttpSenderPacketList,
                        false,
                        new
                        {
                            schemeId = "必填，方案 ID。"
                        }),
                    CreateMethodDescriptor(
                        HttpSenderMethodNames.PacketAdd,
                        McpMethodDescriptions.HttpSenderPacketAdd,
                        false,
                        new
                        {
                            schemeId = "必填，方案 ID。",
                            memo = "可选，请求备注。",
                            rawRequest = "可选，完整原始 HTTP 请求文本。",
                            requestMethod = "可选，请求方法；未提供 rawRequest 时可用。",
                            url = "可选，请求 URL，必须是 http:// 或 https://；未提供 rawRequest 时可用。",
                            proto = "可选，请求协议版本，例如 HTTP/1.1。",
                            headers = "可选，请求头文本。",
                            bodyText = "可选，请求体文本，按 UTF-8 编码。",
                            sortId = "可选，排序号。",
                            isSelect = "可选，是否勾选发送。",
                            loops = "可选，请求自身循环次数。",
                            guid = "可选，从抓包导入时使用的 GUID。",
                            index = "可选，从抓包导入时使用的列表索引，从 1 开始。"
                        }),
                    CreateMethodDescriptor(
                        HttpSenderMethodNames.PacketUpdate,
                        McpMethodDescriptions.HttpSenderPacketUpdate,
                        false,
                        new
                        {
                            schemeId = "必填，方案 ID。",
                            packetId = "必填，请求 ID。",
                            memo = "可选，请求备注。",
                            rawRequest = "可选，完整原始 HTTP 请求文本。",
                            requestMethod = "可选，请求方法；未提供 rawRequest 时可用。",
                            url = "可选，请求 URL，必须是 http:// 或 https://；未提供 rawRequest 时可用。",
                            proto = "可选，请求协议版本，例如 HTTP/1.1。",
                            headers = "可选，请求头文本。",
                            bodyText = "可选，请求体文本，按 UTF-8 编码。",
                            sortId = "可选，排序号。",
                            isSelect = "可选，是否勾选发送。",
                            loops = "可选，请求自身循环次数。",
                            guid = "可选，从抓包导入时使用的 GUID。",
                            index = "可选，从抓包导入时使用的列表索引，从 1 开始。"
                        }),
                    CreateMethodDescriptor(
                        HttpSenderMethodNames.PacketDelete,
                        McpMethodDescriptions.HttpSenderPacketDelete,
                        false,
                        new
                        {
                            schemeId = "必填，方案 ID。",
                            packetId = "必填，请求 ID。"
                        }),
                    CreateMethodDescriptor(
                        HttpSenderMethodNames.PacketClone,
                        McpMethodDescriptions.HttpSenderPacketClone,
                        false,
                        new
                        {
                            schemeId = "必填，方案 ID。",
                            packetId = "必填，请求 ID。"
                        }),
                    CreateMethodDescriptor(
                        HttpSenderMethodNames.Start,
                        McpMethodDescriptions.HttpSenderStart,
                        false,
                        new
                        {
                            schemeId = "必填，方案 ID。"
                        }),
                    CreateMethodDescriptor(
                        HttpSenderMethodNames.Stop,
                        McpMethodDescriptions.HttpSenderStop,
                        false,
                        null),
                    CreateMethodDescriptor(
                        HttpSenderMethodNames.Status,
                        McpMethodDescriptions.HttpSenderStatus,
                        false,
                        null),
                    CreateMethodDescriptor(
                        ValueMethodNames.CategoryList,
                        McpMethodDescriptions.ValueCategoryList,
                        false,
                        null),
                    CreateMethodDescriptor(
                        ValueMethodNames.CategoryCreate,
                        McpMethodDescriptions.ValueCategoryCreate,
                        false,
                        new
                        {
                            categoryName = "可选，分类名称。"
                        }),
                    CreateMethodDescriptor(
                        ValueMethodNames.CategoryRename,
                        McpMethodDescriptions.ValueCategoryRename,
                        false,
                        new
                        {
                            categoryId = "必填，分类 ID。",
                            newCategoryName = "必填，新分类名称。"
                        }),
                    CreateMethodDescriptor(
                        ValueMethodNames.CategoryDelete,
                        McpMethodDescriptions.ValueCategoryDelete,
                        false,
                        new
                        {
                            categoryId = "必填，分类 ID。"
                        }),
                    CreateMethodDescriptor(
                        ValueMethodNames.CategoryClone,
                        McpMethodDescriptions.ValueCategoryClone,
                        false,
                        new
                        {
                            categoryId = "必填，分类 ID。",
                            newCategoryName = "可选，新分类名称。"
                        }),
                    CreateMethodDescriptor(
                        ValueMethodNames.List,
                        McpMethodDescriptions.ValueList,
                        false,
                        new
                        {
                            categoryId = "必填，分类 ID。"
                        }),
                    CreateMethodDescriptor(
                        ValueMethodNames.CreateSimple,
                        McpMethodDescriptions.ValueCreateSimple,
                        false,
                        new
                        {
                            categoryId = "必填，分类 ID。",
                            valueName = "必填，值名称。",
                            dataType = "可选，数据类型：Int、Double、Bytes、String。",
                            simpleValue = "必填，固定值内容。",
                            byteEndian = "可选，字节序：BigEndian、LittleEndian。",
                            encodingType = "可选，字符串编码：UTF8、GB、Big5。"
                        }),
                    CreateMethodDescriptor(
                        ValueMethodNames.CreateFromPacket,
                        McpMethodDescriptions.ValueCreateFromPacket,
                        false,
                        new
                        {
                            categoryId = "必填，分类 ID。",
                            valueName = "必填，值名称。",
                            dataType = "可选，数据类型：Int、Double、Bytes、String。",
                            fromPacketSearchGridJson = "可选，封包匹配的 HexGridInfo JSON。",
                            searchHex = "可选，顺序 HEX 匹配串。",
                            fromPacketStartIndex = "必填，取值起始偏移。",
                            fromPacketLen = "必填，取值长度。",
                            byteEndian = "可选，字节序：BigEndian、LittleEndian。",
                            encodingType = "可选，字符串编码：UTF8、GB、Big5。"
                        }),
                    CreateMethodDescriptor(
                        ValueMethodNames.CreateExpression,
                        McpMethodDescriptions.ValueCreateExpression,
                        false,
                        new
                        {
                            categoryId = "必填，分类 ID。",
                            valueName = "必填，值名称。",
                            dataType = "可选，数据类型：Int、Double、Bytes、String。",
                            expression = "必填，表达式内容。",
                            byteEndian = "可选，字节序：BigEndian、LittleEndian。",
                            encodingType = "可选，字符串编码：UTF8、GB、Big5。"
                        }),
                    CreateMethodDescriptor(
                        ValueMethodNames.Update,
                        McpMethodDescriptions.ValueUpdate,
                        false,
                        new
                        {
                            valueId = "必填，值 ID。",
                            categoryId = "可选，目标分类 ID。",
                            valueName = "可选，新的值名称。",
                            valueType = "可选，值类型：Simple、FromPacket、Expression。",
                            dataType = "可选，数据类型：Int、Double、Bytes、String。",
                            simpleValue = "可选，简单值内容。",
                            fromPacketSearchGridJson = "可选，封包匹配的 HexGridInfo JSON。",
                            searchHex = "可选，顺序 HEX 匹配串。",
                            fromPacketStartIndex = "可选，取值起始偏移。",
                            fromPacketLen = "可选，取值长度。",
                            expression = "可选，表达式内容。",
                            byteEndian = "可选，字节序：BigEndian、LittleEndian。",
                            encodingType = "可选，字符串编码：UTF8、GB、Big5。"
                        }),
                    CreateMethodDescriptor(
                        ValueMethodNames.Delete,
                        McpMethodDescriptions.ValueDelete,
                        false,
                        new
                        {
                            valueId = "必填，值 ID。"
                        }),
                    CreateMethodDescriptor(
                        ValueMethodNames.Clone,
                        McpMethodDescriptions.ValueClone,
                        false,
                        new
                        {
                            valueId = "必填，值 ID。",
                            categoryId = "可选，目标分类 ID。",
                            newValueName = "可选，新值名称。"
                        }),
                    CreateMethodDescriptor(
                        ValueMethodNames.Resolve,
                        McpMethodDescriptions.ValueResolve,
                        false,
                        new
                        {
                            valueId = "必填，值 ID。",
                            guid = "可选，封包 GUID；用于按指定封包即时解析。",
                            index = "可选，封包索引；用于按当前列表中的指定封包即时解析。"
                        }),
                    CreateMethodDescriptor(
                        ArchiveMethodNames.Open,
                        McpMethodDescriptions.ArchiveOpen,
                        false,
                        new
                        {
                            filePath = "必填，归档文件路径。"
                        }),
                    CreateMethodDescriptor(
                        ArchiveMethodNames.SaveAll,
                        McpMethodDescriptions.ArchiveSaveAll,
                        false,
                        new
                        {
                            filePath = "必填，归档输出文件路径。"
                        }),
                    CreateMethodDescriptor(
                        ArchiveMethodNames.SaveVisible,
                        McpMethodDescriptions.ArchiveSaveVisible,
                        false,
                        new
                        {
                            filePath = "必填，归档输出文件路径。"
                        }),
                    CreateMethodDescriptor(
                        ArchiveMethodNames.HistoryList,
                        McpMethodDescriptions.ArchiveHistoryList,
                        false,
                        null),
                    CreateMethodDescriptor(
                        ArchiveMethodNames.HistoryClear,
                        McpMethodDescriptions.ArchiveHistoryClear,
                        false,
                        null),
                    CreateMethodDescriptor(
                        ArchiveMethodNames.ExportJson,
                        McpMethodDescriptions.ArchiveExportJson,
                        false,
                        new
                        {
                            filePath = "必填，导出文件路径。",
                            sourceType = "可选，packet 或 group。",
                            grouped = "可选，true 表示按 group 导出。"
                        }),
                    CreateMethodDescriptor(
                        ArchiveMethodNames.ExportText,
                        McpMethodDescriptions.ArchiveExportText,
                        false,
                        new
                        {
                            filePath = "必填，导出文件路径。",
                            sourceType = "可选，packet 或 group。",
                            grouped = "可选，true 表示按 group 导出。"
                        }),
                    CreateMethodDescriptor(
                        ArchiveMethodNames.ExportXml,
                        McpMethodDescriptions.ArchiveExportXml,
                        false,
                        new
                        {
                            filePath = "必填，导出文件路径。",
                            sourceType = "可选，packet 或 group。",
                            grouped = "可选，true 表示按 group 导出。"
                        }),
                    CreateMethodDescriptor(
                        ArchiveMethodNames.ExportCsv,
                        McpMethodDescriptions.ArchiveExportCsv,
                        false,
                        new
                        {
                            filePath = "必填，导出文件路径。",
                            sourceType = "可选，packet 或 group。",
                            grouped = "可选，true 表示按 group 导出。"
                        }),
                    CreateMethodDescriptor(
                        RedirectMethodNames.List,
                        McpMethodDescriptions.RedirectRuleList,
                        false,
                        null),
                    CreateMethodDescriptor(
                        RedirectMethodNames.AddTcp,
                        McpMethodDescriptions.RedirectRuleAddTcp,
                        false,
                        new
                        {
                            ruleId = "可选，规则 ID。",
                            ruleName = "可选，规则名称。",
                            orgTarget = "必填，原目标，格式为 IP:端口，允许使用 * 通配数字。",
                            redirectTarget = "必填，重定向目标，格式为 IP:端口。",
                            isEnable = "可选，是否启用。"
                        }),
                    CreateMethodDescriptor(
                        RedirectMethodNames.AddHttp,
                        McpMethodDescriptions.RedirectRuleAddHttp,
                        false,
                        new
                        {
                            ruleId = "可选，规则 ID。",
                            ruleName = "可选，规则名称。",
                            orgTarget = "必填，原 URL 或域名前缀，允许使用 * 通配。",
                            redirectTarget = "必填，重定向 URL 前缀。",
                            excludes = "可选，排除 URL 数组。",
                            excludesText = "可选，多行文本形式的排除 URL。",
                            isEnable = "可选，是否启用。"
                        }),
                    CreateMethodDescriptor(
                        RedirectMethodNames.Delete,
                        McpMethodDescriptions.RedirectRuleDelete,
                        false,
                        new
                        {
                            ruleId = "可选，单个规则 ID。",
                            ruleIds = "可选，多个规则 ID。"
                        }),
                    CreateMethodDescriptor(
                        RedirectMethodNames.RuleEnable,
                        McpMethodDescriptions.RedirectRuleEnable,
                        false,
                        new
                        {
                            ruleId = "可选，单个规则 ID。",
                            ruleIds = "可选，多个规则 ID。"
                        }),
                    CreateMethodDescriptor(
                        RedirectMethodNames.RuleDisable,
                        McpMethodDescriptions.RedirectRuleDisable,
                        false,
                        new
                        {
                            ruleId = "可选，单个规则 ID。",
                            ruleIds = "可选，多个规则 ID。"
                        }),
                    CreateMethodDescriptor(
                        RedirectMethodNames.RuleClone,
                        McpMethodDescriptions.RedirectRuleClone,
                        false,
                        new
                        {
                            ruleId = "可选，单个规则 ID。",
                            ruleIds = "可选，多个规则 ID。",
                            newRuleName = "可选，复制单条规则时的新规则名称。"
                        }),
                    CreateMethodDescriptor(
                        Fatbeans.MCP.System.SystemMethodNames.ListMethods,
                        McpMethodDescriptions.ListMethods,
                        true,
                        null),
                    CreateMethodDescriptor(
                        Fatbeans.MCP.System.SystemMethodNames.Help,
                        McpMethodDescriptions.GetMethodHelp,
                        true,
                        new
                        {
                            method = "可选，指定要查询帮助的方法名；不传时返回总览帮助。"
                        })
                },
                mcpTools = new object[]
                {
                    new
                    {
                        name = "SystemPing",
                        invokes = Fatbeans.MCP.System.SystemMethodNames.Ping,
                        description = McpMethodDescriptions.SystemPing
                    },
                    new
                    {
                        name = "SystemVersion",
                        invokes = Fatbeans.MCP.System.SystemMethodNames.Version,
                        description = McpMethodDescriptions.SystemVersion
                    },
                    new
                    {
                        name = "SystemStatus",
                        invokes = Fatbeans.MCP.System.SystemMethodNames.Status,
                        description = McpMethodDescriptions.SystemStatus
                    },
                    new
                    {
                        name = "SystemModeGet",
                        invokes = Fatbeans.MCP.System.SystemMethodNames.ModeGet,
                        description = McpMethodDescriptions.SystemModeGet
                    },
                    new
                    {
                        name = "SystemLogsGet",
                        invokes = Fatbeans.MCP.System.SystemMethodNames.LogsGet,
                        description = McpMethodDescriptions.SystemLogsGet
                    },
                    new
                    {
                        name = "CaptureStart",
                        invokes = Fatbeans.MCP.Capture.CaptureMethodNames.Start,
                        description = McpMethodDescriptions.CaptureStart
                    },
                    new
                    {
                        name = "CaptureStop",
                        invokes = Fatbeans.MCP.Capture.CaptureMethodNames.Stop,
                        description = McpMethodDescriptions.CaptureStop
                    },
                    new
                    {
                        name = "CapturePause",
                        invokes = Fatbeans.MCP.Capture.CaptureMethodNames.Pause,
                        description = McpMethodDescriptions.CapturePause
                    },
                    new
                    {
                        name = "CaptureResume",
                        invokes = Fatbeans.MCP.Capture.CaptureMethodNames.Resume,
                        description = McpMethodDescriptions.CaptureResume
                    },
                    new
                    {
                        name = "CaptureReset",
                        invokes = Fatbeans.MCP.Capture.CaptureMethodNames.Reset,
                        description = McpMethodDescriptions.CaptureReset
                    },
                    new
                    {
                        name = "CaptureClear",
                        invokes = Fatbeans.MCP.Capture.CaptureMethodNames.Clear,
                        description = McpMethodDescriptions.CaptureClear
                    },
                    new
                    {
                        name = "CaptureStatus",
                        invokes = Fatbeans.MCP.Capture.CaptureMethodNames.Status,
                        description = McpMethodDescriptions.CaptureStatus
                    },
                    new
                    {
                        name = "CaptureConfigList",
                        invokes = Fatbeans.MCP.Capture.CaptureMethodNames.ConfigList,
                        description = McpMethodDescriptions.CaptureConfigList
                    },
                    new
                    {
                        name = "CaptureConfigSelect",
                        invokes = Fatbeans.MCP.Capture.CaptureMethodNames.ConfigSelect,
                        description = McpMethodDescriptions.CaptureConfigSelect
                    },
                    new
                    {
                        name = "CaptureConfigCreate",
                        invokes = Fatbeans.MCP.Capture.CaptureMethodNames.ConfigCreate,
                        description = McpMethodDescriptions.CaptureConfigCreate
                    },
                    new
                    {
                        name = "CaptureConfigGet",
                        invokes = Fatbeans.MCP.Capture.CaptureMethodNames.ConfigGet,
                        description = McpMethodDescriptions.CaptureConfigGet
                    },
                    new
                    {
                        name = "CaptureTargetAll",
                        invokes = Fatbeans.MCP.Capture.CaptureMethodNames.TargetAll,
                        description = McpMethodDescriptions.CaptureTargetAll
                    },
                    new
                    {
                        name = "CaptureTargetProcessIds",
                        invokes = Fatbeans.MCP.Capture.CaptureMethodNames.TargetProcessIds,
                        description = McpMethodDescriptions.CaptureTargetProcessIds
                    },
                    new
                    {
                        name = "CaptureTargetProcessNames",
                        invokes = Fatbeans.MCP.Capture.CaptureMethodNames.TargetProcessNames,
                        description = McpMethodDescriptions.CaptureTargetProcessNames
                    },
                    new
                    {
                        name = "CaptureTargetSelf",
                        invokes = Fatbeans.MCP.Capture.CaptureMethodNames.TargetSelf,
                        description = McpMethodDescriptions.CaptureTargetSelf
                    },
                    new
                    {
                        name = "CaptureTargetLaunchAndStart",
                        invokes = Fatbeans.MCP.Capture.CaptureMethodNames.TargetLaunchAndStart,
                        description = McpMethodDescriptions.CaptureTargetLaunchAndStart
                    },
                    new
                    {
                        name = "PacketList",
                        invokes = Fatbeans.MCP.Client.Features.PacketFeature.PacketMethodNames.List,
                        description = McpMethodDescriptions.PacketList
                    },
                    new
                    {
                        name = "PacketSummaryGet",
                        invokes = Fatbeans.MCP.Client.Features.PacketFeature.PacketMethodNames.SummaryGet,
                        description = McpMethodDescriptions.PacketSummaryGet
                    },
                    new
                    {
                        name = "PacketSearch",
                        invokes = Fatbeans.MCP.Client.Features.PacketFeature.PacketMethodNames.Search,
                        description = McpMethodDescriptions.PacketSearch
                    },
                    new
                    {
                        name = "PacketMemoGet",
                        invokes = Fatbeans.MCP.Client.Features.PacketFeature.PacketMethodNames.MemoGet,
                        description = McpMethodDescriptions.PacketMemoGet
                    },
                    new
                    {
                        name = "PacketMemoSet",
                        invokes = Fatbeans.MCP.Client.Features.PacketFeature.PacketMethodNames.MemoSet,
                        description = McpMethodDescriptions.PacketMemoSet
                    },
                    new
                    {
                        name = "PacketResend",
                        invokes = Fatbeans.MCP.Client.Features.PacketFeature.PacketMethodNames.Resend,
                        description = McpMethodDescriptions.PacketResend
                    },
                    new
                    {
                        name = "PacketModifyAndResend",
                        invokes = Fatbeans.MCP.Client.Features.PacketFeature.PacketMethodNames.ModifyAndResend,
                        description = McpMethodDescriptions.PacketModifyAndResend
                    },
                    new
                    {
                        name = "PacketConvert",
                        invokes = Fatbeans.MCP.Client.Features.PacketFeature.PacketMethodNames.Convert,
                        description = McpMethodDescriptions.PacketConvert
                    },
                    new
                    {
                        name = "PacketListNote",
                        invokes = Fatbeans.MCP.Client.Features.PacketFeature.PacketMethodNames.ListNote,
                        description = McpMethodDescriptions.PacketListNote
                    },
                    new
                    {
                        name = "PacketEditNote",
                        invokes = Fatbeans.MCP.Client.Features.PacketFeature.PacketMethodNames.EditNote,
                        description = McpMethodDescriptions.PacketEditNote
                    },
                    new
                    {
                        name = "PacketDelNote",
                        invokes = Fatbeans.MCP.Client.Features.PacketFeature.PacketMethodNames.DelNote,
                        description = McpMethodDescriptions.PacketDelNote
                    },
                    new
                    {
                        name = "PacketSetColor",
                        invokes = Fatbeans.MCP.Client.Features.PacketFeature.PacketMethodNames.SetColor,
                        description = McpMethodDescriptions.PacketSetColor
                    },
                    new
                    {
                        name = "InterceptRuleList",
                        invokes = Fatbeans.MCP.Client.Features.InterceptFeature.InterceptMethodNames.RuleList,
                        description = McpMethodDescriptions.InterceptRuleList
                    },
                    new
                    {
                        name = "InterceptRuleCreate",
                        invokes = Fatbeans.MCP.Client.Features.InterceptFeature.InterceptMethodNames.RuleCreate,
                        description = McpMethodDescriptions.InterceptRuleCreate
                    },
                    new
                    {
                        name = "InterceptRuleUpdate",
                        invokes = Fatbeans.MCP.Client.Features.InterceptFeature.InterceptMethodNames.RuleUpdate,
                        description = McpMethodDescriptions.InterceptRuleUpdate
                    },
                    new
                    {
                        name = "InterceptRuleDelete",
                        invokes = Fatbeans.MCP.Client.Features.InterceptFeature.InterceptMethodNames.RuleDelete,
                        description = McpMethodDescriptions.InterceptRuleDelete
                    },
                    new
                    {
                        name = "InterceptRuleEnable",
                        invokes = Fatbeans.MCP.Client.Features.InterceptFeature.InterceptMethodNames.RuleEnable,
                        description = McpMethodDescriptions.InterceptRuleEnable
                    },
                    new
                    {
                        name = "InterceptRuleDisable",
                        invokes = Fatbeans.MCP.Client.Features.InterceptFeature.InterceptMethodNames.RuleDisable,
                        description = McpMethodDescriptions.InterceptRuleDisable
                    },
                    new
                    {
                        name = "InterceptRuleClone",
                        invokes = Fatbeans.MCP.Client.Features.InterceptFeature.InterceptMethodNames.RuleClone,
                        description = McpMethodDescriptions.InterceptRuleClone
                    },
                    new
                    {
                        name = "ModifyRuleList",
                        invokes = ModifyMethodNames.RuleList,
                        description = McpMethodDescriptions.ModifyRuleList
                    },
                    new
                    {
                        name = "ModifyRuleCreate",
                        invokes = ModifyMethodNames.RuleCreate,
                        description = McpMethodDescriptions.ModifyRuleCreate
                    },
                    new
                    {
                        name = "ModifyRuleUpdate",
                        invokes = ModifyMethodNames.RuleUpdate,
                        description = McpMethodDescriptions.ModifyRuleUpdate
                    },
                    new
                    {
                        name = "ModifyRuleCreateHttp",
                        invokes = ModifyMethodNames.RuleCreateHttp,
                        description = McpMethodDescriptions.ModifyRuleCreateHttp
                    },
                    new
                    {
                        name = "ModifyRuleUpdateHttp",
                        invokes = ModifyMethodNames.RuleUpdateHttp,
                        description = McpMethodDescriptions.ModifyRuleUpdateHttp
                    },
                    new
                    {
                        name = "ModifyRuleDelete",
                        invokes = ModifyMethodNames.RuleDelete,
                        description = McpMethodDescriptions.ModifyRuleDelete
                    },
                    new
                    {
                        name = "ModifyRuleEnable",
                        invokes = ModifyMethodNames.RuleEnable,
                        description = McpMethodDescriptions.ModifyRuleEnable
                    },
                    new
                    {
                        name = "ModifyRuleDisable",
                        invokes = ModifyMethodNames.RuleDisable,
                        description = McpMethodDescriptions.ModifyRuleDisable
                    },
                    new
                    {
                        name = "ModifyRuleClone",
                        invokes = ModifyMethodNames.RuleClone,
                        description = McpMethodDescriptions.ModifyRuleClone
                    },
                    new
                    {
                        name = "ResponserRuleList",
                        invokes = ResponserMethodNames.RuleList,
                        description = McpMethodDescriptions.ResponserRuleList
                    },
                    new
                    {
                        name = "ResponserRuleCreate",
                        invokes = ResponserMethodNames.RuleCreate,
                        description = McpMethodDescriptions.ResponserRuleCreate
                    },
                    new
                    {
                        name = "ResponserRuleUpdate",
                        invokes = ResponserMethodNames.RuleUpdate,
                        description = McpMethodDescriptions.ResponserRuleUpdate
                    },
                    new
                    {
                        name = "ResponserRuleDelete",
                        invokes = ResponserMethodNames.RuleDelete,
                        description = McpMethodDescriptions.ResponserRuleDelete
                    },
                    new
                    {
                        name = "ResponserRuleEnable",
                        invokes = ResponserMethodNames.RuleEnable,
                        description = McpMethodDescriptions.ResponserRuleEnable
                    },
                    new
                    {
                        name = "ResponserRuleDisable",
                        invokes = ResponserMethodNames.RuleDisable,
                        description = McpMethodDescriptions.ResponserRuleDisable
                    },
                    new
                    {
                        name = "ResponserRuleClone",
                        invokes = ResponserMethodNames.RuleClone,
                        description = McpMethodDescriptions.ResponserRuleClone
                    },
                    new
                    {
                        name = "PacketGet",
                        invokes = Fatbeans.MCP.Client.Features.PacketFeature.PacketMethodNames.Get,
                        description = McpMethodDescriptions.PacketGet
                    },
                    new
                    {
                        name = "PacketCount",
                        invokes = Fatbeans.MCP.Client.Features.PacketFeature.PacketMethodNames.Count,
                        description = McpMethodDescriptions.PacketCount
                    },
                    new
                    {
                        name = "HttpSenderSchemeList",
                        invokes = HttpSenderMethodNames.SchemeList,
                        description = McpMethodDescriptions.HttpSenderSchemeList
                    },
                    new
                    {
                        name = "HttpSenderSchemeCreate",
                        invokes = HttpSenderMethodNames.SchemeCreate,
                        description = McpMethodDescriptions.HttpSenderSchemeCreate
                    },
                    new
                    {
                        name = "HttpSenderSchemeDelete",
                        invokes = HttpSenderMethodNames.SchemeDelete,
                        description = McpMethodDescriptions.HttpSenderSchemeDelete
                    },
                    new
                    {
                        name = "HttpSenderSchemeRename",
                        invokes = HttpSenderMethodNames.SchemeRename,
                        description = McpMethodDescriptions.HttpSenderSchemeRename
                    },
                    new
                    {
                        name = "HttpSenderSchemeClone",
                        invokes = HttpSenderMethodNames.SchemeClone,
                        description = McpMethodDescriptions.HttpSenderSchemeClone
                    },
                    new
                    {
                        name = "HttpSenderPacketList",
                        invokes = HttpSenderMethodNames.PacketList,
                        description = McpMethodDescriptions.HttpSenderPacketList
                    },
                    new
                    {
                        name = "HttpSenderPacketAdd",
                        invokes = HttpSenderMethodNames.PacketAdd,
                        description = McpMethodDescriptions.HttpSenderPacketAdd
                    },
                    new
                    {
                        name = "HttpSenderPacketUpdate",
                        invokes = HttpSenderMethodNames.PacketUpdate,
                        description = McpMethodDescriptions.HttpSenderPacketUpdate
                    },
                    new
                    {
                        name = "HttpSenderPacketDelete",
                        invokes = HttpSenderMethodNames.PacketDelete,
                        description = McpMethodDescriptions.HttpSenderPacketDelete
                    },
                    new
                    {
                        name = "HttpSenderPacketClone",
                        invokes = HttpSenderMethodNames.PacketClone,
                        description = McpMethodDescriptions.HttpSenderPacketClone
                    },
                    new
                    {
                        name = "HttpSenderStart",
                        invokes = HttpSenderMethodNames.Start,
                        description = McpMethodDescriptions.HttpSenderStart
                    },
                    new
                    {
                        name = "HttpSenderStop",
                        invokes = HttpSenderMethodNames.Stop,
                        description = McpMethodDescriptions.HttpSenderStop
                    },
                    new
                    {
                        name = "HttpSenderStatus",
                        invokes = HttpSenderMethodNames.Status,
                        description = McpMethodDescriptions.HttpSenderStatus
                    },
                    new
                    {
                        name = "ValueCategoryList",
                        invokes = ValueMethodNames.CategoryList,
                        description = McpMethodDescriptions.ValueCategoryList
                    },
                    new
                    {
                        name = "ValueCategoryCreate",
                        invokes = ValueMethodNames.CategoryCreate,
                        description = McpMethodDescriptions.ValueCategoryCreate
                    },
                    new
                    {
                        name = "ValueCategoryRename",
                        invokes = ValueMethodNames.CategoryRename,
                        description = McpMethodDescriptions.ValueCategoryRename
                    },
                    new
                    {
                        name = "ValueCategoryDelete",
                        invokes = ValueMethodNames.CategoryDelete,
                        description = McpMethodDescriptions.ValueCategoryDelete
                    },
                    new
                    {
                        name = "ValueCategoryClone",
                        invokes = ValueMethodNames.CategoryClone,
                        description = McpMethodDescriptions.ValueCategoryClone
                    },
                    new
                    {
                        name = "ValueList",
                        invokes = ValueMethodNames.List,
                        description = McpMethodDescriptions.ValueList
                    },
                    new
                    {
                        name = "ValueCreateSimple",
                        invokes = ValueMethodNames.CreateSimple,
                        description = McpMethodDescriptions.ValueCreateSimple
                    },
                    new
                    {
                        name = "ValueCreateFromPacket",
                        invokes = ValueMethodNames.CreateFromPacket,
                        description = McpMethodDescriptions.ValueCreateFromPacket
                    },
                    new
                    {
                        name = "ValueCreateExpression",
                        invokes = ValueMethodNames.CreateExpression,
                        description = McpMethodDescriptions.ValueCreateExpression
                    },
                    new
                    {
                        name = "ValueUpdate",
                        invokes = ValueMethodNames.Update,
                        description = McpMethodDescriptions.ValueUpdate
                    },
                    new
                    {
                        name = "ValueDelete",
                        invokes = ValueMethodNames.Delete,
                        description = McpMethodDescriptions.ValueDelete
                    },
                    new
                    {
                        name = "ValueClone",
                        invokes = ValueMethodNames.Clone,
                        description = McpMethodDescriptions.ValueClone
                    },
                    new
                    {
                        name = "ValueResolve",
                        invokes = ValueMethodNames.Resolve,
                        description = McpMethodDescriptions.ValueResolve
                    },
                    new
                    {
                        name = "ArchiveOpen",
                        invokes = ArchiveMethodNames.Open,
                        description = McpMethodDescriptions.ArchiveOpen
                    },
                    new
                    {
                        name = "ArchiveSaveAll",
                        invokes = ArchiveMethodNames.SaveAll,
                        description = McpMethodDescriptions.ArchiveSaveAll
                    },
                    new
                    {
                        name = "ArchiveSaveVisible",
                        invokes = ArchiveMethodNames.SaveVisible,
                        description = McpMethodDescriptions.ArchiveSaveVisible
                    },
                    new
                    {
                        name = "ArchiveHistoryList",
                        invokes = ArchiveMethodNames.HistoryList,
                        description = McpMethodDescriptions.ArchiveHistoryList
                    },
                    new
                    {
                        name = "ArchiveHistoryClear",
                        invokes = ArchiveMethodNames.HistoryClear,
                        description = McpMethodDescriptions.ArchiveHistoryClear
                    },
                    new
                    {
                        name = "ArchiveExportJson",
                        invokes = ArchiveMethodNames.ExportJson,
                        description = McpMethodDescriptions.ArchiveExportJson
                    },
                    new
                    {
                        name = "ArchiveExportText",
                        invokes = ArchiveMethodNames.ExportText,
                        description = McpMethodDescriptions.ArchiveExportText
                    },
                    new
                    {
                        name = "ArchiveExportXml",
                        invokes = ArchiveMethodNames.ExportXml,
                        description = McpMethodDescriptions.ArchiveExportXml
                    },
                    new
                    {
                        name = "ArchiveExportCsv",
                        invokes = ArchiveMethodNames.ExportCsv,
                        description = McpMethodDescriptions.ArchiveExportCsv
                    },
                    new
                    {
                        name = "RedirectList",
                        invokes = RedirectMethodNames.List,
                        description = McpMethodDescriptions.RedirectRuleList
                    },
                    new
                    {
                        name = "RedirectAddTcp",
                        invokes = RedirectMethodNames.AddTcp,
                        description = McpMethodDescriptions.RedirectRuleAddTcp
                    },
                    new
                    {
                        name = "RedirectAddHttp",
                        invokes = RedirectMethodNames.AddHttp,
                        description = McpMethodDescriptions.RedirectRuleAddHttp
                    },
                    new
                    {
                        name = "RedirectDelete",
                        invokes = RedirectMethodNames.Delete,
                        description = McpMethodDescriptions.RedirectRuleDelete
                    },
                    new
                    {
                        name = "RedirectRuleEnable",
                        invokes = RedirectMethodNames.RuleEnable,
                        description = McpMethodDescriptions.RedirectRuleEnable
                    },
                    new
                    {
                        name = "RedirectRuleDisable",
                        invokes = RedirectMethodNames.RuleDisable,
                        description = McpMethodDescriptions.RedirectRuleDisable
                    },
                    new
                    {
                        name = "RedirectRuleClone",
                        invokes = RedirectMethodNames.RuleClone,
                        description = McpMethodDescriptions.RedirectRuleClone
                    },
                    new
                    {
                        name = "ToolboxTimestampFromUnix",
                        invokes = ToolboxMethodNames.TimestampFromUnix,
                        description = McpMethodDescriptions.ToolboxTimestampFromUnix
                    },
                    new
                    {
                        name = "ToolboxTimestampToUnix",
                        invokes = ToolboxMethodNames.TimestampToUnix,
                        description = McpMethodDescriptions.ToolboxTimestampToUnix
                    },
                    new
                    {
                        name = "ToolboxTimestampNow",
                        invokes = ToolboxMethodNames.TimestampNow,
                        description = McpMethodDescriptions.ToolboxTimestampNow
                    },
                    new
                    {
                        name = "ToolboxPasswordGenerate",
                        invokes = ToolboxMethodNames.PasswordGenerate,
                        description = McpMethodDescriptions.ToolboxPasswordGenerate
                    },
                    new
                    {
                        name = "ToolboxCompressData",
                        invokes = ToolboxMethodNames.CompressData,
                        description = McpMethodDescriptions.ToolboxCompressData
                    },
                    new
                    {
                        name = "ToolboxDecompressData",
                        invokes = ToolboxMethodNames.DecompressData,
                        description = McpMethodDescriptions.ToolboxDecompressData
                    },
                    new
                    {
                        name = "ToolboxCompressFile",
                        invokes = ToolboxMethodNames.CompressFile,
                        description = McpMethodDescriptions.ToolboxCompressFile
                    },
                    new
                    {
                        name = "ToolboxDecompressFile",
                        invokes = ToolboxMethodNames.DecompressFile,
                        description = McpMethodDescriptions.ToolboxDecompressFile
                    },
                    new
                    {
                        name = "ToolboxXorData",
                        invokes = ToolboxMethodNames.XorData,
                        description = McpMethodDescriptions.ToolboxXorData
                    },
                    new
                    {
                        name = "ToolboxXorFile",
                        invokes = ToolboxMethodNames.XorFile,
                        description = McpMethodDescriptions.ToolboxXorFile
                    },
                    new
                    {
                        name = "ToolboxSymmetricEncrypt",
                        invokes = ToolboxMethodNames.SymmetricEncrypt,
                        description = McpMethodDescriptions.ToolboxSymmetricEncrypt
                    },
                    new
                    {
                        name = "ToolboxSymmetricDecrypt",
                        invokes = ToolboxMethodNames.SymmetricDecrypt,
                        description = McpMethodDescriptions.ToolboxSymmetricDecrypt
                    },
                    new
                    {
                        name = "ToolboxSymmetricEncryptFile",
                        invokes = ToolboxMethodNames.SymmetricEncryptFile,
                        description = McpMethodDescriptions.ToolboxSymmetricEncryptFile
                    },
                    new
                    {
                        name = "ToolboxSymmetricDecryptFile",
                        invokes = ToolboxMethodNames.SymmetricDecryptFile,
                        description = McpMethodDescriptions.ToolboxSymmetricDecryptFile
                    },
                    new
                    {
                        name = "ToolboxRsaGenerateKeyPair",
                        invokes = ToolboxMethodNames.RsaGenerateKeyPair,
                        description = McpMethodDescriptions.ToolboxRsaGenerateKeyPair
                    },
                    new
                    {
                        name = "ToolboxRsaEncrypt",
                        invokes = ToolboxMethodNames.RsaEncrypt,
                        description = McpMethodDescriptions.ToolboxRsaEncrypt
                    },
                    new
                    {
                        name = "ToolboxRsaDecrypt",
                        invokes = ToolboxMethodNames.RsaDecrypt,
                        description = McpMethodDescriptions.ToolboxRsaDecrypt
                    },
                    new
                    {
                        name = "ToolboxRsaEncryptFile",
                        invokes = ToolboxMethodNames.RsaEncryptFile,
                        description = McpMethodDescriptions.ToolboxRsaEncryptFile
                    },
                    new
                    {
                        name = "ToolboxRsaDecryptFile",
                        invokes = ToolboxMethodNames.RsaDecryptFile,
                        description = McpMethodDescriptions.ToolboxRsaDecryptFile
                    },
                    new
                    {
                        name = "ToolboxRsaKeyFormatConvert",
                        invokes = ToolboxMethodNames.RsaKeyFormatConvert,
                        description = McpMethodDescriptions.ToolboxRsaKeyFormatConvert
                    },
                    new
                    {
                        name = "ListMethods",
                        invokes = Fatbeans.MCP.System.SystemMethodNames.ListMethods,
                        description = McpMethodDescriptions.ListMethods
                    },
                    new
                    {
                        name = "GetMethodHelp",
                        invokes = Fatbeans.MCP.System.SystemMethodNames.Help,
                        description = McpMethodDescriptions.GetMethodHelp
                    },
                    new
                    {
                        name = "PipeInvoke",
                        invokes = "<any-pipe-method>",
                        description = McpMethodDescriptions.PipeInvoke
                    }
                },
                notes = new[]
                {
                    "system.listMethods 和 system.help 由 Fatbeans.MCP.Client 在本地实现。",
                    "当前客户端已经为 system.*、archive.*、capture.*、intercept.*、packet.*、modify.*、responser.*、redirect.*、http_sender.* 和 value.* 提供了可直接用于 AI 调用的强类型工具。",
                    "如果目标服务后续新增了其他 Pipe 方法，而客户端没有同步接入，则仍可通过 PipeInvoke 进行通用调用。"
                }
            };
        }

        private static object CreateHelpResult(JObject parameters)
        {
            string method = parameters == null ? null : (string)parameters["method"];
            object toolboxHelp = CreateToolboxHelpResult(method);
            if (toolboxHelp != null)
                return toolboxHelp;

            if (string.IsNullOrWhiteSpace(method))
            {
                return new
                {
                    description = "当前内建发现方法的总览信息。",
                    examples = new object[]
                    {
                        new
                        {
                            method = Fatbeans.MCP.System.SystemMethodNames.ListMethods,
                            paramsJson = (string)null
                        },
                        new
                        {
                            method = Fatbeans.MCP.System.SystemMethodNames.Help,
                            paramsJson = new { method = Fatbeans.MCP.System.SystemMethodNames.Ping }
                        }
                    },
                    methods = CreateListMethodsResult()
                };
            }

            if (string.Equals(method, Fatbeans.MCP.System.SystemMethodNames.Ping, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = Fatbeans.MCP.System.SystemMethodNames.Ping,
                    description = McpMethodDescriptions.SystemPing,
                    handledLocally = false,
                    paramsSchema = new { },
                    mcpTool = "SystemPing"
                };
            }

            if (string.Equals(method, Fatbeans.MCP.System.SystemMethodNames.Version, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = Fatbeans.MCP.System.SystemMethodNames.Version,
                    description = McpMethodDescriptions.SystemVersion,
                    handledLocally = false,
                    paramsSchema = new { },
                    mcpTool = "SystemVersion"
                };
            }

            if (string.Equals(method, Fatbeans.MCP.System.SystemMethodNames.Status, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = Fatbeans.MCP.System.SystemMethodNames.Status,
                    description = McpMethodDescriptions.SystemStatus,
                    handledLocally = false,
                    paramsSchema = new { },
                    mcpTool = "SystemStatus"
                };
            }

            if (string.Equals(method, Fatbeans.MCP.System.SystemMethodNames.ModeGet, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = Fatbeans.MCP.System.SystemMethodNames.ModeGet,
                    description = McpMethodDescriptions.SystemModeGet,
                    handledLocally = false,
                    paramsSchema = new { },
                    mcpTool = "SystemModeGet"
                };
            }

            if (string.Equals(method, Fatbeans.MCP.System.SystemMethodNames.LogsGet, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = Fatbeans.MCP.System.SystemMethodNames.LogsGet,
                    description = McpMethodDescriptions.SystemLogsGet,
                    handledLocally = false,
                    paramsSchema = new
                    {
                        lines = "可选的最近日志行数，用于限制返回的行数。"
                    },
                    mcpTool = "SystemLogsGet"
                };
            }

            if (string.Equals(method, Fatbeans.MCP.Capture.CaptureMethodNames.Start, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = Fatbeans.MCP.Capture.CaptureMethodNames.Start,
                    description = McpMethodDescriptions.CaptureStart,
                    handledLocally = false,
                    paramsSchema = new { },
                    mcpTool = "CaptureStart"
                };
            }

            if (string.Equals(method, Fatbeans.MCP.Capture.CaptureMethodNames.Stop, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = Fatbeans.MCP.Capture.CaptureMethodNames.Stop,
                    description = McpMethodDescriptions.CaptureStop,
                    handledLocally = false,
                    paramsSchema = new { },
                    mcpTool = "CaptureStop"
                };
            }

            if (string.Equals(method, Fatbeans.MCP.Capture.CaptureMethodNames.Pause, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = Fatbeans.MCP.Capture.CaptureMethodNames.Pause,
                    description = McpMethodDescriptions.CapturePause,
                    handledLocally = false,
                    paramsSchema = new { },
                    mcpTool = "CapturePause"
                };
            }

            if (string.Equals(method, Fatbeans.MCP.Capture.CaptureMethodNames.Resume, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = Fatbeans.MCP.Capture.CaptureMethodNames.Resume,
                    description = McpMethodDescriptions.CaptureResume,
                    handledLocally = false,
                    paramsSchema = new { },
                    mcpTool = "CaptureResume"
                };
            }

            if (string.Equals(method, Fatbeans.MCP.Capture.CaptureMethodNames.Reset, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = Fatbeans.MCP.Capture.CaptureMethodNames.Reset,
                    description = McpMethodDescriptions.CaptureReset,
                    handledLocally = false,
                    paramsSchema = new { },
                    mcpTool = "CaptureReset"
                };
            }

            if (string.Equals(method, Fatbeans.MCP.Capture.CaptureMethodNames.Clear, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = Fatbeans.MCP.Capture.CaptureMethodNames.Clear,
                    description = McpMethodDescriptions.CaptureClear,
                    handledLocally = false,
                    paramsSchema = new { },
                    mcpTool = "CaptureClear"
                };
            }

            if (string.Equals(method, Fatbeans.MCP.Capture.CaptureMethodNames.Status, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = Fatbeans.MCP.Capture.CaptureMethodNames.Status,
                    description = McpMethodDescriptions.CaptureStatus,
                    handledLocally = false,
                    paramsSchema = new { },
                    mcpTool = "CaptureStatus"
                };
            }

            if (string.Equals(method, Fatbeans.MCP.Capture.CaptureMethodNames.ConfigList, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = Fatbeans.MCP.Capture.CaptureMethodNames.ConfigList,
                    description = McpMethodDescriptions.CaptureConfigList,
                    handledLocally = false,
                    paramsSchema = new { },
                    mcpTool = "CaptureConfigList"
                };
            }

            if (string.Equals(method, Fatbeans.MCP.Capture.CaptureMethodNames.ConfigSelect, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = Fatbeans.MCP.Capture.CaptureMethodNames.ConfigSelect,
                    description = McpMethodDescriptions.CaptureConfigSelect,
                    handledLocally = false,
                    paramsSchema = new
                    {
                        configId = "可选，抓包配置 ID。",
                        configName = "可选，抓包配置名称。"
                    },
                    mcpTool = "CaptureConfigSelect"
                };
            }

            if (string.Equals(method, Fatbeans.MCP.Capture.CaptureMethodNames.ConfigCreate, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = Fatbeans.MCP.Capture.CaptureMethodNames.ConfigCreate,
                    description = McpMethodDescriptions.CaptureConfigCreate,
                    handledLocally = false,
                    paramsSchema = new
                    {
                        configName = "可选，新配置名称。",
                        expression = "可选，自定义抓包表达式。支持 and、or、括号、==、!=、<、<=、>、>=、Contains(...)、!Contains(...)、Regular(...)、!Regular(...)；常见字段包括 ip.SrcAddr、tcp.SrcPort、ip.DstAddr、tcp.DstPort、udp.SrcPort、udp.DstPort、URL、RequestMethod、RequestBodyText、ResponseBodyText。",
                        rangeType = "可选，抓包范围类型，例如 All、OnlySend、OnlyRev、CustomCondition。",
                        tcp = "可选，是否启用 TCP 抓包。",
                        udp = "可选，是否启用 UDP 抓包。",
                        ipv6 = "可选，是否启用 IPv6 抓包。",
                        icmp = "可选，是否启用 ICMP 抓包。",
                        webSocket = "可选，是否启用 WebSocket 抓包。",
                        http = "可选，是否启用 HTTP 抓包。",
                        selectAfterCreate = "可选，创建后是否自动切换为当前配置。"
                    },
                    mcpTool = "CaptureConfigCreate"
                };
            }

            if (string.Equals(method, Fatbeans.MCP.Capture.CaptureMethodNames.ConfigGet, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = Fatbeans.MCP.Capture.CaptureMethodNames.ConfigGet,
                    description = McpMethodDescriptions.CaptureConfigGet,
                    handledLocally = false,
                    paramsSchema = new { },
                    mcpTool = "CaptureConfigGet"
                };
            }

            if (string.Equals(method, Fatbeans.MCP.Capture.CaptureMethodNames.TargetAll, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = Fatbeans.MCP.Capture.CaptureMethodNames.TargetAll,
                    description = McpMethodDescriptions.CaptureTargetAll,
                    handledLocally = false,
                    paramsSchema = new { },
                    mcpTool = "CaptureTargetAll"
                };
            }

            if (string.Equals(method, Fatbeans.MCP.Capture.CaptureMethodNames.TargetProcessIds, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = Fatbeans.MCP.Capture.CaptureMethodNames.TargetProcessIds,
                    description = "将抓包目标设置为一个或多个指定 PID。可传单个 processId，或传 processIds 数组；PID 必须是正整数。适用于已知目标进程 ID 的定向抓包场景。抓包进行中时不能变更抓包目标，必须先停止抓包再调用。",
                    handledLocally = false,
                    paramsSchema = new
                    {
                        processIds = "可选，一个或多个进程 PID。",
                        processId = "可选，单个进程 PID。"
                    },
                    mcpTool = "CaptureTargetProcessIds"
                };
            }

            if (string.Equals(method, Fatbeans.MCP.Capture.CaptureMethodNames.TargetProcessNames, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = Fatbeans.MCP.Capture.CaptureMethodNames.TargetProcessNames,
                    description = "将抓包目标设置为一个或多个进程名，不要带扩展名。可传单个 processName，或传 processNames 数组；推荐写成 chrome、WeChat、notepad，不要写 chrome.exe。适用于跨次运行仍希望按进程名定向抓包的场景。抓包进行中时不能变更抓包目标，必须先停止抓包再调用。",
                    handledLocally = false,
                    paramsSchema = new
                    {
                        processNames = "可选，一个或多个进程名，不要带 .exe 扩展名。",
                        processName = "可选，单个进程名，不要带 .exe 扩展名。"
                    },
                    mcpTool = "CaptureTargetProcessNames"
                };
            }

            if (string.Equals(method, Fatbeans.MCP.Capture.CaptureMethodNames.TargetSelf, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = Fatbeans.MCP.Capture.CaptureMethodNames.TargetSelf,
                    description = "将抓包目标设置为程序自身相关进程。通常会根据当前运行模式自动选择 Fatbeans 或 FatbeansSocks5Server 相关进程，适用于需要仅观察本程序自身通信的场景。抓包进行中时不能变更抓包目标，必须先停止抓包再调用。",
                    handledLocally = false,
                    paramsSchema = new { },
                    mcpTool = "CaptureTargetSelf"
                };
            }

            if (string.Equals(method, Fatbeans.MCP.Capture.CaptureMethodNames.TargetLaunchAndStart, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = Fatbeans.MCP.Capture.CaptureMethodNames.TargetLaunchAndStart,
                    description = "先启动指定程序，再自动将抓包目标切换为该进程并立即开始定向抓包。filePath 必须是目标程序完整路径，arguments 为可选启动参数。适用于需要启动某个 EXE 后立刻只抓它流量的场景。抓包进行中时不能变更抓包目标，必须先停止抓包再调用。",
                    handledLocally = false,
                    paramsSchema = new
                    {
                        filePath = "必填，要启动的目标程序完整路径。",
                        arguments = "可选，启动目标程序时附带的命令行参数。"
                    },
                    mcpTool = "CaptureTargetLaunchAndStart"
                };
            }

            if (string.Equals(method, Fatbeans.MCP.Client.Features.PacketFeature.PacketMethodNames.List, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = Fatbeans.MCP.Client.Features.PacketFeature.PacketMethodNames.List,
                    description = McpMethodDescriptions.PacketList,
                    handledLocally = false,
                    paramsSchema = new
                    {
                        pageIndex = "可选，页码，从 1 开始。",
                        pageSize = "可选，每页返回的封包数量。"
                    },
                    mcpTool = "PacketList"
                };
            }

            if (string.Equals(method, Fatbeans.MCP.Client.Features.PacketFeature.PacketMethodNames.SummaryGet, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = Fatbeans.MCP.Client.Features.PacketFeature.PacketMethodNames.SummaryGet,
                    description = McpMethodDescriptions.PacketSummaryGet,
                    handledLocally = false,
                    paramsSchema = new
                    {
                        guid = "可选，封包 GUID。",
                        index = "可选，封包在当前列表中的索引。"
                    },
                    mcpTool = "PacketSummaryGet"
                };
            }

            if (string.Equals(method, Fatbeans.MCP.Client.Features.PacketFeature.PacketMethodNames.Search, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = Fatbeans.MCP.Client.Features.PacketFeature.PacketMethodNames.Search,
                    description = McpMethodDescriptions.PacketSearch,
                    handledLocally = false,
                    paramsSchema = new
                    {
                        searchValue = "必填，搜索内容。",
                        searchType = "可选，搜索类型，可用值包括 Text、Hex、HexRegularExpressions、TextRegularExpressions。",
                        startIndex = "可选，从哪个列表索引开始搜索。",
                        isMatchWord = "可选，是否全字匹配，仅 Text 搜索时有意义。",
                        isCaseSensitive = "可选，是否区分大小写。"
                    },
                    mcpTool = "PacketSearch"
                };
            }

            if (string.Equals(method, Fatbeans.MCP.Client.Features.PacketFeature.PacketMethodNames.MemoGet, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = Fatbeans.MCP.Client.Features.PacketFeature.PacketMethodNames.MemoGet,
                    description = McpMethodDescriptions.PacketMemoGet,
                    handledLocally = false,
                    paramsSchema = new
                    {
                        guid = "可选，单个封包 GUID。",
                        index = "可选，单个封包索引。",
                        guids = "可选，多个封包 GUID。",
                        indexes = "可选，多个封包索引。"
                    },
                    mcpTool = "PacketMemoGet"
                };
            }

            if (string.Equals(method, Fatbeans.MCP.Client.Features.PacketFeature.PacketMethodNames.MemoSet, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = Fatbeans.MCP.Client.Features.PacketFeature.PacketMethodNames.MemoSet,
                    description = McpMethodDescriptions.PacketMemoSet,
                    handledLocally = false,
                    paramsSchema = new
                    {
                        memo = "必填，要写入的备注文本。",
                        guid = "可选，单个封包 GUID。",
                        index = "可选，单个封包索引。",
                        guids = "可选，多个封包 GUID。",
                        indexes = "可选，多个封包索引。"
                    },
                    mcpTool = "PacketMemoSet"
                };
            }

            if (string.Equals(method, Fatbeans.MCP.Client.Features.PacketFeature.PacketMethodNames.Resend, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = Fatbeans.MCP.Client.Features.PacketFeature.PacketMethodNames.Resend,
                    description = McpMethodDescriptions.PacketResend,
                    handledLocally = false,
                    paramsSchema = new
                    {
                        guid = "可选，单个封包 GUID。",
                        index = "可选，单个封包索引。",
                        guids = "可选，多个封包 GUID。",
                        indexes = "可选，多个封包索引。"
                    },
                    mcpTool = "PacketResend"
                };
            }

            if (string.Equals(method, Fatbeans.MCP.Client.Features.PacketFeature.PacketMethodNames.ModifyAndResend, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = Fatbeans.MCP.Client.Features.PacketFeature.PacketMethodNames.ModifyAndResend,
                    description = McpMethodDescriptions.PacketModifyAndResend,
                    handledLocally = false,
                    paramsSchema = new
                    {
                        guid = "可选，封包 GUID。",
                        index = "可选，封包索引。",
                        hexData = "可选，新的十六进制数据。",
                        base64Data = "可选，新的 Base64 数据。",
                        textData = "可选，新的文本数据。",
                        textEncoding = "可选，文本编码名称。",
                        requestMethod = "可选，HTTP/Https 请求的新方法。",
                        url = "可选，HTTP/Https 请求的新 URL。",
                        requestHeaders = "可选，HTTP/Https 请求头完整文本。",
                        requestBodyHex = "可选，HTTP/Https 请求体新的十六进制数据。",
                        requestBodyBase64 = "可选，HTTP/Https 请求体新的 Base64 数据。",
                        requestBodyText = "可选，HTTP/Https 请求体新的文本内容。"
                    },
                    mcpTool = "PacketModifyAndResend"
                };
            }

            if (string.Equals(method, Fatbeans.MCP.Client.Features.PacketFeature.PacketMethodNames.Convert, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = Fatbeans.MCP.Client.Features.PacketFeature.PacketMethodNames.Convert,
                    description = McpMethodDescriptions.PacketConvert,
                    handledLocally = false,
                    paramsSchema = new
                    {
                        format = "必填，目标格式，例如 Hex、Base64、Text、CSharpArray。",
                        guid = "可选，封包 GUID。",
                        index = "可选，封包索引。",
                        textEncoding = "可选，Text 格式转换时使用的编码名称。"
                    },
                    mcpTool = "PacketConvert"
                };
            }

            if (string.Equals(method, Fatbeans.MCP.Client.Features.PacketFeature.PacketMethodNames.ListNote, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = Fatbeans.MCP.Client.Features.PacketFeature.PacketMethodNames.ListNote,
                    description = McpMethodDescriptions.PacketListNote,
                    handledLocally = false,
                    paramsSchema = new
                    {
                        guid = "可选，封包 GUID。",
                        index = "可选，封包索引。"
                    },
                    mcpTool = "PacketListNote"
                };
            }

            if (string.Equals(method, Fatbeans.MCP.Client.Features.PacketFeature.PacketMethodNames.EditNote, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = Fatbeans.MCP.Client.Features.PacketFeature.PacketMethodNames.EditNote,
                    description = McpMethodDescriptions.PacketEditNote,
                    handledLocally = false,
                    paramsSchema = new
                    {
                        memo = "必填，注释文本。",
                        startOffset = "必填，注释开始偏移。",
                        endOffset = "必填，注释结束偏移。",
                        guid = "可选，封包 GUID。",
                        index = "可选，封包索引。"
                    },
                    mcpTool = "PacketEditNote"
                };
            }

            if (string.Equals(method, Fatbeans.MCP.Client.Features.PacketFeature.PacketMethodNames.DelNote, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = Fatbeans.MCP.Client.Features.PacketFeature.PacketMethodNames.DelNote,
                    description = McpMethodDescriptions.PacketDelNote,
                    handledLocally = false,
                    paramsSchema = new
                    {
                        startOffset = "必填，注释开始偏移。",
                        endOffset = "必填，注释结束偏移。",
                        guid = "可选，封包 GUID。",
                        index = "可选，封包索引。"
                    },
                    mcpTool = "PacketDelNote"
                };
            }

            if (string.Equals(method, Fatbeans.MCP.Client.Features.PacketFeature.PacketMethodNames.SetColor, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = Fatbeans.MCP.Client.Features.PacketFeature.PacketMethodNames.SetColor,
                    description = McpMethodDescriptions.PacketSetColor,
                    handledLocally = false,
                    paramsSchema = new
                    {
                        colorFlag = "必填，颜色标识，0 表示默认颜色，1-8 表示不同颜色。",
                        guid = "可选，单个封包 GUID。",
                        index = "可选，单个封包索引。",
                        guids = "可选，多个封包 GUID。",
                        indexes = "可选，多个封包索引。"
                    },
                    mcpTool = "PacketSetColor"
                };
            }

            if (string.Equals(method, Fatbeans.MCP.Client.Features.InterceptFeature.InterceptMethodNames.RuleList, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = Fatbeans.MCP.Client.Features.InterceptFeature.InterceptMethodNames.RuleList,
                    description = McpMethodDescriptions.InterceptRuleList,
                    handledLocally = false,
                    paramsSchema = new { },
                    mcpTool = "InterceptRuleList"
                };
            }

            if (string.Equals(method, Fatbeans.MCP.Client.Features.InterceptFeature.InterceptMethodNames.RuleCreate, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = Fatbeans.MCP.Client.Features.InterceptFeature.InterceptMethodNames.RuleCreate,
                    description = McpMethodDescriptions.InterceptRuleCreate,
                    handledLocally = false,
                    paramsSchema = new
                    {
                        ruleId = "可选，规则 ID；不传时自动生成。",
                        ruleName = "可选，规则名称；不传时使用默认名称。",
                        interceptExpression = "必填，拦截条件表达式。",
                        passExpression = "可选，放行条件表达式。",
                        isEnable = "可选，是否创建后立即启用。"
                    },
                    mcpTool = "InterceptRuleCreate"
                };
            }

            if (string.Equals(method, Fatbeans.MCP.Client.Features.InterceptFeature.InterceptMethodNames.RuleUpdate, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = Fatbeans.MCP.Client.Features.InterceptFeature.InterceptMethodNames.RuleUpdate,
                    description = McpMethodDescriptions.InterceptRuleUpdate,
                    handledLocally = false,
                    paramsSchema = new
                    {
                        ruleId = "必填，要修改的规则 ID。",
                        ruleName = "可选，新的规则名称。",
                        interceptExpression = "可选，新的拦截条件表达式。",
                        passExpression = "可选，新的放行条件表达式；传空字符串可清空放行条件。",
                        isEnable = "可选，是否启用该规则。"
                    },
                    mcpTool = "InterceptRuleUpdate"
                };
            }

            if (string.Equals(method, Fatbeans.MCP.Client.Features.InterceptFeature.InterceptMethodNames.RuleDelete, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = Fatbeans.MCP.Client.Features.InterceptFeature.InterceptMethodNames.RuleDelete,
                    description = McpMethodDescriptions.InterceptRuleDelete,
                    handledLocally = false,
                    paramsSchema = new
                    {
                        ruleId = "可选，单个规则 ID。",
                        ruleIds = "可选，多个规则 ID。"
                    },
                    mcpTool = "InterceptRuleDelete"
                };
            }

            if (string.Equals(method, Fatbeans.MCP.Client.Features.InterceptFeature.InterceptMethodNames.RuleEnable, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = Fatbeans.MCP.Client.Features.InterceptFeature.InterceptMethodNames.RuleEnable,
                    description = McpMethodDescriptions.InterceptRuleEnable,
                    handledLocally = false,
                    paramsSchema = new
                    {
                        ruleId = "可选，单个规则 ID。",
                        ruleIds = "可选，多个规则 ID。"
                    },
                    mcpTool = "InterceptRuleEnable"
                };
            }

            if (string.Equals(method, Fatbeans.MCP.Client.Features.InterceptFeature.InterceptMethodNames.RuleDisable, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = Fatbeans.MCP.Client.Features.InterceptFeature.InterceptMethodNames.RuleDisable,
                    description = McpMethodDescriptions.InterceptRuleDisable,
                    handledLocally = false,
                    paramsSchema = new
                    {
                        ruleId = "可选，单个规则 ID。",
                        ruleIds = "可选，多个规则 ID。"
                    },
                    mcpTool = "InterceptRuleDisable"
                };
            }

            if (string.Equals(method, Fatbeans.MCP.Client.Features.InterceptFeature.InterceptMethodNames.RuleClone, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = Fatbeans.MCP.Client.Features.InterceptFeature.InterceptMethodNames.RuleClone,
                    description = McpMethodDescriptions.InterceptRuleClone,
                    handledLocally = false,
                    paramsSchema = new
                    {
                        ruleId = "可选，单个规则 ID。",
                        ruleIds = "可选，多个规则 ID。",
                        newRuleName = "可选，复制后的新规则名称。"
                    },
                    mcpTool = "InterceptRuleClone"
                };
            }

            if (string.Equals(method, ModifyMethodNames.RuleList, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = ModifyMethodNames.RuleList,
                    description = McpMethodDescriptions.ModifyRuleList,
                    handledLocally = false,
                    paramsSchema = new
                    {
                        info = McpMethodDescriptions.ModifyRuleListParamNone
                    },
                    mcpTool = "ModifyRuleList"
                };
            }

            if (string.Equals(method, ModifyMethodNames.RuleCreate, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = ModifyMethodNames.RuleCreate,
                    description = McpMethodDescriptions.ModifyRuleCreate,
                    handledLocally = false,
                    paramsSchema = new
                    {
                        ruleId = McpMethodDescriptions.ModifyRuleRuleIdOptional,
                        ruleName = McpMethodDescriptions.ModifyRuleRuleNameOptional,
                        sortId = McpMethodDescriptions.ModifyRuleSortIdOptional,
                        replaceNumber = McpMethodDescriptions.ModifyRuleReplaceNumberOptional,
                        currReplaceNumber = McpMethodDescriptions.ModifyRuleCurrReplaceNumberOptional,
                        isEnable = McpMethodDescriptions.ModifyRuleIsEnableOptional,
                        ruleType = McpMethodDescriptions.ModifyRuleRuleTypeOptional,
                        searchType = McpMethodDescriptions.ModifyRuleSearchTypeOptional,
                        replaceType = McpMethodDescriptions.ModifyRuleReplaceTypeOptional,
                        expression = McpMethodDescriptions.ModifyRuleExpressionOptional,
                        searchContent = McpMethodDescriptions.ModifyRuleSearchContentOptional,
                        replaceContent = McpMethodDescriptions.ModifyRuleReplaceContentOptional,
                        searchGridJson = McpMethodDescriptions.ModifyRuleGridJsonOptional,
                        replaceGridJson = McpMethodDescriptions.ModifyRuleGridJsonOptional,
                        advStepRuleJson = McpMethodDescriptions.ModifyRuleStepRuleJsonOptional,
                        fullReplaceGridJson = McpMethodDescriptions.ModifyRuleGridJsonOptional,
                        fullAdvStepRuleJson = McpMethodDescriptions.ModifyRuleStepRuleJsonOptional,
                        wpeSearchGridJson = McpMethodDescriptions.ModifyRuleGridJsonOptional,
                        wpeReplaceGridJson = McpMethodDescriptions.ModifyRuleGridJsonOptional,
                        wpeAdvStepRuleJson = McpMethodDescriptions.ModifyRuleStepRuleJsonOptional,
                        wpeSearchGridExcludeJson = McpMethodDescriptions.ModifyRuleGridJsonOptional,
                        wpeChkHead = McpMethodDescriptions.ModifyRuleWpeChkHeadOptional,
                        wpeTxtHeadHex = McpMethodDescriptions.ModifyRuleWpeTxtHeadHexOptional,
                        wpeChkPacketLen = McpMethodDescriptions.ModifyRuleWpeChkPacketLenOptional,
                        wpeTxtMinPacketLen = McpMethodDescriptions.ModifyRuleWpeTxtMinPacketLenOptional,
                        wpeTxtMaxPacketLen = McpMethodDescriptions.ModifyRuleWpeTxtMaxPacketLenOptional,
                        wpeChkSrcIP = McpMethodDescriptions.ModifyRuleWpeChkSrcIPOptional,
                        wpeTxtSrcIP = McpMethodDescriptions.ModifyRuleWpeTxtSrcIPOptional,
                        wpeChkDstIP = McpMethodDescriptions.ModifyRuleWpeChkDstIPOptional,
                        wpeTxtDstIP = McpMethodDescriptions.ModifyRuleWpeTxtDstIPOptional,
                        wpeChkSrcPort = McpMethodDescriptions.ModifyRuleWpeChkSrcPortOptional,
                        wpeTxtSrcPort = McpMethodDescriptions.ModifyRuleWpeTxtSrcPortOptional,
                        wpeChkDstPort = McpMethodDescriptions.ModifyRuleWpeChkDstPortOptional,
                        wpeTxtDstPort = McpMethodDescriptions.ModifyRuleWpeTxtDstPortOptional,
                        wpeTxtSearchHex = McpMethodDescriptions.ModifyRuleWpeTxtSearchHexOptional,
                        wpeRbModifyLocation = McpMethodDescriptions.ModifyRuleWpeRbModifyLocationOptional,
                        wpetxtModifyLocation2Offset = McpMethodDescriptions.ModifyRuleWpetxtModifyLocation2OffsetOptional,
                        wpeIsOnlyReplaceOne = McpMethodDescriptions.ModifyRuleWpeIsOnlyReplaceOneOptional,
                        wpeChkHeadExclude = McpMethodDescriptions.ModifyRuleWpeChkHeadExcludeOptional,
                        wpeTxtHeadHexExclude = McpMethodDescriptions.ModifyRuleWpeTxtHeadHexExcludeOptional,
                        wpeChkPacketLenExclude = McpMethodDescriptions.ModifyRuleWpeChkPacketLenExcludeOptional,
                        wpeTxtMinPacketLenExclude = McpMethodDescriptions.ModifyRuleWpeTxtMinPacketLenExcludeOptional,
                        wpeTxtMaxPacketLenExclude = McpMethodDescriptions.ModifyRuleWpeTxtMaxPacketLenExcludeOptional,
                        wpeChkSrcIPExclude = McpMethodDescriptions.ModifyRuleWpeChkSrcIPExcludeOptional,
                        wpeTxtSrcIPExclude = McpMethodDescriptions.ModifyRuleWpeTxtSrcIPExcludeOptional,
                        wpeChkDstIPExclude = McpMethodDescriptions.ModifyRuleWpeChkDstIPExcludeOptional,
                        wpeTxtDstIPExclude = McpMethodDescriptions.ModifyRuleWpeTxtDstIPExcludeOptional,
                        wpeChkSrcPortExclude = McpMethodDescriptions.ModifyRuleWpeChkSrcPortExcludeOptional,
                        wpeTxtSrcPortExclude = McpMethodDescriptions.ModifyRuleWpeTxtSrcPortExcludeOptional,
                        wpeChkDstPortExclude = McpMethodDescriptions.ModifyRuleWpeChkDstPortExcludeOptional,
                        wpeTxtDstPortExclude = McpMethodDescriptions.ModifyRuleWpeTxtDstPortExcludeOptional
                    },
                    mcpTool = "ModifyRuleCreate"
                };
            }

            if (string.Equals(method, ModifyMethodNames.RuleUpdate, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = ModifyMethodNames.RuleUpdate,
                    description = McpMethodDescriptions.ModifyRuleUpdate,
                    handledLocally = false,
                    paramsSchema = new
                    {
                        ruleId = McpMethodDescriptions.ModifyRuleRuleIdRequired,
                        ruleName = McpMethodDescriptions.ModifyRuleRuleNameOptional,
                        sortId = McpMethodDescriptions.ModifyRuleSortIdOptional,
                        replaceNumber = McpMethodDescriptions.ModifyRuleReplaceNumberOptional,
                        currReplaceNumber = McpMethodDescriptions.ModifyRuleCurrReplaceNumberOptional,
                        isEnable = McpMethodDescriptions.ModifyRuleIsEnableOptional,
                        ruleType = McpMethodDescriptions.ModifyRuleRuleTypeOptional,
                        searchType = McpMethodDescriptions.ModifyRuleSearchTypeOptional,
                        replaceType = McpMethodDescriptions.ModifyRuleReplaceTypeOptional,
                        expression = McpMethodDescriptions.ModifyRuleExpressionOptional,
                        searchContent = McpMethodDescriptions.ModifyRuleSearchContentOptional,
                        replaceContent = McpMethodDescriptions.ModifyRuleReplaceContentOptional,
                        searchGridJson = McpMethodDescriptions.ModifyRuleGridJsonOptional,
                        replaceGridJson = McpMethodDescriptions.ModifyRuleGridJsonOptional,
                        advStepRuleJson = McpMethodDescriptions.ModifyRuleStepRuleJsonOptional,
                        fullReplaceGridJson = McpMethodDescriptions.ModifyRuleGridJsonOptional,
                        fullAdvStepRuleJson = McpMethodDescriptions.ModifyRuleStepRuleJsonOptional,
                        wpeSearchGridJson = McpMethodDescriptions.ModifyRuleGridJsonOptional,
                        wpeReplaceGridJson = McpMethodDescriptions.ModifyRuleGridJsonOptional,
                        wpeAdvStepRuleJson = McpMethodDescriptions.ModifyRuleStepRuleJsonOptional,
                        wpeSearchGridExcludeJson = McpMethodDescriptions.ModifyRuleGridJsonOptional,
                        wpeChkHead = McpMethodDescriptions.ModifyRuleWpeChkHeadOptional,
                        wpeTxtHeadHex = McpMethodDescriptions.ModifyRuleWpeTxtHeadHexOptional,
                        wpeChkPacketLen = McpMethodDescriptions.ModifyRuleWpeChkPacketLenOptional,
                        wpeTxtMinPacketLen = McpMethodDescriptions.ModifyRuleWpeTxtMinPacketLenOptional,
                        wpeTxtMaxPacketLen = McpMethodDescriptions.ModifyRuleWpeTxtMaxPacketLenOptional,
                        wpeChkSrcIP = McpMethodDescriptions.ModifyRuleWpeChkSrcIPOptional,
                        wpeTxtSrcIP = McpMethodDescriptions.ModifyRuleWpeTxtSrcIPOptional,
                        wpeChkDstIP = McpMethodDescriptions.ModifyRuleWpeChkDstIPOptional,
                        wpeTxtDstIP = McpMethodDescriptions.ModifyRuleWpeTxtDstIPOptional,
                        wpeChkSrcPort = McpMethodDescriptions.ModifyRuleWpeChkSrcPortOptional,
                        wpeTxtSrcPort = McpMethodDescriptions.ModifyRuleWpeTxtSrcPortOptional,
                        wpeChkDstPort = McpMethodDescriptions.ModifyRuleWpeChkDstPortOptional,
                        wpeTxtDstPort = McpMethodDescriptions.ModifyRuleWpeTxtDstPortOptional,
                        wpeTxtSearchHex = McpMethodDescriptions.ModifyRuleWpeTxtSearchHexOptional,
                        wpeRbModifyLocation = McpMethodDescriptions.ModifyRuleWpeRbModifyLocationOptional,
                        wpetxtModifyLocation2Offset = McpMethodDescriptions.ModifyRuleWpetxtModifyLocation2OffsetOptional,
                        wpeIsOnlyReplaceOne = McpMethodDescriptions.ModifyRuleWpeIsOnlyReplaceOneOptional,
                        wpeChkHeadExclude = McpMethodDescriptions.ModifyRuleWpeChkHeadExcludeOptional,
                        wpeTxtHeadHexExclude = McpMethodDescriptions.ModifyRuleWpeTxtHeadHexExcludeOptional,
                        wpeChkPacketLenExclude = McpMethodDescriptions.ModifyRuleWpeChkPacketLenExcludeOptional,
                        wpeTxtMinPacketLenExclude = McpMethodDescriptions.ModifyRuleWpeTxtMinPacketLenExcludeOptional,
                        wpeTxtMaxPacketLenExclude = McpMethodDescriptions.ModifyRuleWpeTxtMaxPacketLenExcludeOptional,
                        wpeChkSrcIPExclude = McpMethodDescriptions.ModifyRuleWpeChkSrcIPExcludeOptional,
                        wpeTxtSrcIPExclude = McpMethodDescriptions.ModifyRuleWpeTxtSrcIPExcludeOptional,
                        wpeChkDstIPExclude = McpMethodDescriptions.ModifyRuleWpeChkDstIPExcludeOptional,
                        wpeTxtDstIPExclude = McpMethodDescriptions.ModifyRuleWpeTxtDstIPExcludeOptional,
                        wpeChkSrcPortExclude = McpMethodDescriptions.ModifyRuleWpeChkSrcPortExcludeOptional,
                        wpeTxtSrcPortExclude = McpMethodDescriptions.ModifyRuleWpeTxtSrcPortExcludeOptional,
                        wpeChkDstPortExclude = McpMethodDescriptions.ModifyRuleWpeChkDstPortExcludeOptional,
                        wpeTxtDstPortExclude = McpMethodDescriptions.ModifyRuleWpeTxtDstPortExcludeOptional
                    },
                    mcpTool = "ModifyRuleUpdate"
                };
            }

            if (string.Equals(method, ModifyMethodNames.RuleCreateHttp, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = ModifyMethodNames.RuleCreateHttp,
                    description = McpMethodDescriptions.ModifyRuleCreateHttp,
                    handledLocally = false,
                    paramsSchema = new
                    {
                        ruleId = McpMethodDescriptions.ModifyRuleRuleIdOptional,
                        ruleName = McpMethodDescriptions.ModifyRuleRuleNameOptional,
                        sortId = McpMethodDescriptions.ModifyRuleSortIdOptional,
                        replaceNumber = McpMethodDescriptions.ModifyRuleReplaceNumberOptional,
                        currReplaceNumber = McpMethodDescriptions.ModifyRuleCurrReplaceNumberOptional,
                        isEnable = McpMethodDescriptions.ModifyRuleIsEnableOptional,
                        expression = McpMethodDescriptions.ModifyRuleExpressionOptional,
                        requestReplaceType = McpMethodDescriptions.ModifyRuleRequestReplaceTypeOptional,
                        requestSearchText = McpMethodDescriptions.ModifyRuleRequestSearchTextOptional,
                        requestReplaceText = McpMethodDescriptions.ModifyRuleRequestReplaceTextOptional,
                        requestSearchHexJson = McpMethodDescriptions.ModifyRuleRequestSearchHexJsonOptional,
                        requestReplaceHexJson = McpMethodDescriptions.ModifyRuleRequestReplaceHexJsonOptional,
                        responseReplaceType = McpMethodDescriptions.ModifyRuleResponseReplaceTypeOptional,
                        responseSearchText = McpMethodDescriptions.ModifyRuleResponseSearchTextOptional,
                        responseReplaceText = McpMethodDescriptions.ModifyRuleResponseReplaceTextOptional,
                        responseSearchHexJson = McpMethodDescriptions.ModifyRuleResponseSearchHexJsonOptional,
                        responseReplaceHexJson = McpMethodDescriptions.ModifyRuleResponseReplaceHexJsonOptional,
                        urlQueryReplacesJson = McpMethodDescriptions.ModifyRuleUrlQueryReplacesJsonOptional,
                        requestHeadReplacesJson = McpMethodDescriptions.ModifyRuleRequestHeadReplacesJsonOptional,
                        responseHeadReplacesJson = McpMethodDescriptions.ModifyRuleResponseHeadReplacesJsonOptional
                    },
                    mcpTool = "ModifyRuleCreateHttp"
                };
            }

            if (string.Equals(method, ModifyMethodNames.RuleUpdateHttp, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = ModifyMethodNames.RuleUpdateHttp,
                    description = McpMethodDescriptions.ModifyRuleUpdateHttp,
                    handledLocally = false,
                    paramsSchema = new
                    {
                        ruleId = McpMethodDescriptions.ModifyRuleRuleIdRequired,
                        ruleName = McpMethodDescriptions.ModifyRuleRuleNameOptional,
                        sortId = McpMethodDescriptions.ModifyRuleSortIdOptional,
                        replaceNumber = McpMethodDescriptions.ModifyRuleReplaceNumberOptional,
                        currReplaceNumber = McpMethodDescriptions.ModifyRuleCurrReplaceNumberOptional,
                        isEnable = McpMethodDescriptions.ModifyRuleIsEnableOptional,
                        expression = McpMethodDescriptions.ModifyRuleExpressionOptional,
                        requestReplaceType = McpMethodDescriptions.ModifyRuleRequestReplaceTypeOptional,
                        requestSearchText = McpMethodDescriptions.ModifyRuleRequestSearchTextOptional,
                        requestReplaceText = McpMethodDescriptions.ModifyRuleRequestReplaceTextOptional,
                        requestSearchHexJson = McpMethodDescriptions.ModifyRuleRequestSearchHexJsonOptional,
                        requestReplaceHexJson = McpMethodDescriptions.ModifyRuleRequestReplaceHexJsonOptional,
                        responseReplaceType = McpMethodDescriptions.ModifyRuleResponseReplaceTypeOptional,
                        responseSearchText = McpMethodDescriptions.ModifyRuleResponseSearchTextOptional,
                        responseReplaceText = McpMethodDescriptions.ModifyRuleResponseReplaceTextOptional,
                        responseSearchHexJson = McpMethodDescriptions.ModifyRuleResponseSearchHexJsonOptional,
                        responseReplaceHexJson = McpMethodDescriptions.ModifyRuleResponseReplaceHexJsonOptional,
                        urlQueryReplacesJson = McpMethodDescriptions.ModifyRuleUrlQueryReplacesJsonOptional,
                        requestHeadReplacesJson = McpMethodDescriptions.ModifyRuleRequestHeadReplacesJsonOptional,
                        responseHeadReplacesJson = McpMethodDescriptions.ModifyRuleResponseHeadReplacesJsonOptional
                    },
                    mcpTool = "ModifyRuleUpdateHttp"
                };
            }

            if (string.Equals(method, ModifyMethodNames.RuleDelete, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = ModifyMethodNames.RuleDelete,
                    description = McpMethodDescriptions.ModifyRuleDelete,
                    handledLocally = false,
                    paramsSchema = new
                    {
                        ruleId = McpMethodDescriptions.ModifyRuleRuleIdOptional,
                        ruleIds = McpMethodDescriptions.ModifyRuleRuleIdsOptional
                    },
                    mcpTool = "ModifyRuleDelete"
                };
            }

            if (string.Equals(method, ModifyMethodNames.RuleEnable, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = ModifyMethodNames.RuleEnable,
                    description = McpMethodDescriptions.ModifyRuleEnable,
                    handledLocally = false,
                    paramsSchema = new
                    {
                        ruleId = McpMethodDescriptions.ModifyRuleRuleIdOptional,
                        ruleIds = McpMethodDescriptions.ModifyRuleRuleIdsOptional
                    },
                    mcpTool = "ModifyRuleEnable"
                };
            }

            if (string.Equals(method, ModifyMethodNames.RuleDisable, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = ModifyMethodNames.RuleDisable,
                    description = McpMethodDescriptions.ModifyRuleDisable,
                    handledLocally = false,
                    paramsSchema = new
                    {
                        ruleId = McpMethodDescriptions.ModifyRuleRuleIdOptional,
                        ruleIds = McpMethodDescriptions.ModifyRuleRuleIdsOptional
                    },
                    mcpTool = "ModifyRuleDisable"
                };
            }

            if (string.Equals(method, ModifyMethodNames.RuleClone, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = ModifyMethodNames.RuleClone,
                    description = McpMethodDescriptions.ModifyRuleClone,
                    handledLocally = false,
                    paramsSchema = new
                    {
                        ruleId = McpMethodDescriptions.ModifyRuleRuleIdOptional,
                        ruleIds = McpMethodDescriptions.ModifyRuleRuleIdsOptional,
                        newRuleName = McpMethodDescriptions.ModifyRuleNewRuleNameOptional
                    },
                    mcpTool = "ModifyRuleClone"
                };
            }

            if (string.Equals(method, ResponserMethodNames.RuleList, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = ResponserMethodNames.RuleList,
                    description = McpMethodDescriptions.ResponserRuleList,
                    handledLocally = false,
                    paramsSchema = new
                    {
                        info = McpMethodDescriptions.ResponserRuleListParamNone
                    },
                    mcpTool = "ResponserRuleList"
                };
            }

            if (string.Equals(method, ResponserMethodNames.RuleCreate, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = ResponserMethodNames.RuleCreate,
                    description = McpMethodDescriptions.ResponserRuleCreate,
                    handledLocally = false,
                    paramsSchema = new
                    {
                        ruleId = McpMethodDescriptions.ResponserRuleRuleIdOptional,
                        ruleName = McpMethodDescriptions.ResponserRuleRuleNameOptional,
                        sortId = McpMethodDescriptions.ResponserRuleSortIdOptional,
                        srcIP = McpMethodDescriptions.ResponserRuleSrcIPOptional,
                        srcPort = McpMethodDescriptions.ResponserRuleSrcPortOptional,
                        delayTime = McpMethodDescriptions.ResponserRuleDelayTimeOptional,
                        isEnable = McpMethodDescriptions.ResponserRuleIsEnableOptional,
                        searchGridJson = McpMethodDescriptions.ResponserRuleSearchGridJsonOptional,
                        searchHex = McpMethodDescriptions.ResponserRuleSearchHexOptional,
                        responseHex = McpMethodDescriptions.ResponserRuleResponseHexOptional,
                        advStepRuleJson = McpMethodDescriptions.ResponserRuleAdvStepRuleJsonOptional
                    },
                    mcpTool = "ResponserRuleCreate"
                };
            }

            if (string.Equals(method, ResponserMethodNames.RuleUpdate, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = ResponserMethodNames.RuleUpdate,
                    description = McpMethodDescriptions.ResponserRuleUpdate,
                    handledLocally = false,
                    paramsSchema = new
                    {
                        ruleId = McpMethodDescriptions.ResponserRuleRuleIdRequired,
                        ruleName = McpMethodDescriptions.ResponserRuleRuleNameOptional,
                        sortId = McpMethodDescriptions.ResponserRuleSortIdOptional,
                        srcIP = McpMethodDescriptions.ResponserRuleSrcIPOptional,
                        srcPort = McpMethodDescriptions.ResponserRuleSrcPortOptional,
                        delayTime = McpMethodDescriptions.ResponserRuleDelayTimeOptional,
                        isEnable = McpMethodDescriptions.ResponserRuleIsEnableOptional,
                        searchGridJson = McpMethodDescriptions.ResponserRuleSearchGridJsonOptional,
                        searchHex = McpMethodDescriptions.ResponserRuleSearchHexOptional,
                        responseHex = McpMethodDescriptions.ResponserRuleResponseHexOptional,
                        advStepRuleJson = McpMethodDescriptions.ResponserRuleAdvStepRuleJsonOptional
                    },
                    mcpTool = "ResponserRuleUpdate"
                };
            }

            if (string.Equals(method, ResponserMethodNames.RuleDelete, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = ResponserMethodNames.RuleDelete,
                    description = McpMethodDescriptions.ResponserRuleDelete,
                    handledLocally = false,
                    paramsSchema = new
                    {
                        ruleId = McpMethodDescriptions.ResponserRuleRuleIdOptional,
                        ruleIds = McpMethodDescriptions.ResponserRuleRuleIdsOptional
                    },
                    mcpTool = "ResponserRuleDelete"
                };
            }

            if (string.Equals(method, ResponserMethodNames.RuleEnable, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = ResponserMethodNames.RuleEnable,
                    description = McpMethodDescriptions.ResponserRuleEnable,
                    handledLocally = false,
                    paramsSchema = new
                    {
                        ruleId = McpMethodDescriptions.ResponserRuleRuleIdOptional,
                        ruleIds = McpMethodDescriptions.ResponserRuleRuleIdsOptional
                    },
                    mcpTool = "ResponserRuleEnable"
                };
            }

            if (string.Equals(method, ResponserMethodNames.RuleDisable, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = ResponserMethodNames.RuleDisable,
                    description = McpMethodDescriptions.ResponserRuleDisable,
                    handledLocally = false,
                    paramsSchema = new
                    {
                        ruleId = McpMethodDescriptions.ResponserRuleRuleIdOptional,
                        ruleIds = McpMethodDescriptions.ResponserRuleRuleIdsOptional
                    },
                    mcpTool = "ResponserRuleDisable"
                };
            }

            if (string.Equals(method, ResponserMethodNames.RuleClone, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = ResponserMethodNames.RuleClone,
                    description = McpMethodDescriptions.ResponserRuleClone,
                    handledLocally = false,
                    paramsSchema = new
                    {
                        ruleId = McpMethodDescriptions.ResponserRuleRuleIdOptional,
                        ruleIds = McpMethodDescriptions.ResponserRuleRuleIdsOptional,
                        newRuleName = McpMethodDescriptions.ResponserRuleNewRuleNameOptional
                    },
                    mcpTool = "ResponserRuleClone"
                };
            }

            if (string.Equals(method, Fatbeans.MCP.Client.Features.PacketFeature.PacketMethodNames.Get, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = Fatbeans.MCP.Client.Features.PacketFeature.PacketMethodNames.Get,
                    description = McpMethodDescriptions.PacketGet,
                    handledLocally = false,
                    paramsSchema = new
                    {
                        guid = "可选，封包 GUID。",
                        index = "可选，封包在当前列表中的索引。"
                    },
                    mcpTool = "PacketGet"
                };
            }

            if (string.Equals(method, Fatbeans.MCP.Client.Features.PacketFeature.PacketMethodNames.Count, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = Fatbeans.MCP.Client.Features.PacketFeature.PacketMethodNames.Count,
                    description = McpMethodDescriptions.PacketCount,
                    handledLocally = false,
                    paramsSchema = new { },
                    mcpTool = "PacketCount"
                };
            }

            if (string.Equals(method, HttpSenderMethodNames.SchemeList, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = HttpSenderMethodNames.SchemeList,
                    description = McpMethodDescriptions.HttpSenderSchemeList,
                    handledLocally = false,
                    paramsSchema = new { },
                    mcpTool = "HttpSenderSchemeList"
                };
            }

            if (string.Equals(method, HttpSenderMethodNames.SchemeCreate, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = HttpSenderMethodNames.SchemeCreate,
                    description = McpMethodDescriptions.HttpSenderSchemeCreate,
                    handledLocally = false,
                    paramsSchema = new
                    {
                        schemeName = "可选，方案名称。",
                        loopMode = "可选，循环模式，ListLoop 或 OneLoop。",
                        sendNumber = "可选，发送次数，<=0 表示无限次。",
                        sendIntervalMin = "可选，发送最小间隔，毫秒。",
                        sendIntervalMax = "可选，发送最大间隔，毫秒。"
                    },
                    mcpTool = "HttpSenderSchemeCreate"
                };
            }

            if (string.Equals(method, HttpSenderMethodNames.SchemeDelete, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = HttpSenderMethodNames.SchemeDelete,
                    description = McpMethodDescriptions.HttpSenderSchemeDelete,
                    handledLocally = false,
                    paramsSchema = new
                    {
                        schemeId = "必填，方案 ID。"
                    },
                    mcpTool = "HttpSenderSchemeDelete"
                };
            }

            if (string.Equals(method, HttpSenderMethodNames.SchemeRename, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = HttpSenderMethodNames.SchemeRename,
                    description = McpMethodDescriptions.HttpSenderSchemeRename,
                    handledLocally = false,
                    paramsSchema = new
                    {
                        schemeId = "必填，方案 ID。",
                        newSchemeName = "必填，新方案名称。"
                    },
                    mcpTool = "HttpSenderSchemeRename"
                };
            }

            if (string.Equals(method, HttpSenderMethodNames.SchemeClone, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = HttpSenderMethodNames.SchemeClone,
                    description = McpMethodDescriptions.HttpSenderSchemeClone,
                    handledLocally = false,
                    paramsSchema = new
                    {
                        schemeId = "必填，方案 ID。",
                        newSchemeName = "可选，新方案名称。"
                    },
                    mcpTool = "HttpSenderSchemeClone"
                };
            }

            if (string.Equals(method, HttpSenderMethodNames.PacketList, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = HttpSenderMethodNames.PacketList,
                    description = McpMethodDescriptions.HttpSenderPacketList,
                    handledLocally = false,
                    paramsSchema = new
                    {
                        schemeId = "必填，方案 ID。"
                    },
                    mcpTool = "HttpSenderPacketList"
                };
            }

            if (string.Equals(method, HttpSenderMethodNames.PacketAdd, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = HttpSenderMethodNames.PacketAdd,
                    description = McpMethodDescriptions.HttpSenderPacketAdd,
                    handledLocally = false,
                    paramsSchema = new
                    {
                        schemeId = "必填，方案 ID。",
                        memo = "可选，请求备注。",
                        rawRequest = "可选，完整原始 HTTP 请求文本。",
                        requestMethod = "可选，请求方法；未提供 rawRequest 时可用。",
                        url = "可选，请求 URL，必须是 http:// 或 https://；未提供 rawRequest 时可用。",
                        proto = "可选，请求协议版本，例如 HTTP/1.1。",
                        headers = "可选，请求头文本。",
                        bodyText = "可选，请求体文本，按 UTF-8 编码。",
                        sortId = "可选，排序号。",
                        isSelect = "可选，是否勾选发送。",
                        loops = "可选，请求自身循环次数。",
                        guid = "可选，从抓包导入时使用的 GUID。",
                        index = "可选，从抓包导入时使用的列表索引，从 1 开始。"
                    },
                    mcpTool = "HttpSenderPacketAdd"
                };
            }

            if (string.Equals(method, HttpSenderMethodNames.PacketUpdate, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = HttpSenderMethodNames.PacketUpdate,
                    description = McpMethodDescriptions.HttpSenderPacketUpdate,
                    handledLocally = false,
                    paramsSchema = new
                    {
                        schemeId = "必填，方案 ID。",
                        packetId = "必填，请求 ID。",
                        memo = "可选，请求备注。",
                        rawRequest = "可选，完整原始 HTTP 请求文本。",
                        requestMethod = "可选，请求方法；未提供 rawRequest 时可用。",
                        url = "可选，请求 URL，必须是 http:// 或 https://；未提供 rawRequest 时可用。",
                        proto = "可选，请求协议版本，例如 HTTP/1.1。",
                        headers = "可选，请求头文本。",
                        bodyText = "可选，请求体文本，按 UTF-8 编码。",
                        sortId = "可选，排序号。",
                        isSelect = "可选，是否勾选发送。",
                        loops = "可选，请求自身循环次数。",
                        guid = "可选，从抓包导入时使用的 GUID。",
                        index = "可选，从抓包导入时使用的列表索引，从 1 开始。"
                    },
                    mcpTool = "HttpSenderPacketUpdate"
                };
            }

            if (string.Equals(method, HttpSenderMethodNames.PacketDelete, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = HttpSenderMethodNames.PacketDelete,
                    description = McpMethodDescriptions.HttpSenderPacketDelete,
                    handledLocally = false,
                    paramsSchema = new
                    {
                        schemeId = "必填，方案 ID。",
                        packetId = "必填，请求 ID。"
                    },
                    mcpTool = "HttpSenderPacketDelete"
                };
            }

            if (string.Equals(method, HttpSenderMethodNames.PacketClone, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = HttpSenderMethodNames.PacketClone,
                    description = McpMethodDescriptions.HttpSenderPacketClone,
                    handledLocally = false,
                    paramsSchema = new
                    {
                        schemeId = "必填，方案 ID。",
                        packetId = "必填，请求 ID。"
                    },
                    mcpTool = "HttpSenderPacketClone"
                };
            }

            if (string.Equals(method, HttpSenderMethodNames.Start, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = HttpSenderMethodNames.Start,
                    description = McpMethodDescriptions.HttpSenderStart,
                    handledLocally = false,
                    paramsSchema = new
                    {
                        schemeId = "必填，方案 ID。"
                    },
                    mcpTool = "HttpSenderStart"
                };
            }

            if (string.Equals(method, HttpSenderMethodNames.Stop, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = HttpSenderMethodNames.Stop,
                    description = McpMethodDescriptions.HttpSenderStop,
                    handledLocally = false,
                    paramsSchema = new { },
                    mcpTool = "HttpSenderStop"
                };
            }

            if (string.Equals(method, HttpSenderMethodNames.Status, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = HttpSenderMethodNames.Status,
                    description = McpMethodDescriptions.HttpSenderStatus,
                    handledLocally = false,
                    paramsSchema = new { },
                    mcpTool = "HttpSenderStatus"
                };
            }

            if (string.Equals(method, ValueMethodNames.CategoryList, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = ValueMethodNames.CategoryList,
                    description = McpMethodDescriptions.ValueCategoryList,
                    handledLocally = false,
                    paramsSchema = new { },
                    mcpTool = "ValueCategoryList"
                };
            }

            if (string.Equals(method, ValueMethodNames.CategoryCreate, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = ValueMethodNames.CategoryCreate,
                    description = McpMethodDescriptions.ValueCategoryCreate,
                    handledLocally = false,
                    paramsSchema = new
                    {
                        categoryName = "可选，分类名称。"
                    },
                    mcpTool = "ValueCategoryCreate"
                };
            }

            if (string.Equals(method, ValueMethodNames.CategoryRename, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = ValueMethodNames.CategoryRename,
                    description = McpMethodDescriptions.ValueCategoryRename,
                    handledLocally = false,
                    paramsSchema = new
                    {
                        categoryId = "必填，分类 ID。",
                        newCategoryName = "必填，新分类名称。"
                    },
                    mcpTool = "ValueCategoryRename"
                };
            }

            if (string.Equals(method, ValueMethodNames.CategoryDelete, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = ValueMethodNames.CategoryDelete,
                    description = McpMethodDescriptions.ValueCategoryDelete,
                    handledLocally = false,
                    paramsSchema = new
                    {
                        categoryId = "必填，分类 ID。"
                    },
                    mcpTool = "ValueCategoryDelete"
                };
            }

            if (string.Equals(method, ValueMethodNames.CategoryClone, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = ValueMethodNames.CategoryClone,
                    description = McpMethodDescriptions.ValueCategoryClone,
                    handledLocally = false,
                    paramsSchema = new
                    {
                        categoryId = "必填，分类 ID。",
                        newCategoryName = "可选，新分类名称。"
                    },
                    mcpTool = "ValueCategoryClone"
                };
            }

            if (string.Equals(method, ValueMethodNames.List, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = ValueMethodNames.List,
                    description = McpMethodDescriptions.ValueList,
                    handledLocally = false,
                    paramsSchema = new
                    {
                        categoryId = "必填，分类 ID。"
                    },
                    mcpTool = "ValueList"
                };
            }

            if (string.Equals(method, ValueMethodNames.CreateSimple, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = ValueMethodNames.CreateSimple,
                    description = McpMethodDescriptions.ValueCreateSimple,
                    handledLocally = false,
                    paramsSchema = new
                    {
                        categoryId = "必填，分类 ID。",
                        valueName = "必填，值名称。",
                        dataType = "可选，数据类型：Int、Double、Bytes、String。",
                        simpleValue = "必填，固定值内容。",
                        byteEndian = "可选，字节序：BigEndian、LittleEndian。",
                        encodingType = "可选，字符串编码：UTF8、GB、Big5。"
                    },
                    mcpTool = "ValueCreateSimple"
                };
            }

            if (string.Equals(method, ValueMethodNames.CreateFromPacket, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = ValueMethodNames.CreateFromPacket,
                    description = McpMethodDescriptions.ValueCreateFromPacket,
                    handledLocally = false,
                    paramsSchema = new
                    {
                        categoryId = "必填，分类 ID。",
                        valueName = "必填，值名称。",
                        dataType = "可选，数据类型：Int、Double、Bytes、String。",
                        fromPacketSearchGridJson = "可选，封包匹配的 HexGridInfo JSON。",
                        searchHex = "可选，顺序 HEX 匹配串。",
                        fromPacketStartIndex = "必填，取值起始偏移。",
                        fromPacketLen = "必填，取值长度。",
                        byteEndian = "可选，字节序：BigEndian、LittleEndian。",
                        encodingType = "可选，字符串编码：UTF8、GB、Big5。"
                    },
                    mcpTool = "ValueCreateFromPacket"
                };
            }

            if (string.Equals(method, ValueMethodNames.CreateExpression, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = ValueMethodNames.CreateExpression,
                    description = McpMethodDescriptions.ValueCreateExpression,
                    handledLocally = false,
                    paramsSchema = new
                    {
                        categoryId = "必填，分类 ID。",
                        valueName = "必填，值名称。",
                        dataType = "可选，数据类型：Int、Double、Bytes、String。",
                        expression = "必填，表达式内容。",
                        byteEndian = "可选，字节序：BigEndian、LittleEndian。",
                        encodingType = "可选，字符串编码：UTF8、GB、Big5。"
                    },
                    mcpTool = "ValueCreateExpression"
                };
            }

            if (string.Equals(method, ValueMethodNames.Update, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = ValueMethodNames.Update,
                    description = McpMethodDescriptions.ValueUpdate,
                    handledLocally = false,
                    paramsSchema = new
                    {
                        valueId = "必填，值 ID。",
                        categoryId = "可选，目标分类 ID。",
                        valueName = "可选，新的值名称。",
                        valueType = "可选，值类型：Simple、FromPacket、Expression。",
                        dataType = "可选，数据类型：Int、Double、Bytes、String。",
                        simpleValue = "可选，简单值内容。",
                        fromPacketSearchGridJson = "可选，封包匹配的 HexGridInfo JSON。",
                        searchHex = "可选，顺序 HEX 匹配串。",
                        fromPacketStartIndex = "可选，取值起始偏移。",
                        fromPacketLen = "可选，取值长度。",
                        expression = "可选，表达式内容。",
                        byteEndian = "可选，字节序：BigEndian、LittleEndian。",
                        encodingType = "可选，字符串编码：UTF8、GB、Big5。"
                    },
                    mcpTool = "ValueUpdate"
                };
            }

            if (string.Equals(method, ValueMethodNames.Delete, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = ValueMethodNames.Delete,
                    description = McpMethodDescriptions.ValueDelete,
                    handledLocally = false,
                    paramsSchema = new
                    {
                        valueId = "必填，值 ID。"
                    },
                    mcpTool = "ValueDelete"
                };
            }

            if (string.Equals(method, ValueMethodNames.Clone, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = ValueMethodNames.Clone,
                    description = McpMethodDescriptions.ValueClone,
                    handledLocally = false,
                    paramsSchema = new
                    {
                        valueId = "必填，值 ID。",
                        categoryId = "可选，目标分类 ID。",
                        newValueName = "可选，新值名称。"
                    },
                    mcpTool = "ValueClone"
                };
            }

            if (string.Equals(method, ValueMethodNames.Resolve, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = ValueMethodNames.Resolve,
                    description = McpMethodDescriptions.ValueResolve,
                    handledLocally = false,
                    paramsSchema = new
                    {
                        valueId = "必填，值 ID。",
                        guid = "可选，封包 GUID；用于按指定封包即时解析。",
                        index = "可选，封包索引；用于按当前列表中的指定封包即时解析。"
                    },
                    mcpTool = "ValueResolve"
                };
            }

            if (string.Equals(method, ArchiveMethodNames.Open, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = ArchiveMethodNames.Open,
                    description = McpMethodDescriptions.ArchiveOpen,
                    handledLocally = false,
                    paramsSchema = new
                    {
                        filePath = "必填，归档文件路径。"
                    },
                    mcpTool = "ArchiveOpen"
                };
            }

            if (string.Equals(method, ArchiveMethodNames.SaveAll, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = ArchiveMethodNames.SaveAll,
                    description = McpMethodDescriptions.ArchiveSaveAll,
                    handledLocally = false,
                    paramsSchema = new
                    {
                        filePath = "必填，归档输出文件路径。"
                    },
                    mcpTool = "ArchiveSaveAll"
                };
            }

            if (string.Equals(method, ArchiveMethodNames.SaveVisible, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = ArchiveMethodNames.SaveVisible,
                    description = McpMethodDescriptions.ArchiveSaveVisible,
                    handledLocally = false,
                    paramsSchema = new
                    {
                        filePath = "必填，归档输出文件路径。"
                    },
                    mcpTool = "ArchiveSaveVisible"
                };
            }

            if (string.Equals(method, ArchiveMethodNames.HistoryList, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = ArchiveMethodNames.HistoryList,
                    description = McpMethodDescriptions.ArchiveHistoryList,
                    handledLocally = false,
                    paramsSchema = new { },
                    mcpTool = "ArchiveHistoryList"
                };
            }

            if (string.Equals(method, ArchiveMethodNames.HistoryClear, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = ArchiveMethodNames.HistoryClear,
                    description = McpMethodDescriptions.ArchiveHistoryClear,
                    handledLocally = false,
                    paramsSchema = new { },
                    mcpTool = "ArchiveHistoryClear"
                };
            }

            if (string.Equals(method, ArchiveMethodNames.ExportJson, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = ArchiveMethodNames.ExportJson,
                    description = McpMethodDescriptions.ArchiveExportJson,
                    handledLocally = false,
                    paramsSchema = new
                    {
                        filePath = "必填，导出文件路径。",
                        sourceType = "可选，packet 或 group。",
                        grouped = "可选，true 表示按 group 导出。"
                    },
                    mcpTool = "ArchiveExportJson"
                };
            }

            if (string.Equals(method, ArchiveMethodNames.ExportText, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = ArchiveMethodNames.ExportText,
                    description = McpMethodDescriptions.ArchiveExportText,
                    handledLocally = false,
                    paramsSchema = new
                    {
                        filePath = "必填，导出文件路径。",
                        sourceType = "可选，packet 或 group。",
                        grouped = "可选，true 表示按 group 导出。"
                    },
                    mcpTool = "ArchiveExportText"
                };
            }

            if (string.Equals(method, ArchiveMethodNames.ExportXml, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = ArchiveMethodNames.ExportXml,
                    description = McpMethodDescriptions.ArchiveExportXml,
                    handledLocally = false,
                    paramsSchema = new
                    {
                        filePath = "必填，导出文件路径。",
                        sourceType = "可选，packet 或 group。",
                        grouped = "可选，true 表示按 group 导出。"
                    },
                    mcpTool = "ArchiveExportXml"
                };
            }

            if (string.Equals(method, ArchiveMethodNames.ExportCsv, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = ArchiveMethodNames.ExportCsv,
                    description = McpMethodDescriptions.ArchiveExportCsv,
                    handledLocally = false,
                    paramsSchema = new
                    {
                        filePath = "必填，导出文件路径。",
                        sourceType = "可选，packet 或 group。",
                        grouped = "可选，true 表示按 group 导出。"
                    },
                    mcpTool = "ArchiveExportCsv"
                };
            }

            if (string.Equals(method, RedirectMethodNames.List, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = RedirectMethodNames.List,
                    description = McpMethodDescriptions.RedirectRuleList,
                    handledLocally = false,
                    paramsSchema = new { },
                    mcpTool = "RedirectList"
                };
            }

            if (string.Equals(method, RedirectMethodNames.AddTcp, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = RedirectMethodNames.AddTcp,
                    description = McpMethodDescriptions.RedirectRuleAddTcp,
                    handledLocally = false,
                    paramsSchema = new
                    {
                        ruleId = "可选，规则 ID。",
                        ruleName = "可选，规则名称。",
                        orgTarget = "必填，原目标，格式为 IP:端口，允许使用 * 通配数字。",
                        redirectTarget = "必填，重定向目标，格式为 IP:端口。",
                        isEnable = "可选，是否启用。"
                    },
                    mcpTool = "RedirectAddTcp"
                };
            }

            if (string.Equals(method, RedirectMethodNames.AddHttp, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = RedirectMethodNames.AddHttp,
                    description = McpMethodDescriptions.RedirectRuleAddHttp,
                    handledLocally = false,
                    paramsSchema = new
                    {
                        ruleId = "可选，规则 ID。",
                        ruleName = "可选，规则名称。",
                        orgTarget = "必填，原 URL 或域名前缀，允许使用 * 通配。",
                        redirectTarget = "必填，重定向 URL 前缀。",
                        excludes = "可选，排除 URL 数组。",
                        excludesText = "可选，多行文本形式的排除 URL。",
                        isEnable = "可选，是否启用。"
                    },
                    mcpTool = "RedirectAddHttp"
                };
            }

            if (string.Equals(method, RedirectMethodNames.Delete, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = RedirectMethodNames.Delete,
                    description = McpMethodDescriptions.RedirectRuleDelete,
                    handledLocally = false,
                    paramsSchema = new
                    {
                        ruleId = "可选，单个规则 ID。",
                        ruleIds = "可选，多个规则 ID。"
                    },
                    mcpTool = "RedirectDelete"
                };
            }

            if (string.Equals(method, RedirectMethodNames.RuleEnable, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = RedirectMethodNames.RuleEnable,
                    description = McpMethodDescriptions.RedirectRuleEnable,
                    handledLocally = false,
                    paramsSchema = new
                    {
                        ruleId = "可选，单个规则 ID。",
                        ruleIds = "可选，多个规则 ID。"
                    },
                    mcpTool = "RedirectRuleEnable"
                };
            }

            if (string.Equals(method, RedirectMethodNames.RuleDisable, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = RedirectMethodNames.RuleDisable,
                    description = McpMethodDescriptions.RedirectRuleDisable,
                    handledLocally = false,
                    paramsSchema = new
                    {
                        ruleId = "可选，单个规则 ID。",
                        ruleIds = "可选，多个规则 ID。"
                    },
                    mcpTool = "RedirectRuleDisable"
                };
            }

            if (string.Equals(method, RedirectMethodNames.RuleClone, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = RedirectMethodNames.RuleClone,
                    description = McpMethodDescriptions.RedirectRuleClone,
                    handledLocally = false,
                    paramsSchema = new
                    {
                        ruleId = "可选，单个规则 ID。",
                        ruleIds = "可选，多个规则 ID。",
                        newRuleName = "可选，复制单条规则时的新规则名称。"
                    },
                    mcpTool = "RedirectRuleClone"
                };
            }

            if (string.Equals(method, Fatbeans.MCP.System.SystemMethodNames.ListMethods, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = Fatbeans.MCP.System.SystemMethodNames.ListMethods,
                    description = McpMethodDescriptions.ListMethods,
                    handledLocally = true,
                    paramsSchema = new { },
                    mcpUsage = new
                    {
                        tool = "ListMethods",
                        arguments = new { }
                    }
                };
            }

            if (string.Equals(method, Fatbeans.MCP.System.SystemMethodNames.Help, StringComparison.OrdinalIgnoreCase))
            {
                return new
                {
                    method = Fatbeans.MCP.System.SystemMethodNames.Help,
                    description = McpMethodDescriptions.GetMethodHelp,
                    handledLocally = true,
                    paramsSchema = new
                    {
                        method = "可选，指定要查询帮助的方法名。"
                    },
                    mcpUsage = new
                    {
                        tool = "GetMethodHelp",
                        arguments = new
                        {
                            method = Fatbeans.MCP.System.SystemMethodNames.Ping
                        }
                    }
                };
            }

            return new
            {
                method = method,
                description = "当前没有内建的帮助说明可用于该方法。",
                handledLocally = false,
                note = "如果这是目标服务新增的远程 Pipe 方法，则需要由目标服务自身提供帮助说明。"
            };
        }

        private static object CreateMethodDescriptor(string name, string description, bool handledLocally, object paramsSchema)
        {
            return new
            {
                name = name,
                description = description,
                handledLocally = handledLocally,
                paramsSchema = paramsSchema ?? new { }
            };
        }

        private static string CreateLocalResponseId()
        {
            return "local-" + Guid.NewGuid().ToString("N");
        }

        private static string GetMethodCategory(string method)
        {
            if (string.IsNullOrWhiteSpace(method))
                return string.Empty;

            int separatorIndex = method.IndexOf('.');
            return separatorIndex > 0 ? method.Substring(0, separatorIndex) : method;
        }

        private static string ExtractSummary(string description)
        {
            if (string.IsNullOrWhiteSpace(description))
                return string.Empty;

            string firstBlock = description.Split(new[] { "\n\n" }, StringSplitOptions.None)[0].Trim();
            if (firstBlock.StartsWith("用途：", StringComparison.OrdinalIgnoreCase))
                return firstBlock.Substring(3).Trim();

            return firstBlock;
        }

        private static string GetRiskLevel(string method)
        {
            string methodLower = (method ?? string.Empty).ToLowerInvariant();
            if (methodLower == Fatbeans.MCP.System.SystemMethodNames.Help.ToLowerInvariant()
                || methodLower == Fatbeans.MCP.System.SystemMethodNames.ListMethods.ToLowerInvariant()
                || methodLower.EndsWith(".list")
                || methodLower.EndsWith(".get")
                || methodLower.EndsWith(".status")
                || methodLower.EndsWith(".count")
                || methodLower.EndsWith(".summary.get"))
            {
                return "low";
            }

            if (methodLower.Contains("delete")
                || methodLower.Contains("remove")
                || methodLower.Contains("clear")
                || methodLower.Contains("reset")
                || methodLower.Contains("resend")
                || methodLower.Contains("save")
                || methodLower.Contains("export")
                || methodLower.StartsWith("proxy.")
                || methodLower.StartsWith("redirect.")
                || methodLower.StartsWith("archive.")
                || methodLower == "pipe.invoke")
            {
                return "high";
            }

            return "medium";
        }

        private static bool IsRequiredParameter(string description)
        {
            if (string.IsNullOrWhiteSpace(description))
                return false;

            return description.IndexOf("必填", StringComparison.OrdinalIgnoreCase) >= 0
                || description.IndexOf("required", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static string[] ExtractExamples(string description)
        {
            string section = ExtractSection(description, "示例：", new[] { "验证方式：", "限制：" });
            if (string.IsNullOrWhiteSpace(section))
                return new string[0];

            return section.Split(new[] { '；' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(item => item.Trim())
                .Where(item => !string.IsNullOrWhiteSpace(item))
                .ToArray();
        }

        private static string[] ExtractLimitations(string description)
        {
            string section = ExtractSection(description, "限制：", new string[0]);
            if (string.IsNullOrWhiteSpace(section))
                return new string[0];

            return section.Split(new[] { '；' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(item => item.Trim())
                .Where(item => !string.IsNullOrWhiteSpace(item))
                .ToArray();
        }

        private static string ExtractSection(string description, string startMarker, string[] endMarkers)
        {
            if (string.IsNullOrWhiteSpace(description))
                return null;

            int startIndex = description.IndexOf(startMarker, StringComparison.OrdinalIgnoreCase);
            if (startIndex < 0)
                return null;

            startIndex += startMarker.Length;
            int endIndex = description.Length;
            foreach (string endMarker in endMarkers)
            {
                int markerIndex = description.IndexOf(endMarker, startIndex, StringComparison.OrdinalIgnoreCase);
                if (markerIndex >= 0 && markerIndex < endIndex)
                    endIndex = markerIndex;
            }

            return description.Substring(startIndex, endIndex - startIndex).Trim();
        }

        private static string[] GetRelatedMethods(string method)
        {
            string category = GetMethodCategory(method);
            if (string.IsNullOrWhiteSpace(category))
                return new string[0];

            JObject catalog = JObject.FromObject(CreateListMethodsResult());
            JArray methods = (JArray)catalog["methods"];
            List<string> relatedMethods = methods
                .Select(item => (string)item["name"])
                .Where(name => !string.Equals(name, method, StringComparison.OrdinalIgnoreCase))
                .Where(name => string.Equals(GetMethodCategory(name), category, StringComparison.OrdinalIgnoreCase))
                .Take(4)
                .ToList();

            return relatedMethods.ToArray();
        }

        private static object CreateToolboxHelpResult(string method)
        {
            if (string.IsNullOrWhiteSpace(method))
                return null;

            if (string.Equals(method, ToolboxMethodNames.TimestampFromUnix, StringComparison.OrdinalIgnoreCase))
                return CreateHelpResultObject(method, McpMethodDescriptions.ToolboxTimestampFromUnix, "ToolboxTimestampFromUnix", new { timestamp = "????10 λ??? 13 λ Unix ????" });
            if (string.Equals(method, ToolboxMethodNames.TimestampToUnix, StringComparison.OrdinalIgnoreCase))
                return CreateHelpResultObject(method, McpMethodDescriptions.ToolboxTimestampToUnix, "ToolboxTimestampToUnix", new { dateTimeText = "??????????????", timeZone = "????????????? UTC??Beijing??Tokyo??NewYork??London??Sydney??" });
            if (string.Equals(method, ToolboxMethodNames.TimestampNow, StringComparison.OrdinalIgnoreCase))
                return CreateHelpResultObject(method, McpMethodDescriptions.ToolboxTimestampNow, "ToolboxTimestampNow", new { });
            if (string.Equals(method, ToolboxMethodNames.PasswordGenerate, StringComparison.OrdinalIgnoreCase))
                return CreateHelpResultObject(method, McpMethodDescriptions.ToolboxPasswordGenerate, "ToolboxPasswordGenerate", new { length = "?????????", count = "??????????", includeLetters = "?????", includeNumbers = "?????", includeSpecialCharacters = "?????" });
            if (string.Equals(method, ToolboxMethodNames.CompressData, StringComparison.OrdinalIgnoreCase))
                return CreateHelpResultObject(method, McpMethodDescriptions.ToolboxCompressData, "ToolboxCompressData", new { algorithm = "???????????", inputType = "????Hex/Base64??", content = "????????????" });
            if (string.Equals(method, ToolboxMethodNames.DecompressData, StringComparison.OrdinalIgnoreCase))
                return CreateHelpResultObject(method, McpMethodDescriptions.ToolboxDecompressData, "ToolboxDecompressData", new { algorithm = "???????????", inputType = "????Hex/Base64??", content = "??????????????" });
            if (string.Equals(method, ToolboxMethodNames.CompressFile, StringComparison.OrdinalIgnoreCase))
                return CreateHelpResultObject(method, McpMethodDescriptions.ToolboxCompressFile, "ToolboxCompressFile", new { algorithm = "???????????", filePath = "??????????", outputFilePath = "????????????" });
            if (string.Equals(method, ToolboxMethodNames.DecompressFile, StringComparison.OrdinalIgnoreCase))
                return CreateHelpResultObject(method, McpMethodDescriptions.ToolboxDecompressFile, "ToolboxDecompressFile", new { algorithm = "???????????", filePath = "??????????", outputFilePath = "????????????" });
            if (string.Equals(method, ToolboxMethodNames.XorData, StringComparison.OrdinalIgnoreCase))
                return CreateHelpResultObject(method, McpMethodDescriptions.ToolboxXorData, "ToolboxXorData", new { inputType = "????Hex/Base64??", content = "????????????", xorKey = "????HEX ?????", startOffset = "????????????" });
            if (string.Equals(method, ToolboxMethodNames.XorFile, StringComparison.OrdinalIgnoreCase))
                return CreateHelpResultObject(method, McpMethodDescriptions.ToolboxXorFile, "ToolboxXorFile", new { filePath = "??????????", outputFilePath = "????????????", xorKey = "????HEX ?????", startOffset = "????????????" });
            if (string.Equals(method, ToolboxMethodNames.SymmetricEncrypt, StringComparison.OrdinalIgnoreCase))
                return CreateHelpResultObject(method, McpMethodDescriptions.ToolboxSymmetricEncrypt, "ToolboxSymmetricEncrypt", CreateToolboxSymmetricParamsSchema(true));
            if (string.Equals(method, ToolboxMethodNames.SymmetricDecrypt, StringComparison.OrdinalIgnoreCase))
                return CreateHelpResultObject(method, McpMethodDescriptions.ToolboxSymmetricDecrypt, "ToolboxSymmetricDecrypt", CreateToolboxSymmetricParamsSchema(false));
            if (string.Equals(method, ToolboxMethodNames.SymmetricEncryptFile, StringComparison.OrdinalIgnoreCase))
                return CreateHelpResultObject(method, McpMethodDescriptions.ToolboxSymmetricEncryptFile, "ToolboxSymmetricEncryptFile", CreateToolboxSymmetricFileParamsSchema());
            if (string.Equals(method, ToolboxMethodNames.SymmetricDecryptFile, StringComparison.OrdinalIgnoreCase))
                return CreateHelpResultObject(method, McpMethodDescriptions.ToolboxSymmetricDecryptFile, "ToolboxSymmetricDecryptFile", CreateToolboxSymmetricFileParamsSchema());
            if (string.Equals(method, ToolboxMethodNames.RsaGenerateKeyPair, StringComparison.OrdinalIgnoreCase))
                return CreateHelpResultObject(method, McpMethodDescriptions.ToolboxRsaGenerateKeyPair, "ToolboxRsaGenerateKeyPair", new { keySize = "?????1024 ?? 2048??" });
            if (string.Equals(method, ToolboxMethodNames.RsaEncrypt, StringComparison.OrdinalIgnoreCase))
                return CreateHelpResultObject(method, McpMethodDescriptions.ToolboxRsaEncrypt, "ToolboxRsaEncrypt", new { inputType = "????Hex??Base64??GB18030??UTF8??", content = "????????????", publicKey = "?????????", keyFormat = "?????XML??PEM??Base64??" });
            if (string.Equals(method, ToolboxMethodNames.RsaDecrypt, StringComparison.OrdinalIgnoreCase))
                return CreateHelpResultObject(method, McpMethodDescriptions.ToolboxRsaDecrypt, "ToolboxRsaDecrypt", new { inputType = "????Hex/Base64??", content = "?????????????", privateKey = "????????", keyFormat = "?????XML??PEM??Base64??" });
            if (string.Equals(method, ToolboxMethodNames.RsaEncryptFile, StringComparison.OrdinalIgnoreCase))
                return CreateHelpResultObject(method, McpMethodDescriptions.ToolboxRsaEncryptFile, "ToolboxRsaEncryptFile", new { filePath = "??????????", outputFilePath = "????????????", publicKey = "?????????", keyFormat = "?????XML??PEM??Base64??" });
            if (string.Equals(method, ToolboxMethodNames.RsaDecryptFile, StringComparison.OrdinalIgnoreCase))
                return CreateHelpResultObject(method, McpMethodDescriptions.ToolboxRsaDecryptFile, "ToolboxRsaDecryptFile", new { filePath = "??????????", outputFilePath = "????????????", privateKey = "????????", keyFormat = "?????XML??PEM??Base64??" });
            if (string.Equals(method, ToolboxMethodNames.RsaKeyFormatConvert, StringComparison.OrdinalIgnoreCase))
                return CreateHelpResultObject(method, McpMethodDescriptions.ToolboxRsaKeyFormatConvert, "ToolboxRsaKeyFormatConvert", new { keyContent = "????????????", keyKind = "????Public/Private??", sourceFormat = "????XML/PEM/Base64??", targetFormat = "????XML/PEM/Base64??" });

            return null;
        }

        private static object CreateHelpResultObject(string method, string description, string mcpTool, object paramsSchema)
        {
            return new
            {
                method = method,
                description = description,
                handledLocally = false,
                paramsSchema = paramsSchema ?? new { },
                mcpTool = mcpTool
            };
        }

        private static object CreateToolboxSymmetricParamsSchema(bool encrypt)
        {
            return new
            {
                algorithm = "????AES??DES??3DES??RC4??Blowfish??ChaCha20??",
                inputType = encrypt ? "????Hex??Base64??UTF8??GB18030??" : "????Hex ?? Base64??",
                content = "?????????????",
                key = "????????????",
                keyType = "?????Hex ?? UTF8??",
                iv = "?????IV ?????",
                ivType = "?????Hex ?? UTF8??",
                sameKeyAsIv = "???????????????? IV??",
                cipherMode = "????????? CBC??ECB??CFB??OFB??CTS??",
                paddingMode = "????????? PKCS7??None??Zeros??ANSIX923??ISO10126??",
                blockSize = "???????С????С??"
            };
        }

        private static object CreateToolboxSymmetricFileParamsSchema()
        {
            return new
            {
                algorithm = "????AES??DES??3DES??RC4??Blowfish??ChaCha20??",
                filePath = "????????·????",
                outputFilePath = "??????????·????",
                key = "????????????",
                keyType = "?????Hex ?? UTF8??",
                iv = "?????IV ?????",
                ivType = "?????Hex ?? UTF8??",
                sameKeyAsIv = "???????????????? IV??",
                cipherMode = "????????? CBC??ECB??CFB??OFB??CTS??",
                paddingMode = "????????? PKCS7??None??Zeros??ANSIX923??ISO10126??",
                blockSize = "???????С????С??"
            };
        }
    }
}
