using Fatbeans.MCP.Client.Infrastructure.Pipe;
using Newtonsoft.Json.Linq;

namespace Fatbeans.MCP.Client.Features.PacketFeature
{
    internal sealed class PacketServiceClient
    {
        private readonly PipeInvoker _pipeInvoker;

        internal PacketServiceClient(PipeInvoker pipeInvoker)
        {
            _pipeInvoker = pipeInvoker;
        }

        internal TypedPipeResponse<PacketListResult> List(int? pageIndex = null, int? pageSize = null)
        {
            JObject parameters = null;
            if (pageIndex.HasValue || pageSize.HasValue)
            {
                parameters = new JObject();
                if (pageIndex.HasValue)
                    parameters["pageIndex"] = pageIndex.Value;
                if (pageSize.HasValue)
                    parameters["pageSize"] = pageSize.Value;
            }

            return _pipeInvoker.InvokeTyped<PacketListResult>(PacketMethodNames.List, parameters);
        }

        internal TypedPipeResponse<PacketDetailResult> Get(string guid = null, int? index = null)
        {
            JObject parameters = new JObject();
            if (!string.IsNullOrWhiteSpace(guid))
                parameters["guid"] = guid;
            if (index.HasValue)
                parameters["index"] = index.Value;

            return _pipeInvoker.InvokeTyped<PacketDetailResult>(PacketMethodNames.Get, parameters);
        }

        internal TypedPipeResponse<PacketCountResult> Count()
        {
            return _pipeInvoker.InvokeTyped<PacketCountResult>(PacketMethodNames.Count, null);
        }

        internal TypedPipeResponse<PacketSummaryResult> SummaryGet(string guid = null, int? index = null)
        {
            JObject parameters = new JObject();
            if (!string.IsNullOrWhiteSpace(guid))
                parameters["guid"] = guid;
            if (index.HasValue)
                parameters["index"] = index.Value;

            return _pipeInvoker.InvokeTyped<PacketSummaryResult>(PacketMethodNames.SummaryGet, parameters);
        }

        internal TypedPipeResponse<PacketSearchResult> Search(
            string searchValue,
            string searchType = null,
            int? startIndex = null,
            bool? isMatchWord = null,
            bool? isCaseSensitive = null)
        {
            JObject parameters = new JObject();
            if (!string.IsNullOrWhiteSpace(searchValue))
                parameters["searchValue"] = searchValue;
            if (!string.IsNullOrWhiteSpace(searchType))
                parameters["searchType"] = searchType;
            if (startIndex.HasValue)
                parameters["startIndex"] = startIndex.Value;
            if (isMatchWord.HasValue)
                parameters["isMatchWord"] = isMatchWord.Value;
            if (isCaseSensitive.HasValue)
                parameters["isCaseSensitive"] = isCaseSensitive.Value;

            return _pipeInvoker.InvokeTyped<PacketSearchResult>(PacketMethodNames.Search, parameters);
        }

        internal TypedPipeResponse<PacketMemoGetResult> MemoGet(string guid = null, int? index = null, string[] guids = null, int[] indexes = null)
        {
            JObject parameters = new JObject();
            if (!string.IsNullOrWhiteSpace(guid))
                parameters["guid"] = guid;
            if (index.HasValue)
                parameters["index"] = index.Value;
            if (guids != null && guids.Length > 0)
                parameters["guids"] = JArray.FromObject(guids);
            if (indexes != null && indexes.Length > 0)
                parameters["indexes"] = JArray.FromObject(indexes);

            return _pipeInvoker.InvokeTyped<PacketMemoGetResult>(PacketMethodNames.MemoGet, parameters);
        }

        internal TypedPipeResponse<PacketMemoSetResult> MemoSet(string memo, string guid = null, int? index = null, string[] guids = null, int[] indexes = null)
        {
            JObject parameters = new JObject();
            parameters["memo"] = memo ?? string.Empty;
            if (!string.IsNullOrWhiteSpace(guid))
                parameters["guid"] = guid;
            if (index.HasValue)
                parameters["index"] = index.Value;
            if (guids != null && guids.Length > 0)
                parameters["guids"] = JArray.FromObject(guids);
            if (indexes != null && indexes.Length > 0)
                parameters["indexes"] = JArray.FromObject(indexes);

            return _pipeInvoker.InvokeTyped<PacketMemoSetResult>(PacketMethodNames.MemoSet, parameters);
        }

        internal TypedPipeResponse<PacketActionResult> Resend(string guid = null, int? index = null, string[] guids = null, int[] indexes = null)
        {
            JObject parameters = new JObject();
            if (!string.IsNullOrWhiteSpace(guid))
                parameters["guid"] = guid;
            if (index.HasValue)
                parameters["index"] = index.Value;
            if (guids != null && guids.Length > 0)
                parameters["guids"] = JArray.FromObject(guids);
            if (indexes != null && indexes.Length > 0)
                parameters["indexes"] = JArray.FromObject(indexes);

            return _pipeInvoker.InvokeTyped<PacketActionResult>(PacketMethodNames.Resend, parameters);
        }

