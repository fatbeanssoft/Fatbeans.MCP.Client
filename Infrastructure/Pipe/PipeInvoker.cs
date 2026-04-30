using Fatbeans.MCP.Pipe;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;

namespace Fatbeans.MCP.Client.Infrastructure.Pipe
{
    internal sealed class PipeInvoker : IDisposable
    {
        private readonly PipeClient _client;

        internal PipeInvoker(string pipeName, string serverName)
        {
            _client = new PipeClient(pipeName, serverName);
        }

        internal void Connect(int timeoutMilliseconds)
        {
            _client.Connect(timeoutMilliseconds);
        }

        internal PipeResponse Invoke(string method, JObject parameters)
        {
            PipeRequest request = PipeRequest.Create(method, parameters);
            return _client.SendRequest(request);
        }

        internal TypedPipeResponse<T> InvokeTyped<T>(string method, JObject parameters) where T : class
        {
            PipeResponse response = Invoke(method, parameters);
            return TypedPipeResponse<T>.From(response);
        }

        public void Dispose()
        {
            _client.Dispose();
        }
    }

    internal sealed class TypedPipeResponse<T> where T : class
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("version")]
        public int Version { get; set; }

        [JsonProperty("success")]
        public bool Success { get; set; }

        [JsonProperty("errorCode")]
        public int ErrorCode { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("result")]
        public T Result { get; set; }

        internal static TypedPipeResponse<T> From(PipeResponse response)
        {
            if (response == null)
                return null;

            T result = null;
            if (response.Result != null)
                result = response.Result.ToObject<T>(JsonSerializer.CreateDefault());

            return new TypedPipeResponse<T>()
            {
                Id = response.Id,
                Type = response.Type,
                Version = response.Version,
                Success = response.Success,
                ErrorCode = response.ErrorCode,
                Message = response.Message,
                Result = result
            };
        }
    }
}
