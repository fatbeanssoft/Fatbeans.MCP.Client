using Fatbeans.MCP.Client.Configuration;
using Fatbeans.MCP.Client.Infrastructure.Pipe;
using Fatbeans.MCP.Client.Features.Mcp;
using ModelContextProtocol.Server;
using System.ComponentModel;

namespace Fatbeans.MCP.Client.Features.ArchiveFeature
{
    [McpServerToolType]
    public sealed class ArchiveMcpTools
    {
        private readonly McpOptions _options;

        public ArchiveMcpTools(McpOptions options)
        {
            _options = options;
        }

        [McpServerTool, Description(McpMethodDescriptions.ArchiveOpen)]
        public object ArchiveOpen([Description("必填，要打开的归档文件完整路径。通常应为 .fbs 归档文件。")]
            string filePath)
        {
            using (PipeInvoker invoker = CreateInvoker())
            {
                return new ArchiveServiceClient(invoker).Open(filePath);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.ArchiveSaveAll)]
        public object ArchiveSaveAll([Description("必填，归档输出文件完整路径。建议使用 .fbs 扩展名；若目标文件已存在通常会被覆盖。")]
            string filePath)
        {
            using (PipeInvoker invoker = CreateInvoker())
            {
                return new ArchiveServiceClient(invoker).SaveAll(filePath);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.ArchiveSaveVisible)]
        public object ArchiveSaveVisible([Description("必填，归档输出文件完整路径。建议使用 .fbs 扩展名；保存内容基于当前可见封包与分组结果。")]
            string filePath)
        {
            using (PipeInvoker invoker = CreateInvoker())
            {
                return new ArchiveServiceClient(invoker).SaveVisible(filePath);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.ArchiveHistoryList)]
        public object ArchiveHistoryList()
        {
            using (PipeInvoker invoker = CreateInvoker())
            {
                return new ArchiveServiceClient(invoker).HistoryList();
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.ArchiveHistoryClear)]
        public object ArchiveHistoryClear()
        {
            using (PipeInvoker invoker = CreateInvoker())
            {
                return new ArchiveServiceClient(invoker).HistoryClear();
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.ArchiveExportJson)]
        public object ArchiveExportJson(
            [Description("必填，导出文件完整路径。建议使用 .json 扩展名。")]
            string filePath,
            [Description("可选，导出来源，可填 packet 或 group；不传时通常按当前默认视图处理。")]
            string sourceType = null,
            [Description("可选，是否按分组视图导出；true 通常等同于 sourceType=group。")]
            bool? grouped = null)
        {
            using (PipeInvoker invoker = CreateInvoker())
            {
                return new ArchiveServiceClient(invoker).ExportJson(filePath, sourceType, grouped);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.ArchiveExportText)]
        public object ArchiveExportText(
            [Description("必填，导出文件完整路径。建议使用 .txt 扩展名。")]
            string filePath,
            [Description("可选，导出来源，可填 packet 或 group；不传时通常按当前默认视图处理。")]
            string sourceType = null,
            [Description("可选，是否按分组视图导出；true 通常等同于 sourceType=group。")]
            bool? grouped = null)
        {
            using (PipeInvoker invoker = CreateInvoker())
            {
                return new ArchiveServiceClient(invoker).ExportText(filePath, sourceType, grouped);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.ArchiveExportXml)]
        public object ArchiveExportXml(
            [Description("必填，导出文件完整路径。建议使用 .xml 扩展名。")]
            string filePath,
            [Description("可选，导出来源，可填 packet 或 group；不传时通常按当前默认视图处理。")]
            string sourceType = null,
            [Description("可选，是否按分组视图导出；true 通常等同于 sourceType=group。")]
            bool? grouped = null)
        {
            using (PipeInvoker invoker = CreateInvoker())
            {
                return new ArchiveServiceClient(invoker).ExportXml(filePath, sourceType, grouped);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.ArchiveExportCsv)]
        public object ArchiveExportCsv(
            [Description("必填，导出文件完整路径。建议使用 .csv 扩展名。")]
            string filePath,
            [Description("可选，导出来源，可填 packet 或 group；不传时通常按当前默认视图处理。")]
            string sourceType = null,
            [Description("可选，是否按分组视图导出；true 通常等同于 sourceType=group。")]
            bool? grouped = null)
        {
            using (PipeInvoker invoker = CreateInvoker())
            {
                return new ArchiveServiceClient(invoker).ExportCsv(filePath, sourceType, grouped);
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
