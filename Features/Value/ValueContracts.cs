using Newtonsoft.Json;
using System.Collections.Generic;

namespace Fatbeans.MCP.Client.Features.ValueFeature
{
    internal static class ValueMethodNames
    {
        internal const string CategoryList = "value.category.list";
        internal const string CategoryCreate = "value.category.create";
        internal const string CategoryRename = "value.category.rename";
        internal const string CategoryDelete = "value.category.delete";
        internal const string CategoryClone = "value.category.clone";
        internal const string List = "value.list";
        internal const string CreateSimple = "value.create_simple";
        internal const string CreateFromPacket = "value.create_from_packet";
        internal const string CreateExpression = "value.create_expression";
        internal const string Update = "value.update";
        internal const string Delete = "value.delete";
        internal const string Clone = "value.clone";
        internal const string Resolve = "value.resolve";
    }

    public sealed class ValueCategoryResult
    {
        [JsonProperty("categoryId")]
        public string CategoryId { get; set; }
        [JsonProperty("categoryName")]
        public string CategoryName { get; set; }
        [JsonProperty("valueCount")]
        public int ValueCount { get; set; }
        [JsonProperty("summary")]
        public string Summary { get; set; }
        [JsonProperty("categoryJson")]
        public string CategoryJson { get; set; }
    }

    public sealed class ValueCategoryListResult
    {
        [JsonProperty("totalCount")]
        public int TotalCount { get; set; }
        [JsonProperty("items")]
        public List<ValueCategoryResult> Items { get; set; }
    }

    public sealed class ValueResult
    {
        [JsonProperty("categoryId")]
        public string CategoryId { get; set; }
        [JsonProperty("categoryName")]
        public string CategoryName { get; set; }
        [JsonProperty("valueId")]
        public string ValueId { get; set; }
        [JsonProperty("valueName")]
        public string ValueName { get; set; }
        [JsonProperty("valueType")]
        public string ValueType { get; set; }
        [JsonProperty("dataType")]
        public string DataType { get; set; }
        [JsonProperty("byteEndian")]
        public string ByteEndian { get; set; }
        [JsonProperty("encodingType")]
        public string EncodingType { get; set; }
        [JsonProperty("simpleValue")]
        public string SimpleValue { get; set; }
        [JsonProperty("fromPacketStartIndex")]
        public int FromPacketStartIndex { get; set; }
        [JsonProperty("fromPacketLen")]
        public int FromPacketLen { get; set; }
        [JsonProperty("fromPacketSearchGridJson")]
        public string FromPacketSearchGridJson { get; set; }
        [JsonProperty("expression")]
        public string Expression { get; set; }
        [JsonProperty("lastValue")]
        public string LastValue { get; set; }
        [JsonProperty("summary")]
        public string Summary { get; set; }
        [JsonProperty("valueJson")]
        public string ValueJson { get; set; }
    }

    public sealed class ValueListResult
    {
        [JsonProperty("categoryId")]
        public string CategoryId { get; set; }
        [JsonProperty("categoryName")]
        public string CategoryName { get; set; }
        [JsonProperty("totalCount")]
        public int TotalCount { get; set; }
        [JsonProperty("items")]
        public List<ValueResult> Items { get; set; }
    }

    public sealed class ValueActionResult
    {
        [JsonProperty("operation")]
        public string Operation { get; set; }
        [JsonProperty("affectedCount")]
        public int AffectedCount { get; set; }
        [JsonProperty("categoryId")]
        public string CategoryId { get; set; }
        [JsonProperty("categoryName")]
        public string CategoryName { get; set; }
        [JsonProperty("valueId")]
        public string ValueId { get; set; }
        [JsonProperty("valueName")]
        public string ValueName { get; set; }
        [JsonProperty("message")]
        public string Message { get; set; }
    }

    public sealed class ValueResolveResult
    {
        [JsonProperty("categoryId")]
        public string CategoryId { get; set; }
        [JsonProperty("categoryName")]
        public string CategoryName { get; set; }
        [JsonProperty("valueId")]
        public string ValueId { get; set; }
        [JsonProperty("valueName")]
        public string ValueName { get; set; }
        [JsonProperty("valueType")]
        public string ValueType { get; set; }
        [JsonProperty("dataType")]
        public string DataType { get; set; }
        [JsonProperty("resolvedText")]
        public string ResolvedText { get; set; }
        [JsonProperty("resolvedHex")]
        public string ResolvedHex { get; set; }
        [JsonProperty("resolvedBase64")]
        public string ResolvedBase64 { get; set; }
        [JsonProperty("byteLength")]
        public int ByteLength { get; set; }
        [JsonProperty("lastValue")]
        public string LastValue { get; set; }
        [JsonProperty("usedPacketGuid")]
        public string UsedPacketGuid { get; set; }
        [JsonProperty("usedPacketIndex")]
        public int? UsedPacketIndex { get; set; }
        [JsonProperty("message")]
        public string Message { get; set; }
    }
}
