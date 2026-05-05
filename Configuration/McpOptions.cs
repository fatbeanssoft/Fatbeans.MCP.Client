using System;

namespace Fatbeans.MCP.Client.Configuration
{
    public sealed class McpOptions
    {
        internal string ServerName { get; private set; }

        internal string PipeName { get; private set; }

        internal int TimeoutMilliseconds { get; private set; }

        internal bool CompactToolMode { get; private set; }

        private McpOptions()
        {
            PipeName = "fatbeans.mcp";
            ServerName = ".";
            TimeoutMilliseconds = 5000;
        }

        internal static McpOptions FromClientOptions(ClientOptions options)
        {
            if (options == null)
                throw new ArgumentNullException(nameof(options));

            return new McpOptions()
            {
                PipeName = options.PipeName,
                ServerName = options.ServerName,
                TimeoutMilliseconds = options.TimeoutMilliseconds,
                CompactToolMode = options.CompactMcpTools
            };
        }
    }
}
