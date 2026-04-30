using Fatbeans.MCP.Client.Infrastructure.Pipe;
using Newtonsoft.Json.Linq;

namespace Fatbeans.MCP.Client.Features.CaptureFeature
{
    public sealed class CaptureServiceClient
    {
        private readonly PipeInvoker _pipeInvoker;

        internal CaptureServiceClient(PipeInvoker pipeInvoker)
        {
            _pipeInvoker = pipeInvoker;
        }

        internal TypedPipeResponse<CaptureStatusResult> Start()
        {
            return _pipeInvoker.InvokeTyped<CaptureStatusResult>(Fatbeans.MCP.Capture.CaptureMethodNames.Start, null);
        }

        internal TypedPipeResponse<CaptureStatusResult> Stop()
        {
            return _pipeInvoker.InvokeTyped<CaptureStatusResult>(Fatbeans.MCP.Capture.CaptureMethodNames.Stop, null);
        }

        internal TypedPipeResponse<CaptureStatusResult> Pause()
        {
            return _pipeInvoker.InvokeTyped<CaptureStatusResult>(Fatbeans.MCP.Capture.CaptureMethodNames.Pause, null);
        }

        internal TypedPipeResponse<CaptureStatusResult> Resume()
        {
            return _pipeInvoker.InvokeTyped<CaptureStatusResult>(Fatbeans.MCP.Capture.CaptureMethodNames.Resume, null);
        }

        internal TypedPipeResponse<CaptureStatusResult> Reset()
        {
            return _pipeInvoker.InvokeTyped<CaptureStatusResult>(Fatbeans.MCP.Capture.CaptureMethodNames.Reset, null);
        }

        internal TypedPipeResponse<CaptureStatusResult> Clear()
        {
            return _pipeInvoker.InvokeTyped<CaptureStatusResult>(Fatbeans.MCP.Capture.CaptureMethodNames.Clear, null);
        }

        internal TypedPipeResponse<CaptureStatusResult> Status()
        {
            return _pipeInvoker.InvokeTyped<CaptureStatusResult>(Fatbeans.MCP.Capture.CaptureMethodNames.Status, null);
        }

        internal TypedPipeResponse<CaptureConfigListResult> ConfigList()
        {
            return _pipeInvoker.InvokeTyped<CaptureConfigListResult>(Fatbeans.MCP.Capture.CaptureMethodNames.ConfigList, null);
        }

        internal TypedPipeResponse<CaptureConfigDetailResult> ConfigSelect(string configId = null, string configName = null)
        {
            JObject parameters = new JObject();
            if (!string.IsNullOrWhiteSpace(configId))
                parameters["configId"] = configId;
            if (!string.IsNullOrWhiteSpace(configName))
                parameters["configName"] = configName;

            return _pipeInvoker.InvokeTyped<CaptureConfigDetailResult>(Fatbeans.MCP.Capture.CaptureMethodNames.ConfigSelect, parameters);
        }

        internal TypedPipeResponse<CaptureConfigDetailResult> ConfigCreate(
            string configName = null,
            string expression = null,
            string rangeType = null,
            bool? tcp = null,
            bool? udp = null,
            bool? ipv6 = null,
            bool? icmp = null,
            bool? webSocket = null,
            bool? http = null,
            bool? selectAfterCreate = null)
        {
            JObject parameters = new JObject();
            if (!string.IsNullOrWhiteSpace(configName))
                parameters["configName"] = configName;
            if (!string.IsNullOrWhiteSpace(expression))
                parameters["expression"] = expression;
            if (!string.IsNullOrWhiteSpace(rangeType))
                parameters["rangeType"] = rangeType;
            if (tcp.HasValue)
                parameters["tcp"] = tcp.Value;
            if (udp.HasValue)
                parameters["udp"] = udp.Value;
            if (ipv6.HasValue)
                parameters["ipv6"] = ipv6.Value;
            if (icmp.HasValue)
                parameters["icmp"] = icmp.Value;
            if (webSocket.HasValue)
                parameters["webSocket"] = webSocket.Value;
            if (http.HasValue)
                parameters["http"] = http.Value;
            if (selectAfterCreate.HasValue)
                parameters["selectAfterCreate"] = selectAfterCreate.Value;

            return _pipeInvoker.InvokeTyped<CaptureConfigDetailResult>(Fatbeans.MCP.Capture.CaptureMethodNames.ConfigCreate, parameters);
        }

        internal TypedPipeResponse<CaptureConfigDetailResult> ConfigGet()
        {
            return _pipeInvoker.InvokeTyped<CaptureConfigDetailResult>(Fatbeans.MCP.Capture.CaptureMethodNames.ConfigGet, null);
        }

        internal TypedPipeResponse<CaptureStatusResult> TargetAll()
        {
            return _pipeInvoker.InvokeTyped<CaptureStatusResult>(Fatbeans.MCP.Capture.CaptureMethodNames.TargetAll, null);
        }

        internal TypedPipeResponse<CaptureStatusResult> TargetProcessIds(int[] processIds = null, int? processId = null)
        {
            JObject parameters = new JObject();
            if (processIds != null && processIds.Length > 0)
                parameters["processIds"] = JArray.FromObject(processIds);
            if (processId.HasValue)
                parameters["processId"] = processId.Value;

            return _pipeInvoker.InvokeTyped<CaptureStatusResult>(Fatbeans.MCP.Capture.CaptureMethodNames.TargetProcessIds, parameters);
        }

        internal TypedPipeResponse<CaptureStatusResult> TargetProcessNames(string[] processNames = null, string processName = null)
        {
            JObject parameters = new JObject();
            if (processNames != null && processNames.Length > 0)
                parameters["processNames"] = JArray.FromObject(processNames);
            if (!string.IsNullOrWhiteSpace(processName))
                parameters["processName"] = processName;

            return _pipeInvoker.InvokeTyped<CaptureStatusResult>(Fatbeans.MCP.Capture.CaptureMethodNames.TargetProcessNames, parameters);
        }

        internal TypedPipeResponse<CaptureStatusResult> TargetSelf()
        {
            return _pipeInvoker.InvokeTyped<CaptureStatusResult>(Fatbeans.MCP.Capture.CaptureMethodNames.TargetSelf, null);
        }

        internal TypedPipeResponse<CaptureStatusResult> TargetLaunchAndStart(string filePath, string arguments = null)
        {
            JObject parameters = new JObject();
            if (!string.IsNullOrWhiteSpace(filePath))
                parameters["filePath"] = filePath;
            if (!string.IsNullOrWhiteSpace(arguments))
                parameters["arguments"] = arguments;

            return _pipeInvoker.InvokeTyped<CaptureStatusResult>(Fatbeans.MCP.Capture.CaptureMethodNames.TargetLaunchAndStart, parameters);
        }
    }
}
