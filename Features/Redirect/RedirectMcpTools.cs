using Fatbeans.MCP.Client.Configuration;
using Fatbeans.MCP.Client.Features.Mcp;
using Fatbeans.MCP.Client.Infrastructure.Pipe;
using ModelContextProtocol.Server;
using System.ComponentModel;

namespace Fatbeans.MCP.Client.Features.RedirectFeature
{
    [McpServerToolType]
    public sealed class RedirectMcpTools
    {
        private readonly McpOptions _options;

        public RedirectMcpTools(McpOptions options)
        {
            _options = options;
        }

        [McpServerTool, Description(McpMethodDescriptions.RedirectRuleList)]
        public object RedirectList()
        {
            using (PipeInvoker invoker = CreateInvoker())
            {
                return new RedirectServiceClient(invoker).List();
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.RedirectRuleAddTcp)]
        public object RedirectAddTcp(
            [Description("可选，规则 ID。若不传，服务端通常会自动生成新的唯一 ruleId。")]
            string ruleId = null,
            [Description("可选，规则名称。建议使用能直接反映用途的名称，例如“8080 转本地调试端口”。")]
            string ruleName = null,
            [Description("必填，原目标，格式为 IP:端口，允许使用 * 通配数字，例如 192.168.1.*:8080。")]
            string orgTarget = null,
            [Description("必填，重定向目标，格式为 IP:端口。命中 orgTarget 后通常会改连到这个目标。")]
            string redirectTarget = null,
            [Description("可选，是否启用。true 表示创建后立即生效，false 表示先保存规则但不启用。")]
            bool? isEnable = null)
        {
            using (PipeInvoker invoker = CreateInvoker())
            {
                return new RedirectServiceClient(invoker).AddTcp(ruleId, ruleName, orgTarget, redirectTarget, isEnable);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.RedirectRuleAddHttp)]
        public object RedirectAddHttp(
            [Description("可选，规则 ID。若不传，服务端通常会自动生成新的唯一 ruleId。")]
            string ruleId = null,
            [Description("可选，规则名称。建议直接体现目标域名或重定向用途。")]
            string ruleName = null,
            [Description("必填，原 URL 或域名前缀，允许使用 * 通配。用于匹配哪些 HTTP 请求要被重定向。")]
            string orgTarget = null,
            [Description("必填，重定向 URL 前缀。匹配成功后通常会把请求目标改写到该前缀。")]
            string redirectTarget = null,
            [Description("可选，排除 URL 列表。命中这些项的请求通常不会应用当前重定向规则。")]
            string[] excludes = null,
            [Description("可选，多行文本形式的排除 URL。适合一次粘贴多条排除项；与 excludes 作用相近。")]
            string excludesText = null,
            [Description("可选，是否启用。true 表示创建后立即生效，false 表示先保存规则但不启用。")]
            bool? isEnable = null)
        {
            using (PipeInvoker invoker = CreateInvoker())
            {
                return new RedirectServiceClient(invoker).AddHttp(ruleId, ruleName, orgTarget, redirectTarget, excludes, excludesText, isEnable);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.RedirectRuleDelete)]
        public object RedirectDelete(
            [Description("可选，单个规则 ID。适合单条删除。若与 ruleIds 同时传入，应避免重复。")]
            string ruleId = null,
            [Description("可选，多个规则 ID。用于批量删除多个重定向规则。")]
            string[] ruleIds = null)
        {
            using (PipeInvoker invoker = CreateInvoker())
            {
                return new RedirectServiceClient(invoker).Delete(ruleId, ruleIds);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.RedirectRuleEnable)]
        public object RedirectRuleEnable(
            [Description("可选，单个规则 ID。适合启用单条规则。")]
            string ruleId = null,
            [Description("可选，多个规则 ID。用于批量启用多条规则。")]
            string[] ruleIds = null)
        {
            using (PipeInvoker invoker = CreateInvoker())
            {
                return new RedirectServiceClient(invoker).RuleEnable(ruleId, ruleIds);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.RedirectRuleDisable)]
        public object RedirectRuleDisable(
            [Description("可选，单个规则 ID。适合禁用单条规则。")]
            string ruleId = null,
            [Description("可选，多个规则 ID。用于批量禁用多条规则。")]
            string[] ruleIds = null)
        {
            using (PipeInvoker invoker = CreateInvoker())
            {
                return new RedirectServiceClient(invoker).RuleDisable(ruleId, ruleIds);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.RedirectRuleClone)]
        public object RedirectRuleClone(
            [Description("可选，单个规则 ID。适合复制单条规则；此时 newRuleName 通常才最有意义。")]
            string ruleId = null,
            [Description("可选，多个规则 ID。用于批量复制多条规则。")]
            string[] ruleIds = null,
            [Description("可选，单条复制时的新规则名称。批量复制时通常不建议依赖该参数统一命名。")]
            string newRuleName = null)
        {
            using (PipeInvoker invoker = CreateInvoker())
            {
                return new RedirectServiceClient(invoker).RuleClone(ruleId, ruleIds, newRuleName);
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
