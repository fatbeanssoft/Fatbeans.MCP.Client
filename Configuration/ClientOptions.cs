using Newtonsoft.Json.Linq;
using System;

namespace Fatbeans.MCP.Client.Configuration
{
    public sealed class ClientOptions
    {
        internal string PipeName { get; private set; }
        internal string ServerName { get; private set; }
        internal int TimeoutMilliseconds { get; private set; }
        internal string Method { get; private set; }
        internal JObject Parameters { get; private set; }
        internal bool PrettyOutput { get; private set; }
        internal bool RunMcpServer { get; private set; }
        internal bool CompactMcpTools { get; private set; }
        internal bool ShowHelp { get; private set; }

        private ClientOptions()
        {
            PipeName = "fatbeans.mcp";
            ServerName = ".";
            TimeoutMilliseconds = 5000;
            CompactMcpTools = true;
        }

        internal static ClientOptions Parse(string[] args)
        {
            var options = new ClientOptions();
            if (args == null || args.Length == 0)
            {
                options.ShowHelp = true;
                return options;
            }

            int index = 0;
            while (index < args.Length)
            {
                string arg = args[index];
                if (string.Equals(arg, "--help", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(arg, "-h", StringComparison.OrdinalIgnoreCase))
                {
                    options.ShowHelp = true;
                    return options;
                }

                if (string.Equals(arg, "--pretty", StringComparison.OrdinalIgnoreCase))
                {
                    options.PrettyOutput = true;
                    index++;
                    continue;
                }

                if (string.Equals(arg, "--mcp", StringComparison.OrdinalIgnoreCase))
                {
                    options.RunMcpServer = true;
                    index++;
                    continue;
                }

                if (string.Equals(arg, "--mcp-compact", StringComparison.OrdinalIgnoreCase))
                {
                    options.CompactMcpTools = true;
                    index++;
                    continue;
                }

                if (string.Equals(arg, "--mcp-full", StringComparison.OrdinalIgnoreCase))
                {
                    options.CompactMcpTools = false;
                    index++;
                    continue;
                }

                if (string.Equals(arg, "--pipe", StringComparison.OrdinalIgnoreCase))
                {
                    options.PipeName = ReadOptionValue(args, ref index, "--pipe");
                    continue;
                }

                if (string.Equals(arg, "--server", StringComparison.OrdinalIgnoreCase))
                {
                    options.ServerName = ReadOptionValue(args, ref index, "--server");
                    continue;
                }

                if (string.Equals(arg, "--timeout", StringComparison.OrdinalIgnoreCase))
                {
                    string value = ReadOptionValue(args, ref index, "--timeout");
                    int timeout;
                    if (!int.TryParse(value, out timeout) || timeout <= 0)
                        throw new ArgumentException("--timeout must be a positive integer.");

                    options.TimeoutMilliseconds = timeout;
                    continue;
                }

                if (string.IsNullOrWhiteSpace(options.Method))
                {
                    options.Method = arg;
                    index++;
                    continue;
                }

                if (options.Parameters == null)
                {
                    options.Parameters = ParseParameters(arg);
                    index++;
                    continue;
                }

                throw new ArgumentException("Unexpected argument: " + arg);
            }

            if (!options.RunMcpServer && string.IsNullOrWhiteSpace(options.Method))
                throw new ArgumentException("Pipe method is required.\r\n\r\n" + GetUsage());

            return options;
        }

        internal static string GetUsage()
        {
            return
                "Fatbeans.MCP.Client (.NET 9 CLI)" + Environment.NewLine +
                Environment.NewLine +
                "Usage:" + Environment.NewLine +
                "  Fatbeans.MCP.Client <method> [paramsJson] [--pipe <name>] [--server <name>] [--timeout <ms>] [--pretty]" + Environment.NewLine +
                "  Fatbeans.MCP.Client --mcp [--mcp-full] [--pipe <name>] [--server <name>] [--timeout <ms>]" + Environment.NewLine +
                Environment.NewLine +
                "Built-in methods:" + Environment.NewLine +
                "  system.ping" + Environment.NewLine +
                "  system.version" + Environment.NewLine +
                Environment.NewLine +
                "MCP mode:" + Environment.NewLine +
                "  --mcp          Run as an MCP stdio server. Default mode is compact." + Environment.NewLine +
                "  --mcp-full     Expose the full MCP tool set." + Environment.NewLine +
                Environment.NewLine +
                "Examples:" + Environment.NewLine +
                "  Fatbeans.MCP.Client system.ping" + Environment.NewLine +
                "  Fatbeans.MCP.Client system.version --pretty" + Environment.NewLine +
                "  Fatbeans.MCP.Client demo.echo \"{\"text\":\"hello\"}\" --pipe fatbeans.mcp" + Environment.NewLine +
                "  Fatbeans.MCP.Client --mcp --pipe fatbeans.mcp" + Environment.NewLine +
                "  Fatbeans.MCP.Client --mcp --mcp-full --pipe fatbeans.mcp";
        }

        private static string ReadOptionValue(string[] args, ref int index, string optionName)
        {
            if (index + 1 >= args.Length)
                throw new ArgumentException(optionName + " requires a value.");

            index += 2;
            return args[index - 1];
        }

        private static JObject ParseParameters(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return null;

            try
            {
                return JObject.Parse(value);
            }
            catch (Exception ex)
            {
                throw new ArgumentException("paramsJson must be a valid JSON object. " + ex.Message);
            }
        }
    }
}
