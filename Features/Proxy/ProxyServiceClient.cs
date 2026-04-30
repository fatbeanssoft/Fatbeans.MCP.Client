using Fatbeans.MCP.Client.Infrastructure.Pipe;
using Newtonsoft.Json.Linq;

namespace Fatbeans.MCP.Client.Features.ProxyFeature
{
    public sealed class ProxyServiceClient
    {
        private readonly PipeInvoker _pipeInvoker;

        internal ProxyServiceClient(PipeInvoker pipeInvoker)
        {
            _pipeInvoker = pipeInvoker;
        }

        internal TypedPipeResponse<ProxySocks5StatusResult> Socks5Status()
        {
            return _pipeInvoker.InvokeTyped<ProxySocks5StatusResult>(ProxyMethodNames.Socks5Status, null);
        }

        internal TypedPipeResponse<ProxySocks5StatusResult> Socks5Toggle(bool isOpen)
        {
            JObject parameters = new JObject();
            parameters["isOpen"] = isOpen;
            return _pipeInvoker.InvokeTyped<ProxySocks5StatusResult>(ProxyMethodNames.Socks5Toggle, parameters);
        }

        internal TypedPipeResponse<ProxySocks5ConfigResult> Socks5ConfigGet()
        {
            return _pipeInvoker.InvokeTyped<ProxySocks5ConfigResult>(ProxyMethodNames.Socks5ConfigGet, null);
        }

        internal TypedPipeResponse<ProxySocks5ConfigResult> Socks5ConfigSet(string serverIP = null, int? serverPort = null, string password = null, bool? isOpen = null)
        {
            JObject parameters = new JObject();
            if (serverIP != null)
                parameters["serverIP"] = serverIP;
            if (serverPort.HasValue)
                parameters["serverPort"] = serverPort.Value;
            if (password != null)
                parameters["password"] = password;
            if (isOpen.HasValue)
                parameters["isOpen"] = isOpen.Value;
            return _pipeInvoker.InvokeTyped<ProxySocks5ConfigResult>(ProxyMethodNames.Socks5ConfigSet, parameters);
        }

        internal TypedPipeResponse<ProxyLevel2Result> Level2Set(
            string configId = null,
            string name = null,
            string type = null,
            string serverIP = null,
            int? serverPort = null,
            string userName = null,
            string password = null,
            string limitType = null,
            string[] limitList = null,
            bool? isEnable = null,
            bool? disable = null)
        {
            JObject parameters = new JObject();
            if (configId != null)
                parameters["configId"] = configId;
            if (name != null)
                parameters["name"] = name;
            if (type != null)
                parameters["type"] = type;
            if (serverIP != null)
                parameters["serverIP"] = serverIP;
            if (serverPort.HasValue)
                parameters["serverPort"] = serverPort.Value;
            if (userName != null)
                parameters["userName"] = userName;
            if (password != null)
                parameters["password"] = password;
            if (limitType != null)
                parameters["limitType"] = limitType;
            if (limitList != null)
                parameters["limitList"] = JArray.FromObject(limitList);
            if (isEnable.HasValue)
                parameters["isEnable"] = isEnable.Value;
            if (disable.HasValue)
                parameters["disable"] = disable.Value;
            return _pipeInvoker.InvokeTyped<ProxyLevel2Result>(ProxyMethodNames.Level2Set, parameters);
        }
    }
}
