using Fatbeans.MCP.Client.Infrastructure.Pipe;
using Newtonsoft.Json.Linq;

namespace Fatbeans.MCP.Client.Features.SenderFeature
{
    public sealed class SenderServiceClient
    {
        private readonly PipeInvoker _pipeInvoker;

        internal SenderServiceClient(PipeInvoker pipeInvoker)
        {
            _pipeInvoker = pipeInvoker;
        }

        internal TypedPipeResponse<SenderSchemeListResult> SchemeList()
        {
            return _pipeInvoker.InvokeTyped<SenderSchemeListResult>(SenderMethodNames.SchemeList, null);
        }

        internal TypedPipeResponse<SenderSchemeResult> SchemeCreate(string schemeName = null, string loopMode = null, int? sendNumber = null, int? sendIntervalMin = null, int? sendIntervalMax = null)
        {
            JObject parameters = new JObject();
            if (schemeName != null) parameters["schemeName"] = schemeName;
            if (loopMode != null) parameters["loopMode"] = loopMode;
            if (sendNumber.HasValue) parameters["sendNumber"] = sendNumber.Value;
            if (sendIntervalMin.HasValue) parameters["sendIntervalMin"] = sendIntervalMin.Value;
            if (sendIntervalMax.HasValue) parameters["sendIntervalMax"] = sendIntervalMax.Value;
            return _pipeInvoker.InvokeTyped<SenderSchemeResult>(SenderMethodNames.SchemeCreate, parameters);
        }

        internal TypedPipeResponse<SenderActionResult> SchemeDelete(string schemeId)
        {
            JObject parameters = new JObject();
            if (schemeId != null) parameters["schemeId"] = schemeId;
            return _pipeInvoker.InvokeTyped<SenderActionResult>(SenderMethodNames.SchemeDelete, parameters);
        }

        internal TypedPipeResponse<SenderSchemeResult> SchemeRename(string schemeId, string newSchemeName)
        {
            JObject parameters = new JObject();
            if (schemeId != null) parameters["schemeId"] = schemeId;
            if (newSchemeName != null) parameters["newSchemeName"] = newSchemeName;
            return _pipeInvoker.InvokeTyped<SenderSchemeResult>(SenderMethodNames.SchemeRename, parameters);
        }

        internal TypedPipeResponse<SenderSchemeResult> SchemeClone(string schemeId, string newSchemeName = null)
        {
            JObject parameters = new JObject();
            if (schemeId != null) parameters["schemeId"] = schemeId;
            if (newSchemeName != null) parameters["newSchemeName"] = newSchemeName;
            return _pipeInvoker.InvokeTyped<SenderSchemeResult>(SenderMethodNames.SchemeClone, parameters);
        }

        internal TypedPipeResponse<SenderPacketListResult> PacketList(string schemeId)
        {
            JObject parameters = new JObject();
            if (schemeId != null) parameters["schemeId"] = schemeId;
            return _pipeInvoker.InvokeTyped<SenderPacketListResult>(SenderMethodNames.PacketList, parameters);
        }

        internal TypedPipeResponse<SenderPacketResult> PacketAdd(string schemeId, string packetId = null, int? sortId = null, bool? isSelect = null, string memo = null, bool? isHex = null, string data = null, string hexData = null, string textData = null, int? loops = null, string advStepRuleJson = null)
        {
            JObject parameters = CreatePacketParameters(schemeId, packetId, sortId, isSelect, memo, isHex, data, hexData, textData, loops, advStepRuleJson);
            return _pipeInvoker.InvokeTyped<SenderPacketResult>(SenderMethodNames.PacketAdd, parameters);
        }

        internal TypedPipeResponse<SenderPacketResult> PacketUpdate(string schemeId, string packetId, int? sortId = null, bool? isSelect = null, string memo = null, bool? isHex = null, string data = null, string hexData = null, string textData = null, int? loops = null, string advStepRuleJson = null)
        {
            JObject parameters = CreatePacketParameters(schemeId, packetId, sortId, isSelect, memo, isHex, data, hexData, textData, loops, advStepRuleJson);
            return _pipeInvoker.InvokeTyped<SenderPacketResult>(SenderMethodNames.PacketUpdate, parameters);
        }

        internal TypedPipeResponse<SenderActionResult> PacketDelete(string schemeId, string packetId)
        {
            JObject parameters = new JObject();
            if (schemeId != null) parameters["schemeId"] = schemeId;
            if (packetId != null) parameters["packetId"] = packetId;
            return _pipeInvoker.InvokeTyped<SenderActionResult>(SenderMethodNames.PacketDelete, parameters);
        }

