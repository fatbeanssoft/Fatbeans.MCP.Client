using Fatbeans.MCP.Client.Infrastructure.Pipe;
using Newtonsoft.Json.Linq;

namespace Fatbeans.MCP.Client.Features.ToolboxFeature
{
    public sealed class ToolboxServiceClient
    {
        private readonly PipeInvoker _pipeInvoker;

        internal ToolboxServiceClient(PipeInvoker pipeInvoker)
        {
            _pipeInvoker = pipeInvoker;
        }

        internal TypedPipeResponse<ToolboxTimestampFromUnixResult> TimestampFromUnix(long timestamp)
        {
            JObject parameters = new JObject();
            parameters["timestamp"] = timestamp;
            return _pipeInvoker.InvokeTyped<ToolboxTimestampFromUnixResult>(ToolboxMethodNames.TimestampFromUnix, parameters);
        }

        internal TypedPipeResponse<ToolboxTimestampToUnixResult> TimestampToUnix(string dateTimeText, string timeZone)
        {
            JObject parameters = new JObject();
            if (dateTimeText != null) parameters["dateTimeText"] = dateTimeText;
            if (timeZone != null) parameters["timeZone"] = timeZone;
            return _pipeInvoker.InvokeTyped<ToolboxTimestampToUnixResult>(ToolboxMethodNames.TimestampToUnix, parameters);
        }

        internal TypedPipeResponse<ToolboxTimestampNowResult> TimestampNow()
        {
            return _pipeInvoker.InvokeTyped<ToolboxTimestampNowResult>(ToolboxMethodNames.TimestampNow, null);
        }

        internal TypedPipeResponse<ToolboxPasswordGenerateResult> PasswordGenerate(int length, int count, bool includeLetters, bool includeNumbers, bool includeSpecialCharacters)
        {
            JObject parameters = new JObject();
            parameters["length"] = length;
            parameters["count"] = count;
            parameters["includeLetters"] = includeLetters;
            parameters["includeNumbers"] = includeNumbers;
            parameters["includeSpecialCharacters"] = includeSpecialCharacters;
            return _pipeInvoker.InvokeTyped<ToolboxPasswordGenerateResult>(ToolboxMethodNames.PasswordGenerate, parameters);
        }

        internal TypedPipeResponse<ToolboxBinaryDataResult> CompressData(string algorithm, string inputType, string content)
        {
            return _pipeInvoker.InvokeTyped<ToolboxBinaryDataResult>(ToolboxMethodNames.CompressData, CreateDataParameters(algorithm, inputType, content));
        }

        internal TypedPipeResponse<ToolboxBinaryDataResult> DecompressData(string algorithm, string inputType, string content)
        {
            return _pipeInvoker.InvokeTyped<ToolboxBinaryDataResult>(ToolboxMethodNames.DecompressData, CreateDataParameters(algorithm, inputType, content));
        }

        internal TypedPipeResponse<ToolboxFileResult> CompressFile(string algorithm, string filePath, string outputFilePath)
        {
            return _pipeInvoker.InvokeTyped<ToolboxFileResult>(ToolboxMethodNames.CompressFile, CreateFileParameters(algorithm, filePath, outputFilePath));
        }

        internal TypedPipeResponse<ToolboxFileResult> DecompressFile(string algorithm, string filePath, string outputFilePath)
        {
            return _pipeInvoker.InvokeTyped<ToolboxFileResult>(ToolboxMethodNames.DecompressFile, CreateFileParameters(algorithm, filePath, outputFilePath));
        }

        internal TypedPipeResponse<ToolboxBinaryDataResult> XorData(string inputType, string content, string xorKey, int? startOffset = null)
        {
            JObject parameters = CreateDataParameters(null, inputType, content);
            if (xorKey != null) parameters["xorKey"] = xorKey;
            if (startOffset.HasValue) parameters["startOffset"] = startOffset.Value;
            return _pipeInvoker.InvokeTyped<ToolboxBinaryDataResult>(ToolboxMethodNames.XorData, parameters);
        }

