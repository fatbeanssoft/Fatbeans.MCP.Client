using Fatbeans.MCP.Client.Configuration;
using Fatbeans.MCP.Client.Features.Mcp;
using Fatbeans.MCP.Client.Infrastructure.Pipe;
using ModelContextProtocol.Server;
using System.ComponentModel;

namespace Fatbeans.MCP.Client.Features.ValueFeature
{
    [McpServerToolType]
    public sealed class ValueMcpTools
    {
        private readonly McpOptions _options;

        public ValueMcpTools(McpOptions options)
        {
            _options = options;
        }

        [McpServerTool, Description(McpMethodDescriptions.ValueCategoryList)]
        public object ValueCategoryList()
        {
            using (PipeInvoker invoker = CreateInvoker())
            {
                return new ValueServiceClient(invoker).CategoryList();
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.ValueCategoryCreate)]
        public object ValueCategoryCreate(
            [Description("可选，分类名称。用于在列表中识别该分类；不传时服务端通常会生成默认名称。")]
            string categoryName = null)
        {
            using (PipeInvoker invoker = CreateInvoker())
            {
                return new ValueServiceClient(invoker).CategoryCreate(categoryName);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.ValueCategoryRename)]
        public object ValueCategoryRename(
            [Description("必填，要重命名的分类 ID。建议先通过 value.category.list 获取，避免按名称猜测。")]
            string categoryId,
            [Description("必填，新分类名称。用于替换原显示名称，不会改变分类中的值定义内容。")]
            string newCategoryName)
        {
            using (PipeInvoker invoker = CreateInvoker())
            {
                return new ValueServiceClient(invoker).CategoryRename(categoryId, newCategoryName);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.ValueCategoryDelete)]
        public object ValueCategoryDelete(
            [Description("必填，要删除的分类 ID。删除后通常会连同该分类下的全部值定义一起移除。")]
            string categoryId)
        {
            using (PipeInvoker invoker = CreateInvoker())
            {
                return new ValueServiceClient(invoker).CategoryDelete(categoryId);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.ValueCategoryClone)]
        public object ValueCategoryClone(
            [Description("必填，要复制的源分类 ID。复制时会连同其中全部值定义一起复制。")]
            string categoryId,
            [Description("可选，复制后新分类名称。不传时系统通常会自动生成带“复制”含义的新名称。")]
            string newCategoryName = null)
        {
            using (PipeInvoker invoker = CreateInvoker())
            {
                return new ValueServiceClient(invoker).CategoryClone(categoryId, newCategoryName);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.ValueList)]
        public object ValueList(
            [Description("必填，要查看的分类 ID。用于返回该分类下的全部值定义列表。")]
            string categoryId)
        {
            using (PipeInvoker invoker = CreateInvoker())
            {
                return new ValueServiceClient(invoker).List(categoryId);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.ValueCreateSimple)]
        public object ValueCreateSimple(
            [Description("必填，目标分类 ID。新建的简单值会被放入该分类下。")]
            string categoryId,
            [Description("必填，值名称。后续表达式引用时通常按名称引用，因此应保持清晰且唯一。")]
            string valueName,
            [Description("可选，数据类型：Int、Double、Bytes、String。决定 simpleValue 的解释方式和后续解析结果类型。")]
            string dataType = null,
            [Description("必填，固定值内容。Int/Double 传数字文本，Bytes 传 HEX 字符串，String 传普通文本。")]
            string simpleValue = null,
            [Description("可选，字节序：BigEndian、LittleEndian。主要对 Int、Double、Bytes 等二进制解释场景有意义。")]
            string byteEndian = null,
            [Description("可选，字符串编码：UTF8、GB、Big5。主要在 dataType=String 或文本与字节互转时使用。")]
            string encodingType = null)
        {
            using (PipeInvoker invoker = CreateInvoker())
            {
                return new ValueServiceClient(invoker).CreateSimple(categoryId, valueName, dataType, simpleValue, byteEndian, encodingType);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.ValueCreateFromPacket)]
        public object ValueCreateFromPacket(
            [Description("必填，目标分类 ID。新建的封包取值定义会被放入该分类下。")]
            string categoryId,
            [Description("必填，值名称。后续表达式值通常会按该名称引用。")]
            string valueName,
            [Description("可选，数据类型：Int、Double、Bytes、String。决定截取出的字节如何被解析。")]
            string dataType = null,
            [Description("可选，封包匹配的 HexGridInfo JSON。适合复杂字节匹配；若同时传 searchHex，通常优先由服务端按既定规则处理。")]
            string fromPacketSearchGridJson = null,
            [Description("可选，顺序 HEX 匹配串，例如 AB FF 3C。适合简单连续字节匹配。")]
            string searchHex = null,
            [Description("必填，取值起始偏移。通常是相对匹配起点后的字节偏移。")]
            int? fromPacketStartIndex = null,
            [Description("必填，取值长度。单位通常为字节数；需与 dataType 和实际封包结构匹配。")]
            int? fromPacketLen = null,
            [Description("可选，字节序：BigEndian、LittleEndian。对整数、浮点等二进制数值解析尤为重要。")]
            string byteEndian = null,
            [Description("可选，字符串编码：UTF8、GB、Big5。仅在按字符串解释截取结果时有意义。")]
            string encodingType = null)
        {
            using (PipeInvoker invoker = CreateInvoker())
            {
                return new ValueServiceClient(invoker).CreateFromPacket(categoryId, valueName, dataType, fromPacketSearchGridJson, searchHex, fromPacketStartIndex, fromPacketLen, byteEndian, encodingType);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.ValueCreateExpression)]
        public object ValueCreateExpression(
            [Description("必填，目标分类 ID。表达式值会被创建到该分类下。")]
            string categoryId,
            [Description("必填，值名称。后续其他表达式或界面展示会通过该名称识别。")]
            string valueName,
            [Description("可选，数据类型：Int、Double、Bytes、String。决定表达式结果的期望输出类型。")]
            string dataType = null,
            [Description("必填，表达式内容。通常可通过 {值名称} 引用已存在的简单值或封包取值定义。")]
            string expression = null,
            [Description("可选，字节序：BigEndian、LittleEndian。主要在结果需要按二进制数值或字节序解释时使用。")]
            string byteEndian = null,
            [Description("可选，字符串编码：UTF8、GB、Big5。主要在结果涉及字符串和字节转换时使用。")]
            string encodingType = null)
        {
            using (PipeInvoker invoker = CreateInvoker())
            {
                return new ValueServiceClient(invoker).CreateExpression(categoryId, valueName, dataType, expression, byteEndian, encodingType);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.ValueUpdate)]
        public object ValueUpdate(
            [Description("必填，要更新的值 ID。建议先通过 value.list 获取，避免按名称猜测目标值。")]
            string valueId,
            [Description("可选，目标分类 ID。传入后可把该值移动到其他分类；不传通常保留原分类。")]
            string categoryId = null,
            [Description("可选，新的值名称。若表达式按名称引用该值，改名后相关引用可能需要一并检查。")]
            string valueName = null,
            [Description("可选，值类型：Simple、FromPacket、Expression。可用于把现有值切换为其他定义方式。")]
            string valueType = null,
            [Description("可选，数据类型：Int、Double、Bytes、String。决定值内容或解析结果的解释方式。")]
            string dataType = null,
            [Description("可选，简单值内容。仅在 Simple 值或切换为 Simple 时有意义。")]
            string simpleValue = null,
            [Description("可选，封包匹配的 HexGridInfo JSON。用于 FromPacket 值的复杂匹配条件。")]
            string fromPacketSearchGridJson = null,
            [Description("可选，顺序 HEX 匹配串，例如 AB FF 3C。用于 FromPacket 值的简单匹配条件。")]
            string searchHex = null,
            [Description("可选，取值起始偏移。仅在 FromPacket 值中有意义。")]
            int? fromPacketStartIndex = null,
            [Description("可选，取值长度。单位通常为字节数；仅在 FromPacket 值中有意义。")]
            int? fromPacketLen = null,
            [Description("可选，表达式内容。仅在 Expression 值或切换为 Expression 时有意义。")]
            string expression = null,
            [Description("可选，字节序：BigEndian、LittleEndian。用于控制数值或字节相关解析方式。")]
            string byteEndian = null,
            [Description("可选，字符串编码：UTF8、GB、Big5。用于文本与字节互转场景。")]
            string encodingType = null)
        {
            using (PipeInvoker invoker = CreateInvoker())
            {
                return new ValueServiceClient(invoker).Update(valueId, categoryId, valueName, valueType, dataType, simpleValue, fromPacketSearchGridJson, searchHex, fromPacketStartIndex, fromPacketLen, expression, byteEndian, encodingType);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.ValueDelete)]
        public object ValueDelete(
            [Description("必填，要删除的值 ID。删除后若有表达式依赖该值名称，相关解析可能失败。")]
            string valueId)
        {
            using (PipeInvoker invoker = CreateInvoker())
            {
                return new ValueServiceClient(invoker).Delete(valueId);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.ValueClone)]
        public object ValueClone(
            [Description("必填，要复制的源值 ID。复制后会生成新的 valueId。")]
            string valueId,
            [Description("可选，目标分类 ID。不传时通常复制到原分类；传入后可直接复制到其他分类。")]
            string categoryId = null,
            [Description("可选，新值名称。不传时系统通常会自动生成带“复制”含义且唯一的新名称。")]
            string newValueName = null)
        {
            using (PipeInvoker invoker = CreateInvoker())
            {
                return new ValueServiceClient(invoker).Clone(valueId, categoryId, newValueName);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.ValueResolve)]
        public object ValueResolve(
            [Description("必填，要解析的值 ID。用于查看当前常量值、表达式结果，或在指定封包上下文中即时解析。")]
            string valueId,
            [Description("可选，封包 GUID。适合在封包列表可能变化时稳定定位某个封包上下文。")]
            string guid = null,
            [Description("可选，封包索引。基于当前列表顺序定位封包；列表变化时通常不如 guid 稳定。")]
            int? index = null)
        {
            using (PipeInvoker invoker = CreateInvoker())
            {
                return new ValueServiceClient(invoker).Resolve(valueId, guid, index);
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