        internal TypedPipeResponse<PacketActionResult> ModifyAndResend(
            string guid = null,
            int? index = null,
            string hexData = null,
            string base64Data = null,
            string textData = null,
            string textEncoding = null,
            string requestMethod = null,
            string url = null,
            string requestHeaders = null,
            string requestBodyHex = null,
            string requestBodyBase64 = null,
            string requestBodyText = null)
        {
            JObject parameters = new JObject();
            if (!string.IsNullOrWhiteSpace(guid))
                parameters["guid"] = guid;
            if (index.HasValue)
                parameters["index"] = index.Value;
            if (!string.IsNullOrWhiteSpace(hexData))
                parameters["hexData"] = hexData;
            if (!string.IsNullOrWhiteSpace(base64Data))
                parameters["base64Data"] = base64Data;
            if (textData != null)
                parameters["textData"] = textData;
            if (!string.IsNullOrWhiteSpace(textEncoding))
                parameters["textEncoding"] = textEncoding;
            if (!string.IsNullOrWhiteSpace(requestMethod))
                parameters["requestMethod"] = requestMethod;
            if (!string.IsNullOrWhiteSpace(url))
                parameters["url"] = url;
            if (!string.IsNullOrWhiteSpace(requestHeaders))
                parameters["requestHeaders"] = requestHeaders;
            if (!string.IsNullOrWhiteSpace(requestBodyHex))
                parameters["requestBodyHex"] = requestBodyHex;
            if (!string.IsNullOrWhiteSpace(requestBodyBase64))
                parameters["requestBodyBase64"] = requestBodyBase64;
            if (requestBodyText != null)
                parameters["requestBodyText"] = requestBodyText;

            return _pipeInvoker.InvokeTyped<PacketActionResult>(PacketMethodNames.ModifyAndResend, parameters);
        }

        internal TypedPipeResponse<PacketConvertResult> Convert(string format, string guid = null, int? index = null, string textEncoding = null)
        {
            JObject parameters = new JObject();
            if (!string.IsNullOrWhiteSpace(format))
                parameters["format"] = format;
            if (!string.IsNullOrWhiteSpace(guid))
                parameters["guid"] = guid;
            if (index.HasValue)
                parameters["index"] = index.Value;
            if (!string.IsNullOrWhiteSpace(textEncoding))
                parameters["textEncoding"] = textEncoding;

            return _pipeInvoker.InvokeTyped<PacketConvertResult>(PacketMethodNames.Convert, parameters);
        }

        internal TypedPipeResponse<PacketNoteListResult> ListNote(string guid = null, int? index = null)
        {
            JObject parameters = new JObject();
            if (!string.IsNullOrWhiteSpace(guid))
                parameters["guid"] = guid;
            if (index.HasValue)
                parameters["index"] = index.Value;

            return _pipeInvoker.InvokeTyped<PacketNoteListResult>(PacketMethodNames.ListNote, parameters);
        }

        internal TypedPipeResponse<PacketNoteEditResult> EditNote(string memo, int startOffset, int endOffset, string guid = null, int? index = null)
        {
            JObject parameters = new JObject();
            parameters["memo"] = memo ?? string.Empty;
            parameters["startOffset"] = startOffset;
            parameters["endOffset"] = endOffset;
            if (!string.IsNullOrWhiteSpace(guid))
                parameters["guid"] = guid;
            if (index.HasValue)
                parameters["index"] = index.Value;

            return _pipeInvoker.InvokeTyped<PacketNoteEditResult>(PacketMethodNames.EditNote, parameters);
        }

        internal TypedPipeResponse<PacketNoteEditResult> DelNote(int startOffset, int endOffset, string guid = null, int? index = null)
        {
            JObject parameters = new JObject();
            parameters["startOffset"] = startOffset;
            parameters["endOffset"] = endOffset;
            if (!string.IsNullOrWhiteSpace(guid))
                parameters["guid"] = guid;
            if (index.HasValue)
                parameters["index"] = index.Value;

            return _pipeInvoker.InvokeTyped<PacketNoteEditResult>(PacketMethodNames.DelNote, parameters);
        }

        internal TypedPipeResponse<PacketActionResult> SetColor(int colorFlag, string guid = null, int? index = null, string[] guids = null, int[] indexes = null)
        {
            JObject parameters = new JObject();
            parameters["colorFlag"] = colorFlag;
            if (!string.IsNullOrWhiteSpace(guid))
                parameters["guid"] = guid;
            if (index.HasValue)
                parameters["index"] = index.Value;
            if (guids != null && guids.Length > 0)
                parameters["guids"] = JArray.FromObject(guids);
            if (indexes != null && indexes.Length > 0)
                parameters["indexes"] = JArray.FromObject(indexes);

            return _pipeInvoker.InvokeTyped<PacketActionResult>(PacketMethodNames.SetColor, parameters);
        }
    }
}