        internal TypedPipeResponse<ToolboxFileResult> XorFile(string filePath, string outputFilePath, string xorKey, int? startOffset = null)
        {
            JObject parameters = CreateFileParameters(null, filePath, outputFilePath);
            if (xorKey != null) parameters["xorKey"] = xorKey;
            if (startOffset.HasValue) parameters["startOffset"] = startOffset.Value;
            return _pipeInvoker.InvokeTyped<ToolboxFileResult>(ToolboxMethodNames.XorFile, parameters);
        }

        internal TypedPipeResponse<ToolboxBinaryDataResult> SymmetricEncrypt(string algorithm, string inputType, string content, string key, string keyType = null, string iv = null, string ivType = null, bool? sameKeyAsIv = null, string cipherMode = null, string paddingMode = null, int? blockSize = null)
        {
            return _pipeInvoker.InvokeTyped<ToolboxBinaryDataResult>(ToolboxMethodNames.SymmetricEncrypt, CreateSymmetricParameters(algorithm, inputType, content, key, keyType, iv, ivType, sameKeyAsIv, cipherMode, paddingMode, blockSize));
        }

        internal TypedPipeResponse<ToolboxBinaryDataResult> SymmetricDecrypt(string algorithm, string inputType, string content, string key, string keyType = null, string iv = null, string ivType = null, bool? sameKeyAsIv = null, string cipherMode = null, string paddingMode = null, int? blockSize = null)
        {
            return _pipeInvoker.InvokeTyped<ToolboxBinaryDataResult>(ToolboxMethodNames.SymmetricDecrypt, CreateSymmetricParameters(algorithm, inputType, content, key, keyType, iv, ivType, sameKeyAsIv, cipherMode, paddingMode, blockSize));
        }

        internal TypedPipeResponse<ToolboxFileResult> SymmetricEncryptFile(string algorithm, string filePath, string outputFilePath, string key, string keyType = null, string iv = null, string ivType = null, bool? sameKeyAsIv = null, string cipherMode = null, string paddingMode = null, int? blockSize = null)
        {
            return _pipeInvoker.InvokeTyped<ToolboxFileResult>(ToolboxMethodNames.SymmetricEncryptFile, CreateSymmetricFileParameters(algorithm, filePath, outputFilePath, key, keyType, iv, ivType, sameKeyAsIv, cipherMode, paddingMode, blockSize));
        }

        internal TypedPipeResponse<ToolboxFileResult> SymmetricDecryptFile(string algorithm, string filePath, string outputFilePath, string key, string keyType = null, string iv = null, string ivType = null, bool? sameKeyAsIv = null, string cipherMode = null, string paddingMode = null, int? blockSize = null)
        {
            return _pipeInvoker.InvokeTyped<ToolboxFileResult>(ToolboxMethodNames.SymmetricDecryptFile, CreateSymmetricFileParameters(algorithm, filePath, outputFilePath, key, keyType, iv, ivType, sameKeyAsIv, cipherMode, paddingMode, blockSize));
        }

        internal TypedPipeResponse<ToolboxRsaKeyPairResult> RsaGenerateKeyPair(int keySize)
        {
            JObject parameters = new JObject();
            parameters["keySize"] = keySize;
            return _pipeInvoker.InvokeTyped<ToolboxRsaKeyPairResult>(ToolboxMethodNames.RsaGenerateKeyPair, parameters);
        }

        internal TypedPipeResponse<ToolboxBinaryDataResult> RsaEncrypt(string inputType, string content, string publicKey, string keyFormat = null)
        {
            JObject parameters = CreateDataParameters(null, inputType, content);
            if (publicKey != null) parameters["publicKey"] = publicKey;
            if (keyFormat != null) parameters["keyFormat"] = keyFormat;
            return _pipeInvoker.InvokeTyped<ToolboxBinaryDataResult>(ToolboxMethodNames.RsaEncrypt, parameters);
        }

        internal TypedPipeResponse<ToolboxBinaryDataResult> RsaDecrypt(string inputType, string content, string privateKey, string keyFormat = null)
        {
            JObject parameters = CreateDataParameters(null, inputType, content);
            if (privateKey != null) parameters["privateKey"] = privateKey;
            if (keyFormat != null) parameters["keyFormat"] = keyFormat;
            return _pipeInvoker.InvokeTyped<ToolboxBinaryDataResult>(ToolboxMethodNames.RsaDecrypt, parameters);
        }

