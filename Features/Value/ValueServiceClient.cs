using Fatbeans.MCP.Client.Infrastructure.Pipe;
using Newtonsoft.Json.Linq;

namespace Fatbeans.MCP.Client.Features.ValueFeature
{
    public sealed class ValueServiceClient
    {
        private readonly PipeInvoker _pipeInvoker;

        internal ValueServiceClient(PipeInvoker pipeInvoker)
        {
            _pipeInvoker = pipeInvoker;
        }

        internal TypedPipeResponse<ValueCategoryListResult> CategoryList()
        {
            return _pipeInvoker.InvokeTyped<ValueCategoryListResult>(ValueMethodNames.CategoryList, null);
        }

        internal TypedPipeResponse<ValueCategoryResult> CategoryCreate(string categoryName = null)
        {
            JObject parameters = new JObject();
            if (categoryName != null) parameters["categoryName"] = categoryName;
            return _pipeInvoker.InvokeTyped<ValueCategoryResult>(ValueMethodNames.CategoryCreate, parameters);
        }

        internal TypedPipeResponse<ValueCategoryResult> CategoryRename(string categoryId, string newCategoryName)
        {
            JObject parameters = new JObject();
            if (categoryId != null) parameters["categoryId"] = categoryId;
            if (newCategoryName != null) parameters["newCategoryName"] = newCategoryName;
            return _pipeInvoker.InvokeTyped<ValueCategoryResult>(ValueMethodNames.CategoryRename, parameters);
        }

        internal TypedPipeResponse<ValueActionResult> CategoryDelete(string categoryId)
        {
            JObject parameters = new JObject();
            if (categoryId != null) parameters["categoryId"] = categoryId;
            return _pipeInvoker.InvokeTyped<ValueActionResult>(ValueMethodNames.CategoryDelete, parameters);
        }

        internal TypedPipeResponse<ValueCategoryResult> CategoryClone(string categoryId, string newCategoryName = null)
        {
            JObject parameters = new JObject();
            if (categoryId != null) parameters["categoryId"] = categoryId;
            if (newCategoryName != null) parameters["newCategoryName"] = newCategoryName;
            return _pipeInvoker.InvokeTyped<ValueCategoryResult>(ValueMethodNames.CategoryClone, parameters);
        }

        internal TypedPipeResponse<ValueListResult> List(string categoryId)
        {
            JObject parameters = new JObject();
            if (categoryId != null) parameters["categoryId"] = categoryId;
            return _pipeInvoker.InvokeTyped<ValueListResult>(ValueMethodNames.List, parameters);
        }

        internal TypedPipeResponse<ValueResult> CreateSimple(string categoryId, string valueName, string dataType = null, string simpleValue = null, string byteEndian = null, string encodingType = null)
        {
            JObject parameters = CreateBaseValueParameters(categoryId, null, valueName, dataType, byteEndian, encodingType);
            if (simpleValue != null) parameters["simpleValue"] = simpleValue;
            return _pipeInvoker.InvokeTyped<ValueResult>(ValueMethodNames.CreateSimple, parameters);
        }

        internal TypedPipeResponse<ValueResult> CreateFromPacket(string categoryId, string valueName, string dataType = null, string fromPacketSearchGridJson = null, string searchHex = null, int? fromPacketStartIndex = null, int? fromPacketLen = null, string byteEndian = null, string encodingType = null)
        {
            JObject parameters = CreateBaseValueParameters(categoryId, null, valueName, dataType, byteEndian, encodingType);
            if (fromPacketSearchGridJson != null) parameters["fromPacketSearchGridJson"] = fromPacketSearchGridJson;
            if (searchHex != null) parameters["searchHex"] = searchHex;
            if (fromPacketStartIndex.HasValue) parameters["fromPacketStartIndex"] = fromPacketStartIndex.Value;
            if (fromPacketLen.HasValue) parameters["fromPacketLen"] = fromPacketLen.Value;
            return _pipeInvoker.InvokeTyped<ValueResult>(ValueMethodNames.CreateFromPacket, parameters);
        }

        internal TypedPipeResponse<ValueResult> CreateExpression(string categoryId, string valueName, string dataType = null, string expression = null, string byteEndian = null, string encodingType = null)
        {
            JObject parameters = CreateBaseValueParameters(categoryId, null, valueName, dataType, byteEndian, encodingType);
            if (expression != null) parameters["expression"] = expression;
            return _pipeInvoker.InvokeTyped<ValueResult>(ValueMethodNames.CreateExpression, parameters);
        }

        internal TypedPipeResponse<ValueResult> Update(string valueId, string categoryId = null, string valueName = null, string valueType = null, string dataType = null, string simpleValue = null, string fromPacketSearchGridJson = null, string searchHex = null, int? fromPacketStartIndex = null, int? fromPacketLen = null, string expression = null, string byteEndian = null, string encodingType = null)
        {
            JObject parameters = CreateBaseValueParameters(categoryId, valueId, valueName, dataType, byteEndian, encodingType);
            if (valueType != null) parameters["valueType"] = valueType;
            if (simpleValue != null) parameters["simpleValue"] = simpleValue;
            if (fromPacketSearchGridJson != null) parameters["fromPacketSearchGridJson"] = fromPacketSearchGridJson;
            if (searchHex != null) parameters["searchHex"] = searchHex;
            if (fromPacketStartIndex.HasValue) parameters["fromPacketStartIndex"] = fromPacketStartIndex.Value;
            if (fromPacketLen.HasValue) parameters["fromPacketLen"] = fromPacketLen.Value;
            if (expression != null) parameters["expression"] = expression;
            return _pipeInvoker.InvokeTyped<ValueResult>(ValueMethodNames.Update, parameters);
        }

        internal TypedPipeResponse<ValueActionResult> Delete(string valueId)
        {
            JObject parameters = new JObject();
            if (valueId != null) parameters["valueId"] = valueId;
            return _pipeInvoker.InvokeTyped<ValueActionResult>(ValueMethodNames.Delete, parameters);
        }

        internal TypedPipeResponse<ValueResult> Clone(string valueId, string categoryId = null, string newValueName = null)
        {
            JObject parameters = new JObject();
            if (valueId != null) parameters["valueId"] = valueId;
            if (categoryId != null) parameters["categoryId"] = categoryId;
            if (newValueName != null) parameters["newValueName"] = newValueName;
            return _pipeInvoker.InvokeTyped<ValueResult>(ValueMethodNames.Clone, parameters);
        }

        internal TypedPipeResponse<ValueResolveResult> Resolve(string valueId, string guid = null, int? index = null)
        {
            JObject parameters = new JObject();
            if (valueId != null) parameters["valueId"] = valueId;
            if (guid != null) parameters["guid"] = guid;
            if (index.HasValue) parameters["index"] = index.Value;
            return _pipeInvoker.InvokeTyped<ValueResolveResult>(ValueMethodNames.Resolve, parameters);
        }

        private static JObject CreateBaseValueParameters(string categoryId, string valueId, string valueName, string dataType, string byteEndian, string encodingType)
        {
            JObject parameters = new JObject();
            if (categoryId != null) parameters["categoryId"] = categoryId;
            if (valueId != null) parameters["valueId"] = valueId;
            if (valueName != null) parameters["valueName"] = valueName;
            if (dataType != null) parameters["dataType"] = dataType;
            if (byteEndian != null) parameters["byteEndian"] = byteEndian;
            if (encodingType != null) parameters["encodingType"] = encodingType;
            return parameters;
        }
    }
}
