using Newtonsoft.Json;
using System.Collections.Generic;

namespace Fatbeans.MCP.Client.Features.ToolboxFeature
{
    internal static class ToolboxMethodNames
    {
        internal const string TimestampFromUnix = "toolbox.timestamp.from_unix";
        internal const string TimestampToUnix = "toolbox.timestamp.to_unix";
        internal const string TimestampNow = "toolbox.timestamp.now";
        internal const string PasswordGenerate = "toolbox.password.generate";
        internal const string CompressData = "toolbox.compress.compress_data";
        internal const string DecompressData = "toolbox.compress.decompress_data";
        internal const string CompressFile = "toolbox.compress.compress_file";
        internal const string DecompressFile = "toolbox.compress.decompress_file";
        internal const string XorData = "toolbox.xor.xor_data";
        internal const string XorFile = "toolbox.xor.xor_file";
        internal const string SymmetricEncrypt = "toolbox.crypto.symmetric.encrypt";
        internal const string SymmetricDecrypt = "toolbox.crypto.symmetric.decrypt";
        internal const string SymmetricEncryptFile = "toolbox.crypto.symmetric.encrypt_file";
        internal const string SymmetricDecryptFile = "toolbox.crypto.symmetric.decrypt_file";
        internal const string RsaGenerateKeyPair = "toolbox.crypto.rsa.generate_keypair";
        internal const string RsaEncrypt = "toolbox.crypto.rsa.encrypt";
        internal const string RsaDecrypt = "toolbox.crypto.rsa.decrypt";
        internal const string RsaEncryptFile = "toolbox.crypto.rsa.encrypt_file";
        internal const string RsaDecryptFile = "toolbox.crypto.rsa.decrypt_file";
        internal const string RsaKeyFormatConvert = "toolbox.crypto.rsa.key_format_convert";
    }

    public sealed class ToolboxTimestampFromUnixResult
    {
        [JsonProperty("inputTimestamp")] public long InputTimestamp { get; set; }
        [JsonProperty("secondsTimestamp")] public long SecondsTimestamp { get; set; }
        [JsonProperty("millisecondsTimestamp")] public long MillisecondsTimestamp { get; set; }
        [JsonProperty("isMillisecondsInput")] public bool IsMillisecondsInput { get; set; }
        [JsonProperty("utc")] public string UTC { get; set; }
        [JsonProperty("beijing")] public string Beijing { get; set; }
        [JsonProperty("tokyo")] public string Tokyo { get; set; }
        [JsonProperty("newYork")] public string NewYork { get; set; }
        [JsonProperty("london")] public string London { get; set; }
        [JsonProperty("sydney")] public string Sydney { get; set; }
    }

    public sealed class ToolboxTimestampToUnixResult
    {
        [JsonProperty("inputTime")] public string InputTime { get; set; }
        [JsonProperty("inputTimeZone")] public string InputTimeZone { get; set; }
        [JsonProperty("timeZoneId")] public string TimeZoneId { get; set; }
        [JsonProperty("secondsTimestamp")] public long SecondsTimestamp { get; set; }
        [JsonProperty("millisecondsTimestamp")] public long MillisecondsTimestamp { get; set; }
    }

    public sealed class ToolboxTimestampNowResult
    {
        [JsonProperty("secondsTimestamp")] public long SecondsTimestamp { get; set; }
        [JsonProperty("millisecondsTimestamp")] public long MillisecondsTimestamp { get; set; }
        [JsonProperty("utc")] public string UTC { get; set; }
        [JsonProperty("beijing")] public string Beijing { get; set; }
        [JsonProperty("tokyo")] public string Tokyo { get; set; }
        [JsonProperty("newYork")] public string NewYork { get; set; }
        [JsonProperty("london")] public string London { get; set; }
        [JsonProperty("sydney")] public string Sydney { get; set; }
    }

    public sealed class ToolboxPasswordGenerateResult
    {
        [JsonProperty("length")] public int Length { get; set; }
        [JsonProperty("count")] public int Count { get; set; }
        [JsonProperty("includeLetters")] public bool IncludeLetters { get; set; }
        [JsonProperty("includeNumbers")] public bool IncludeNumbers { get; set; }
        [JsonProperty("includeSpecialCharacters")] public bool IncludeSpecialCharacters { get; set; }
        [JsonProperty("passwords")] public List<string> Passwords { get; set; }
    }

    public sealed class ToolboxBinaryDataResult
    {
        [JsonProperty("operation")] public string Operation { get; set; }
        [JsonProperty("algorithm")] public string Algorithm { get; set; }
        [JsonProperty("inputType")] public string InputType { get; set; }
        [JsonProperty("outputByteLength")] public int OutputByteLength { get; set; }
        [JsonProperty("outputHex")] public string OutputHex { get; set; }
        [JsonProperty("outputBase64")] public string OutputBase64 { get; set; }
        [JsonProperty("outputUtf8Text")] public string OutputUtf8Text { get; set; }
        [JsonProperty("outputGb18030Text")] public string OutputGb18030Text { get; set; }
    }

    public sealed class ToolboxFileResult
    {
        [JsonProperty("operation")] public string Operation { get; set; }
        [JsonProperty("algorithm")] public string Algorithm { get; set; }
        [JsonProperty("sourceFilePath")] public string SourceFilePath { get; set; }
        [JsonProperty("outputFilePath")] public string OutputFilePath { get; set; }
        [JsonProperty("sourceByteLength")] public long SourceByteLength { get; set; }
        [JsonProperty("outputByteLength")] public long OutputByteLength { get; set; }
    }

    public sealed class ToolboxRsaKeyPairResult
    {
        [JsonProperty("keySize")] public int KeySize { get; set; }
        [JsonProperty("publicKeyXml")] public string PublicKeyXml { get; set; }
        [JsonProperty("privateKeyXml")] public string PrivateKeyXml { get; set; }
        [JsonProperty("publicKeyPem")] public string PublicKeyPem { get; set; }
        [JsonProperty("privateKeyPem")] public string PrivateKeyPem { get; set; }
        [JsonProperty("publicKeyBase64")] public string PublicKeyBase64 { get; set; }
        [JsonProperty("privateKeyBase64")] public string PrivateKeyBase64 { get; set; }
    }

    public sealed class ToolboxRsaKeyFormatConvertResult
    {
        [JsonProperty("keyKind")] public string KeyKind { get; set; }
        [JsonProperty("sourceFormat")] public string SourceFormat { get; set; }
        [JsonProperty("targetFormat")] public string TargetFormat { get; set; }
        [JsonProperty("convertedKey")] public string ConvertedKey { get; set; }
        [JsonProperty("base64Key")] public string Base64Key { get; set; }
        [JsonProperty("xmlKey")] public string XmlKey { get; set; }
        [JsonProperty("pemKey")] public string PemKey { get; set; }
    }
}