        internal TypedPipeResponse<ToolboxFileResult> RsaEncryptFile(string filePath, string outputFilePath, string publicKey, string keyFormat = null)
        {
            JObject parameters = CreateFileParameters(null, filePath, outputFilePath);
            if (publicKey != null) parameters["publicKey"] = publicKey;
            if (keyFormat != null) parameters["keyFormat"] = keyFormat;
            return _pipeInvoker.InvokeTyped<ToolboxFileResult>(ToolboxMethodNames.RsaEncryptFile, parameters);
        }

        internal TypedPipeResponse<ToolboxFileResult> RsaDecryptFile(string filePath, string outputFilePath, string privateKey, string keyFormat = null)
        {
            JObject parameters = CreateFileParameters(null, filePath, outputFilePath);
            if (privateKey != null) parameters["privateKey"] = privateKey;
            if (keyFormat != null) parameters["keyFormat"] = keyFormat;
            return _pipeInvoker.InvokeTyped<ToolboxFileResult>(ToolboxMethodNames.RsaDecryptFile, parameters);
        }

        internal TypedPipeResponse<ToolboxRsaKeyFormatConvertResult> RsaKeyFormatConvert(string keyContent, string keyKind, string sourceFormat, string targetFormat)
        {
            JObject parameters = new JObject();
            if (keyContent != null) parameters["keyContent"] = keyContent;
            if (keyKind != null) parameters["keyKind"] = keyKind;
            if (sourceFormat != null) parameters["sourceFormat"] = sourceFormat;
            if (targetFormat != null) parameters["targetFormat"] = targetFormat;
            return _pipeInvoker.InvokeTyped<ToolboxRsaKeyFormatConvertResult>(ToolboxMethodNames.RsaKeyFormatConvert, parameters);
        }

        private static JObject CreateDataParameters(string algorithm, string inputType, string content)
        {
            JObject parameters = new JObject();
            if (algorithm != null) parameters["algorithm"] = algorithm;
            if (inputType != null) parameters["inputType"] = inputType;
            if (content != null) parameters["content"] = content;
            return parameters;
        }

        private static JObject CreateFileParameters(string algorithm, string filePath, string outputFilePath)
        {
            JObject parameters = new JObject();
            if (algorithm != null) parameters["algorithm"] = algorithm;
            if (filePath != null) parameters["filePath"] = filePath;
            if (outputFilePath != null) parameters["outputFilePath"] = outputFilePath;
            return parameters;
        }

        private static JObject CreateSymmetricParameters(string algorithm, string inputType, string content, string key, string keyType, string iv, string ivType, bool? sameKeyAsIv, string cipherMode, string paddingMode, int? blockSize)
        {
            JObject parameters = CreateDataParameters(algorithm, inputType, content);
            if (key != null) parameters["key"] = key;
            if (keyType != null) parameters["keyType"] = keyType;
            if (iv != null) parameters["iv"] = iv;
            if (ivType != null) parameters["ivType"] = ivType;
            if (sameKeyAsIv.HasValue) parameters["sameKeyAsIv"] = sameKeyAsIv.Value;
            if (cipherMode != null) parameters["cipherMode"] = cipherMode;
            if (paddingMode != null) parameters["paddingMode"] = paddingMode;
            if (blockSize.HasValue) parameters["blockSize"] = blockSize.Value;
            return parameters;
        }

        private static JObject CreateSymmetricFileParameters(string algorithm, string filePath, string outputFilePath, string key, string keyType, string iv, string ivType, bool? sameKeyAsIv, string cipherMode, string paddingMode, int? blockSize)
        {
            JObject parameters = CreateFileParameters(algorithm, filePath, outputFilePath);
            if (key != null) parameters["key"] = key;
            if (keyType != null) parameters["keyType"] = keyType;
            if (iv != null) parameters["iv"] = iv;
            if (ivType != null) parameters["ivType"] = ivType;
            if (sameKeyAsIv.HasValue) parameters["sameKeyAsIv"] = sameKeyAsIv.Value;
            if (cipherMode != null) parameters["cipherMode"] = cipherMode;
            if (paddingMode != null) parameters["paddingMode"] = paddingMode;
            if (blockSize.HasValue) parameters["blockSize"] = blockSize.Value;
            return parameters;
        }
    }
}
