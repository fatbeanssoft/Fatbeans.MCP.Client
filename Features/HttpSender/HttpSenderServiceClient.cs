using Fatbeans.MCP.Client.Infrastructure.Pipe;
using Newtonsoft.Json.Linq;

namespace Fatbeans.MCP.Client.Features.HttpSenderFeature
{
    public sealed class HttpSenderServiceClient
    {
        private readonly PipeInvoker _pipeInvoker;

        internal HttpSenderServiceClient(PipeInvoker pipeInvoker)
        {
            _pipeInvoker = pipeInvoker;
        }

        internal TypedPipeResponse<HttpSenderSchemeListResult> SchemeList()
        {
            return _pipeInvoker.InvokeTyped<HttpSenderSchemeListResult>(HttpSenderMethodNames.SchemeList, null);
        }

        internal TypedPipeResponse<HttpSenderSchemeResult> SchemeCreate(string schemeName = null, string loopMode = null, int? sendNumber = null, int? sendIntervalMin = null, int? sendIntervalMax = null)
        {
            JObject parameters = new JObject();
            if (schemeName != null) parameters["schemeName"] = schemeName;
            if (loopMode != null) parameters["loopMode"] = loopMode;
            if (sendNumber.HasValue) parameters["sendNumber"] = sendNumber.Value;
            if (sendIntervalMin.HasValue) parameters["sendIntervalMin"] = sendIntervalMin.Value;
            if (sendIntervalMax.HasValue) parameters["sendIntervalMax"] = sendIntervalMax.Value;
            return _pipeInvoker.InvokeTyped<HttpSenderSchemeResult>(HttpSenderMethodNames.SchemeCreate, parameters);
        }

        internal TypedPipeResponse<HttpSenderActionResult> SchemeDelete(string schemeId)
        {
            JObject parameters = new JObject();
            if (schemeId != null) parameters["schemeId"] = schemeId;
            return _pipeInvoker.InvokeTyped<HttpSenderActionResult>(HttpSenderMethodNames.SchemeDelete, parameters);
        }

        internal TypedPipeResponse<HttpSenderSchemeResult> SchemeRename(string schemeId, string newSchemeName)
        {
            JObject parameters = new JObject();
            if (schemeId != null) parameters["schemeId"] = schemeId;
            if (newSchemeName != null) parameters["newSchemeName"] = newSchemeName;
            return _pipeInvoker.InvokeTyped<HttpSenderSchemeResult>(HttpSenderMethodNames.SchemeRename, parameters);
        }

        internal TypedPipeResponse<HttpSenderSchemeResult> SchemeClone(string schemeId, string newSchemeName = null)
        {
            JObject parameters = new JObject();
            if (schemeId != null) parameters["schemeId"] = schemeId;
            if (newSchemeName != null) parameters["newSchemeName"] = newSchemeName;
            return _pipeInvoker.InvokeTyped<HttpSenderSchemeResult>(HttpSenderMethodNames.SchemeClone, parameters);
        }

        internal TypedPipeResponse<HttpSenderPacketListResult> PacketList(string schemeId)
        {
            JObject parameters = new JObject();
            if (schemeId != null) parameters["schemeId"] = schemeId;
            return _pipeInvoker.InvokeTyped<HttpSenderPacketListResult>(HttpSenderMethodNames.PacketList, parameters);
        }

        internal TypedPipeResponse<HttpSenderPacketResult> PacketAdd(string schemeId, string memo = null, string rawRequest = null, string requestMethod = null, string url = null, string proto = null, string headers = null, string bodyText = null, int? sortId = null, bool? isSelect = null, int? loops = null, string guid = null, int? index = null)
        {
            JObject parameters = CreatePacketParameters(schemeId, null, memo, rawRequest, requestMethod, url, proto, headers, bodyText, sortId, isSelect, loops, guid, index);
            return _pipeInvoker.InvokeTyped<HttpSenderPacketResult>(HttpSenderMethodNames.PacketAdd, parameters);
        }

        internal TypedPipeResponse<HttpSenderPacketResult> PacketUpdate(string schemeId, string packetId, string memo = null, string rawRequest = null, string requestMethod = null, string url = null, string proto = null, string headers = null, string bodyText = null, int? sortId = null, bool? isSelect = null, int? loops = null, string guid = null, int? index = null)
        {
            JObject parameters = CreatePacketParameters(schemeId, packetId, memo, rawRequest, requestMethod, url, proto, headers, bodyText, sortId, isSelect, loops, guid, index);
            return _pipeInvoker.InvokeTyped<HttpSenderPacketResult>(HttpSenderMethodNames.PacketUpdate, parameters);
        }

        internal TypedPipeResponse<HttpSenderActionResult> PacketDelete(string schemeId, string packetId)
        {
            JObject parameters = new JObject();
            if (schemeId != null) parameters["schemeId"] = schemeId;
            if (packetId != null) parameters["packetId"] = packetId;
            return _pipeInvoker.InvokeTyped<HttpSenderActionResult>(HttpSenderMethodNames.PacketDelete, parameters);
        }

        internal TypedPipeResponse<HttpSenderPacketResult> PacketClone(string schemeId, string packetId)
        {
            JObject parameters = new JObject();
            if (schemeId != null) parameters["schemeId"] = schemeId;
            if (packetId != null) parameters["packetId"] = packetId;
            return _pipeInvoker.InvokeTyped<HttpSenderPacketResult>(HttpSenderMethodNames.PacketClone, parameters);
        }

        internal TypedPipeResponse<HttpSenderStatusResult> Start(string schemeId)
        {
            JObject parameters = new JObject();
            if (schemeId != null) parameters["schemeId"] = schemeId;
            return _pipeInvoker.InvokeTyped<HttpSenderStatusResult>(HttpSenderMethodNames.Start, parameters);
        }

        internal TypedPipeResponse<HttpSenderStatusResult> Stop()
        {
            return _pipeInvoker.InvokeTyped<HttpSenderStatusResult>(HttpSenderMethodNames.Stop, null);
        }

        internal TypedPipeResponse<HttpSenderStatusResult> Status()
        {
            return _pipeInvoker.InvokeTyped<HttpSenderStatusResult>(HttpSenderMethodNames.Status, null);
        }

        private static JObject CreatePacketParameters(string schemeId, string packetId, string memo, string rawRequest, string requestMethod, string url, string proto, string headers, string bodyText, int? sortId, bool? isSelect, int? loops, string guid, int? index)
        {
            JObject parameters = new JObject();
            if (schemeId != null) parameters["schemeId"] = schemeId;
            if (packetId != null) parameters["packetId"] = packetId;
            if (memo != null) parameters["memo"] = memo;
            if (rawRequest != null) parameters["rawRequest"] = rawRequest;
            if (requestMethod != null) parameters["requestMethod"] = requestMethod;
            if (url != null) parameters["url"] = url;
            if (proto != null) parameters["proto"] = proto;
            if (headers != null) parameters["headers"] = headers;
            if (bodyText != null) parameters["bodyText"] = bodyText;
            if (sortId.HasValue) parameters["sortId"] = sortId.Value;
            if (isSelect.HasValue) parameters["isSelect"] = isSelect.Value;
            if (loops.HasValue) parameters["loops"] = loops.Value;
            if (guid != null) parameters["guid"] = guid;
            if (index.HasValue) parameters["index"] = index.Value;
            return parameters;
        }
    }
}
