using Fatbeans.MCP.Client.Infrastructure.Pipe;
using Newtonsoft.Json.Linq;

namespace Fatbeans.MCP.Client.Features.ArchiveFeature
{
    public sealed class ArchiveServiceClient
    {
        private readonly PipeInvoker _pipeInvoker;

        internal ArchiveServiceClient(PipeInvoker pipeInvoker)
        {
            _pipeInvoker = pipeInvoker;
        }

        internal TypedPipeResponse<ArchiveFileResult> Open(string filePath)
        {
            return _pipeInvoker.InvokeTyped<ArchiveFileResult>(ArchiveMethodNames.Open, CreateFilePathParameters(filePath));
        }

        internal TypedPipeResponse<ArchiveFileResult> SaveAll(string filePath)
        {
            return _pipeInvoker.InvokeTyped<ArchiveFileResult>(ArchiveMethodNames.SaveAll, CreateFilePathParameters(filePath));
        }

        internal TypedPipeResponse<ArchiveFileResult> SaveVisible(string filePath)
        {
            return _pipeInvoker.InvokeTyped<ArchiveFileResult>(ArchiveMethodNames.SaveVisible, CreateFilePathParameters(filePath));
        }

        internal TypedPipeResponse<ArchiveHistoryListResult> HistoryList()
        {
            return _pipeInvoker.InvokeTyped<ArchiveHistoryListResult>(ArchiveMethodNames.HistoryList, null);
        }

        internal TypedPipeResponse<ArchiveHistoryClearResult> HistoryClear()
        {
            return _pipeInvoker.InvokeTyped<ArchiveHistoryClearResult>(ArchiveMethodNames.HistoryClear, null);
        }

        internal TypedPipeResponse<ArchiveFileResult> ExportJson(string filePath, string sourceType = null, bool? grouped = null)
        {
            return _pipeInvoker.InvokeTyped<ArchiveFileResult>(ArchiveMethodNames.ExportJson, CreateExportParameters(filePath, sourceType, grouped));
        }

        internal TypedPipeResponse<ArchiveFileResult> ExportText(string filePath, string sourceType = null, bool? grouped = null)
        {
            return _pipeInvoker.InvokeTyped<ArchiveFileResult>(ArchiveMethodNames.ExportText, CreateExportParameters(filePath, sourceType, grouped));
        }

        internal TypedPipeResponse<ArchiveFileResult> ExportXml(string filePath, string sourceType = null, bool? grouped = null)
        {
            return _pipeInvoker.InvokeTyped<ArchiveFileResult>(ArchiveMethodNames.ExportXml, CreateExportParameters(filePath, sourceType, grouped));
        }

        internal TypedPipeResponse<ArchiveFileResult> ExportCsv(string filePath, string sourceType = null, bool? grouped = null)
        {
            return _pipeInvoker.InvokeTyped<ArchiveFileResult>(ArchiveMethodNames.ExportCsv, CreateExportParameters(filePath, sourceType, grouped));
        }

        private JObject CreateFilePathParameters(string filePath)
        {
            JObject parameters = new JObject();
            if (filePath != null)
                parameters["filePath"] = filePath;
            return parameters;
        }

        private JObject CreateExportParameters(string filePath, string sourceType, bool? grouped)
        {
            JObject parameters = CreateFilePathParameters(filePath);
            if (sourceType != null)
                parameters["sourceType"] = sourceType;
            if (grouped.HasValue)
                parameters["grouped"] = grouped.Value;
            return parameters;
        }
    }
}