        internal TypedPipeResponse<SenderPacketResult> PacketClone(string schemeId, string packetId)
        {
            JObject parameters = new JObject();
            if (schemeId != null) parameters["schemeId"] = schemeId;
            if (packetId != null) parameters["packetId"] = packetId;
            return _pipeInvoker.InvokeTyped<SenderPacketResult>(SenderMethodNames.PacketClone, parameters);
        }

        internal TypedPipeResponse<SenderPacketResult> PacketAddFromPacket(string schemeId, string guid = null, int? index = null)
        {
            JObject parameters = new JObject();
            if (schemeId != null) parameters["schemeId"] = schemeId;
            if (guid != null) parameters["guid"] = guid;
            if (index.HasValue) parameters["index"] = index.Value;
            return _pipeInvoker.InvokeTyped<SenderPacketResult>(SenderMethodNames.PacketAddFromPacket, parameters);
        }

        internal TypedPipeResponse<SenderStatusResult> Start(string schemeId, string protocol, string targetKey = null, int? sendTarget = null, string srcIP = null, int? srcPort = null, string dstIP = null, int? dstPort = null, string url = null)
        {
            JObject parameters = new JObject();
            if (schemeId != null) parameters["schemeId"] = schemeId;
            if (protocol != null) parameters["protocol"] = protocol;
            if (targetKey != null) parameters["targetKey"] = targetKey;
            if (sendTarget.HasValue) parameters["sendTarget"] = sendTarget.Value;
            if (srcIP != null) parameters["srcIP"] = srcIP;
            if (srcPort.HasValue) parameters["srcPort"] = srcPort.Value;
            if (dstIP != null) parameters["dstIP"] = dstIP;
            if (dstPort.HasValue) parameters["dstPort"] = dstPort.Value;
            if (url != null) parameters["url"] = url;
            return _pipeInvoker.InvokeTyped<SenderStatusResult>(SenderMethodNames.Start, parameters);
        }

        internal TypedPipeResponse<SenderStatusResult> Stop()
        {
            return _pipeInvoker.InvokeTyped<SenderStatusResult>(SenderMethodNames.Stop, null);
        }

        internal TypedPipeResponse<SenderStatusResult> Status()
        {
            return _pipeInvoker.InvokeTyped<SenderStatusResult>(SenderMethodNames.Status, null);
        }

        internal TypedPipeResponse<SenderTargetListResult> TargetTcpList()
        {
            return _pipeInvoker.InvokeTyped<SenderTargetListResult>(SenderMethodNames.TargetTcpList, null);
        }

        internal TypedPipeResponse<SenderActionResult> TargetTcpClear()
        {
            return _pipeInvoker.InvokeTyped<SenderActionResult>(SenderMethodNames.TargetTcpClear, null);
        }

        internal TypedPipeResponse<SenderTargetResult> TargetUdpSet(string srcIP, int srcPort, string dstIP, int dstPort, int? sendTarget = null)
        {
            JObject parameters = new JObject();
            if (srcIP != null) parameters["srcIP"] = srcIP;
            parameters["srcPort"] = srcPort;
            if (dstIP != null) parameters["dstIP"] = dstIP;
            parameters["dstPort"] = dstPort;
            if (sendTarget.HasValue) parameters["sendTarget"] = sendTarget.Value;
            return _pipeInvoker.InvokeTyped<SenderTargetResult>(SenderMethodNames.TargetUdpSet, parameters);
        }

        internal TypedPipeResponse<SenderTargetListResult> TargetWebSocketList()
        {
            return _pipeInvoker.InvokeTyped<SenderTargetListResult>(SenderMethodNames.TargetWebSocketList, null);
        }

        internal TypedPipeResponse<SenderActionResult> TargetWebSocketClear()
        {
            return _pipeInvoker.InvokeTyped<SenderActionResult>(SenderMethodNames.TargetWebSocketClear, null);
        }

        private static JObject CreatePacketParameters(string schemeId, string packetId, int? sortId, bool? isSelect, string memo, bool? isHex, string data, string hexData, string textData, int? loops, string advStepRuleJson)
        {
            JObject parameters = new JObject();
            if (schemeId != null) parameters["schemeId"] = schemeId;
            if (packetId != null) parameters["packetId"] = packetId;
            if (sortId.HasValue) parameters["sortId"] = sortId.Value;
            if (isSelect.HasValue) parameters["isSelect"] = isSelect.Value;
            if (memo != null) parameters["memo"] = memo;
            if (isHex.HasValue) parameters["isHex"] = isHex.Value;
            if (data != null) parameters["data"] = data;
            if (hexData != null) parameters["hexData"] = hexData;
            if (textData != null) parameters["textData"] = textData;
            if (loops.HasValue) parameters["loops"] = loops.Value;
            if (!string.IsNullOrWhiteSpace(advStepRuleJson)) parameters["advStepRuleJson"] = advStepRuleJson;
            return parameters;
        }
    }
}
