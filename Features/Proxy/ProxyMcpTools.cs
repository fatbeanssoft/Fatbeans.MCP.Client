using Fatbeans.MCP.Client.Configuration;
using Fatbeans.MCP.Client.Features.Mcp;
using Fatbeans.MCP.Client.Infrastructure.Pipe;
using ModelContextProtocol.Server;
using System.ComponentModel;

namespace Fatbeans.MCP.Client.Features.ProxyFeature
{
    [McpServerToolType]
    public sealed class ProxyMcpTools
    {
        private readonly McpOptions _options;

        public ProxyMcpTools(McpOptions options)
        {
            _options = options;
        }

        [McpServerTool, Description(McpMethodDescriptions.ProxySocks5Status)]
        public object ProxySocks5Status()
        {
            using (PipeInvoker invoker = CreateInvoker())
            {
                return new ProxyServiceClient(invoker).Socks5Status();
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.ProxySocks5Toggle)]
        public object ProxySocks5Toggle(
            [Description("必填，true 表示开启，false 表示关闭。用于直接切换本地 Socks5 代理服务开关。")]
            bool isOpen)
        {
            using (PipeInvoker invoker = CreateInvoker())
            {
                return new ProxyServiceClient(invoker).Socks5Toggle(isOpen);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.ProxySocks5ConfigGet)]
        public object ProxySocks5ConfigGet()
        {
            using (PipeInvoker invoker = CreateInvoker())
            {
                return new ProxyServiceClient(invoker).Socks5ConfigGet();
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.ProxySocks5ConfigSet)]
        public object ProxySocks5ConfigSet(
            [Description("可选，监听 IP。常见如 127.0.0.1、0.0.0.0；不传时通常保留原配置。")]
            string serverIP = null,
            [Description("可选，监听端口。应为有效端口号；不传时通常保留原配置。")]
            int? serverPort = null,
            [Description("可选，密码字段。当前 Socks5 若处于无认证模式，通常仅做配置保留，不一定实际启用认证。")]
            string password = null,
            [Description("可选，是否在修改配置后立即启用。true 表示保存后尝试开启，false 表示保存后关闭。")]
            bool? isOpen = null)
        {
            using (PipeInvoker invoker = CreateInvoker())
            {
                return new ProxyServiceClient(invoker).Socks5ConfigSet(serverIP, serverPort, password, isOpen);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.ProxyLevel2Set)]
        public object ProxyLevel2Set(
            [Description("可选，配置 ID。传入时通常表示更新现有二级代理配置；不传时服务端可能新建配置。")]
            string configId = null,
            [Description("可选，名称。用于在界面或配置列表中识别该二级代理。")]
            string name = null,
            [Description("可选，代理类型：Http、Socks5。决定上游代理的协议类型。")]
            string type = null,
            [Description("可选，服务器 IP 或域名。用于连接上游代理服务器。")]
            string serverIP = null,
            [Description("可选，服务器端口。应与上游代理服务实际监听端口一致。")]
            int? serverPort = null,
            [Description("可选，用户名。若上游代理需要身份验证，可与 password 一起提供。")]
            string userName = null,
            [Description("可选，密码。若上游代理需要身份验证，可与 userName 一起提供。")]
            string password = null,
            [Description("可选，限制类型：All、WhiteList、BlackList。用于控制哪些目标主机允许或禁止走该二级代理。")]
            string limitType = null,
            [Description("可选，限制列表。通常按主机匹配规则或正则表达式解释；与 limitType 配合使用。")]
            string[] limitList = null,
            [Description("可选，是否启用。true 表示将该配置设为当前启用的二级代理，false 表示仅保存但不启用。")]
            bool? isEnable = null,
            [Description("可选，是否禁用当前二级代理。true 时通常表示停用当前二级代理，而不是更新配置字段。")]
            bool? disable = null)
        {
            using (PipeInvoker invoker = CreateInvoker())
            {
                return new ProxyServiceClient(invoker).Level2Set(configId, name, type, serverIP, serverPort, userName, password, limitType, limitList, isEnable, disable);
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
