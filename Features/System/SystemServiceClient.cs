using Fatbeans.MCP.Client.Infrastructure.Pipe;
using Newtonsoft.Json.Linq;

namespace Fatbeans.MCP.Client.Features.SystemFeature
{
    public sealed class SystemServiceClient
    {
        private readonly PipeInvoker _pipeInvoker;

        internal SystemServiceClient(PipeInvoker pipeInvoker)
        {
            _pipeInvoker = pipeInvoker;
        }

        internal TypedPipeResponse<Fatbeans.MCP.System.SystemPingResult> Ping()
        {
            return _pipeInvoker.InvokeTyped<Fatbeans.MCP.System.SystemPingResult>(Fatbeans.MCP.System.SystemMethodNames.Ping, null);
        }

        internal TypedPipeResponse<Fatbeans.MCP.System.SystemVersionResult> Version()
        {
            return _pipeInvoker.InvokeTyped<Fatbeans.MCP.System.SystemVersionResult>(Fatbeans.MCP.System.SystemMethodNames.Version, null);
        }

        internal TypedPipeResponse<SystemStatusResult> Status()
        {
            return _pipeInvoker.InvokeTyped<SystemStatusResult>(Fatbeans.MCP.System.SystemMethodNames.Status, null);
        }

        internal TypedPipeResponse<SystemModeResult> ModeGet()
        {
            return _pipeInvoker.InvokeTyped<SystemModeResult>(Fatbeans.MCP.System.SystemMethodNames.ModeGet, null);
        }

        internal TypedPipeResponse<SystemLogsResult> LogsGet(int? lines = null)
        {
            JObject parameters = null;
            if (lines.HasValue && lines.Value > 0)
                parameters = new JObject(new JProperty("lines", lines.Value));

            return _pipeInvoker.InvokeTyped<SystemLogsResult>(Fatbeans.MCP.System.SystemMethodNames.LogsGet, parameters);
        }
    }
}
