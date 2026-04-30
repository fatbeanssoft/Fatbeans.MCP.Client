using Fatbeans.MCP.Client.Configuration;
using Fatbeans.MCP.Client.Features.Mcp;
using Fatbeans.MCP.Client.Infrastructure.Pipe;
using ModelContextProtocol.Server;
using System.ComponentModel;

namespace Fatbeans.MCP.Client.Features.ToolboxFeature
{
    [McpServerToolType]
    public sealed class ToolboxMcpTools
    {
        private readonly McpOptions _options;

        public ToolboxMcpTools(McpOptions options)
        {
            _options = options;
        }

        [McpServerTool, Description(McpMethodDescriptions.ToolboxTimestampFromUnix)]
        public object ToolboxTimestampFromUnix(
            [Description("必填，10 位秒级或 13 位毫秒级 Unix 时间戳。必须是有效整数。")]
            long timestamp)
        {
            using (PipeInvoker invoker = CreateInvoker())
            {
                return new ToolboxServiceClient(invoker).TimestampFromUnix(timestamp);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.ToolboxTimestampToUnix)]
        public object ToolboxTimestampToUnix(
            [Description("必填，时间字符串，格式为 yyyy-MM-dd HH:mm:ss 或 yyyy-MM-dd HH:mm:ss.fff。")]
            string dateTimeText,
            [Description("必填，时区名称，例如 UTC、Beijing、Tokyo、NewYork、London、Sydney。用于决定 dateTimeText 的解析时区。")]
            string timeZone)
        {
            using (PipeInvoker invoker = CreateInvoker())
            {
                return new ToolboxServiceClient(invoker).TimestampToUnix(dateTimeText, timeZone);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.ToolboxTimestampNow)]
        public object ToolboxTimestampNow()
        {
            using (PipeInvoker invoker = CreateInvoker())
            {
                return new ToolboxServiceClient(invoker).TimestampNow();
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.ToolboxPasswordGenerate)]
        public object ToolboxPasswordGenerate(
            [Description("必填，每个密码的长度。应为正整数。")]
            int length,
            [Description("必填，生成数量。应为正整数。")]
            int count,
            [Description("可选，是否包含字母。true 表示密码字符集中包含字母。")]
            bool includeLetters = true,
            [Description("可选，是否包含数字。true 表示密码字符集中包含数字。")]
            bool includeNumbers = true,
            [Description("可选，是否包含特殊字符。true 表示密码字符集中包含特殊符号。")]
            bool includeSpecialCharacters = false)
        {
            using (PipeInvoker invoker = CreateInvoker())
            {
                return new ToolboxServiceClient(invoker).PasswordGenerate(length, count, includeLetters, includeNumbers, includeSpecialCharacters);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.ToolboxCompressData)]
        public object ToolboxCompressData(
            [Description("必填，压缩算法，例如 ZIP、GZIP、LZ4、LZMA7Zip、Deflate、BZip2。应与服务端支持的算法名称一致。")]
            string algorithm,
            [Description("必填，输入类型，支持 Hex 或 Base64。决定 content 的解释方式。")]
            string inputType,
            [Description("必填，要压缩的输入内容。必须与 inputType 格式匹配。")]
            string content)
        {
            using (PipeInvoker invoker = CreateInvoker())
            {
                return new ToolboxServiceClient(invoker).CompressData(algorithm, inputType, content);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.ToolboxDecompressData)]
        public object ToolboxDecompressData(
            [Description("必填，压缩算法，例如 ZIP、GZIP、LZ4、LZMA7Zip、Deflate、BZip2。必须与原压缩算法一致。")]
            string algorithm,
            [Description("必填，输入类型，支持 Hex 或 Base64。决定 content 的解释方式。")]
            string inputType,
            [Description("必填，要解压的输入内容。必须与 inputType 格式匹配，且应为已压缩内容。")]
            string content)
        {
            using (PipeInvoker invoker = CreateInvoker())
            {
                return new ToolboxServiceClient(invoker).DecompressData(algorithm, inputType, content);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.ToolboxCompressFile)]
        public object ToolboxCompressFile(
            [Description("必填，压缩算法，例如 ZIP、GZIP、LZ4、LZMA7Zip、Deflate、BZip2。")]
            string algorithm,
            [Description("必填，源文件完整路径。必须指向存在的文件。")]
            string filePath,
            [Description("必填，输出文件完整路径。通常会创建或覆盖该文件。")]
            string outputFilePath)
        {
            using (PipeInvoker invoker = CreateInvoker())
            {
                return new ToolboxServiceClient(invoker).CompressFile(algorithm, filePath, outputFilePath);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.ToolboxDecompressFile)]
        public object ToolboxDecompressFile(
            [Description("必填，压缩算法，例如 ZIP、GZIP、LZ4、LZMA7Zip、Deflate、BZip2。必须与原压缩算法一致。")]
            string algorithm,
            [Description("必填，源文件完整路径。必须指向存在的压缩文件。")]
            string filePath,
            [Description("必填，输出文件完整路径。通常会创建或覆盖该文件。")]
            string outputFilePath)
        {
            using (PipeInvoker invoker = CreateInvoker())
            {
                return new ToolboxServiceClient(invoker).DecompressFile(algorithm, filePath, outputFilePath);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.ToolboxXorData)]
        public object ToolboxXorData(
            [Description("必填，输入类型，支持 Hex 或 Base64。决定 content 的解释方式。")]
            string inputType,
            [Description("必填，要异或的输入内容。必须与 inputType 格式匹配。")]
            string content,
            [Description("必填，XOR 密钥，HEX 字符串。必须是合法十六进制内容。")]
            string xorKey,
            [Description("可选，开始异或的偏移位置。用于跳过前面的字节后再开始处理。")]
            int? startOffset = null)
        {
            using (PipeInvoker invoker = CreateInvoker())
            {
                return new ToolboxServiceClient(invoker).XorData(inputType, content, xorKey, startOffset);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.ToolboxXorFile)]
        public object ToolboxXorFile(
            [Description("必填，源文件完整路径。必须指向存在的文件。")]
            string filePath,
            [Description("必填，输出文件完整路径。通常会创建或覆盖该文件。")]
            string outputFilePath,
            [Description("必填，XOR 密钥，HEX 字符串。必须是合法十六进制内容。")]
            string xorKey,
            [Description("可选，开始异或的偏移位置。用于从指定字节偏移后开始处理文件内容。")]
            int? startOffset = null)
        {
            using (PipeInvoker invoker = CreateInvoker())
            {
                return new ToolboxServiceClient(invoker).XorFile(filePath, outputFilePath, xorKey, startOffset);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.ToolboxSymmetricEncrypt)]
        public object ToolboxSymmetricEncrypt(
            [Description("必填，算法，例如 AES、DES、3DES、RC4、Blowfish、ChaCha20。")]
            string algorithm,
            [Description("必填，输入类型，支持 Hex、Base64、UTF8、GB18030。决定 content 的解析方式。")]
            string inputType,
            [Description("必填，要加密的输入内容。必须与 inputType 格式匹配。")]
            string content,
            [Description("必填，密钥内容。其解释方式由 keyType 决定。")]
            string key,
            [Description("可选，密钥类型，支持 Hex 或 UTF8。默认通常按 Hex 解释。")]
            string keyType = null,
            [Description("可选，IV 内容。仅在算法或模式需要 IV 时有意义。")]
            string iv = null,
            [Description("可选，IV 类型，支持 Hex 或 UTF8。默认通常按 Hex 解释。")]
            string ivType = null,
            [Description("可选，是否使用密钥内容作为 IV。true 时通常可省略单独的 iv。")]
            bool? sameKeyAsIv = null,
            [Description("可选，分组模式，例如 CBC、ECB。需与算法和 IV 配置匹配。")]
            string cipherMode = null,
            [Description("可选，填充模式，例如 PKCS7、None。")]
            string paddingMode = null,
            [Description("可选，分组大小。仅在算法支持自定义 block size 时有意义。")]
            int? blockSize = null)
        {
            using (PipeInvoker invoker = CreateInvoker())
            {
                return new ToolboxServiceClient(invoker).SymmetricEncrypt(algorithm, inputType, content, key, keyType, iv, ivType, sameKeyAsIv, cipherMode, paddingMode, blockSize);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.ToolboxSymmetricDecrypt)]
        public object ToolboxSymmetricDecrypt(
            [Description("必填，算法，例如 AES、DES、3DES、RC4、Blowfish、ChaCha20。必须与加密时一致。")]
            string algorithm,
            [Description("必填，输入类型，支持 Hex、Base64。决定密文 content 的解释方式。")]
            string inputType,
            [Description("必填，要解密的输入内容。必须与 inputType 格式匹配。")]
            string content,
            [Description("必填，密钥内容。其解释方式由 keyType 决定。")]
            string key,
            [Description("可选，密钥类型，支持 Hex 或 UTF8。默认通常按 Hex 解释。")]
            string keyType = null,
            [Description("可选，IV 内容。仅在算法或模式需要 IV 时有意义。")]
            string iv = null,
            [Description("可选，IV 类型，支持 Hex 或 UTF8。默认通常按 Hex 解释。")]
            string ivType = null,
            [Description("可选，是否使用密钥内容作为 IV。true 时通常可省略单独的 iv。")]
            bool? sameKeyAsIv = null,
            [Description("可选，分组模式，例如 CBC、ECB。必须与加密时一致。")]
            string cipherMode = null,
            [Description("可选，填充模式，例如 PKCS7、None。必须与加密时一致。")]
            string paddingMode = null,
            [Description("可选，分组大小。仅在算法支持自定义 block size 时有意义。")]
            int? blockSize = null)
        {
            using (PipeInvoker invoker = CreateInvoker())
            {
                return new ToolboxServiceClient(invoker).SymmetricDecrypt(algorithm, inputType, content, key, keyType, iv, ivType, sameKeyAsIv, cipherMode, paddingMode, blockSize);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.ToolboxSymmetricEncryptFile)]
        public object ToolboxSymmetricEncryptFile(
            [Description("必填，算法，例如 AES、DES、3DES、RC4、Blowfish、ChaCha20。")]
            string algorithm,
            [Description("必填，源文件完整路径。必须指向存在的文件。")]
            string filePath,
            [Description("必填，输出文件完整路径。通常会创建或覆盖该文件。")]
            string outputFilePath,
            [Description("必填，密钥内容。其解释方式由 keyType 决定。")]
            string key,
            [Description("可选，密钥类型，支持 Hex 或 UTF8。默认通常按 Hex 解释。")]
            string keyType = null,
            [Description("可选，IV 内容。仅在算法或模式需要 IV 时有意义。")]
            string iv = null,
            [Description("可选，IV 类型，支持 Hex 或 UTF8。默认通常按 Hex 解释。")]
            string ivType = null,
            [Description("可选，是否使用密钥内容作为 IV。true 时通常可省略单独的 iv。")]
            bool? sameKeyAsIv = null,
            [Description("可选，分组模式，例如 CBC、ECB。需与算法和 IV 配置匹配。")]
            string cipherMode = null,
            [Description("可选，填充模式，例如 PKCS7、None。")]
            string paddingMode = null,
            [Description("可选，分组大小。仅在算法支持自定义 block size 时有意义。")]
            int? blockSize = null)
        {
            using (PipeInvoker invoker = CreateInvoker())
            {
                return new ToolboxServiceClient(invoker).SymmetricEncryptFile(algorithm, filePath, outputFilePath, key, keyType, iv, ivType, sameKeyAsIv, cipherMode, paddingMode, blockSize);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.ToolboxSymmetricDecryptFile)]
        public object ToolboxSymmetricDecryptFile(
            [Description("必填，算法，例如 AES、DES、3DES、RC4、Blowfish、ChaCha20。必须与加密时一致。")]
            string algorithm,
            [Description("必填，源文件完整路径。必须指向存在的密文文件。")]
            string filePath,
            [Description("必填，输出文件完整路径。通常会创建或覆盖该文件。")]
            string outputFilePath,
            [Description("必填，密钥内容。其解释方式由 keyType 决定。")]
            string key,
            [Description("可选，密钥类型，支持 Hex 或 UTF8。默认通常按 Hex 解释。")]
            string keyType = null,
            [Description("可选，IV 内容。仅在算法或模式需要 IV 时有意义。")]
            string iv = null,
            [Description("可选，IV 类型，支持 Hex 或 UTF8。默认通常按 Hex 解释。")]
            string ivType = null,
            [Description("可选，是否使用密钥内容作为 IV。true 时通常可省略单独的 iv。")]
            bool? sameKeyAsIv = null,
            [Description("可选，分组模式，例如 CBC、ECB。必须与加密时一致。")]
            string cipherMode = null,
            [Description("可选，填充模式，例如 PKCS7、None。必须与加密时一致。")]
            string paddingMode = null,
            [Description("可选，分组大小。仅在算法支持自定义 block size 时有意义。")]
            int? blockSize = null)
        {
            using (PipeInvoker invoker = CreateInvoker())
            {
                return new ToolboxServiceClient(invoker).SymmetricDecryptFile(algorithm, filePath, outputFilePath, key, keyType, iv, ivType, sameKeyAsIv, cipherMode, paddingMode, blockSize);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.ToolboxRsaGenerateKeyPair)]
        public object ToolboxRsaGenerateKeyPair(
            [Description("可选，密钥长度，只支持 1024 或 2048，默认通常为 2048。")]
            int keySize = 2048)
        {
            using (PipeInvoker invoker = CreateInvoker())
            {
                return new ToolboxServiceClient(invoker).RsaGenerateKeyPair(keySize);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.ToolboxRsaEncrypt)]
        public object ToolboxRsaEncrypt(
            [Description("必填，输入类型，支持 Hex、Base64、GB18030、UTF8。决定 content 的解析方式。")]
            string inputType,
            [Description("必填，要加密的输入内容。必须与 inputType 格式匹配。")]
            string content,
            [Description("必填，公钥内容。必须与 keyFormat 指定的格式匹配。")]
            string publicKey,
            [Description("可选，公钥格式，支持 XML、PEM、Base64。默认通常按 XML 解释。")]
            string keyFormat = null)
        {
            using (PipeInvoker invoker = CreateInvoker())
            {
                return new ToolboxServiceClient(invoker).RsaEncrypt(inputType, content, publicKey, keyFormat);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.ToolboxRsaDecrypt)]
        public object ToolboxRsaDecrypt(
            [Description("必填，输入类型，支持 Hex 或 Base64。决定密文 content 的解析方式。")]
            string inputType,
            [Description("必填，要解密的输入内容。必须与 inputType 格式匹配。")]
            string content,
            [Description("必填，私钥内容。必须与 keyFormat 指定的格式匹配。")]
            string privateKey,
            [Description("可选，私钥格式，支持 XML、PEM、Base64。默认通常按 XML 解释。")]
            string keyFormat = null)
        {
            using (PipeInvoker invoker = CreateInvoker())
            {
                return new ToolboxServiceClient(invoker).RsaDecrypt(inputType, content, privateKey, keyFormat);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.ToolboxRsaEncryptFile)]
        public object ToolboxRsaEncryptFile(
            [Description("必填，源文件完整路径。必须指向存在的文件。")]
            string filePath,
            [Description("必填，输出文件完整路径。通常会创建或覆盖该文件。")]
            string outputFilePath,
            [Description("必填，公钥内容。必须与 keyFormat 指定的格式匹配。")]
            string publicKey,
            [Description("可选，公钥格式，支持 XML、PEM、Base64。默认通常按 XML 解释。")]
            string keyFormat = null)
        {
            using (PipeInvoker invoker = CreateInvoker())
            {
                return new ToolboxServiceClient(invoker).RsaEncryptFile(filePath, outputFilePath, publicKey, keyFormat);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.ToolboxRsaDecryptFile)]
        public object ToolboxRsaDecryptFile(
            [Description("必填，源文件完整路径。必须指向存在的密文文件。")]
            string filePath,
            [Description("必填，输出文件完整路径。通常会创建或覆盖该文件。")]
            string outputFilePath,
            [Description("必填，私钥内容。必须与 keyFormat 指定的格式匹配。")]
            string privateKey,
            [Description("可选，私钥格式，支持 XML、PEM、Base64。默认通常按 XML 解释。")]
            string keyFormat = null)
        {
            using (PipeInvoker invoker = CreateInvoker())
            {
                return new ToolboxServiceClient(invoker).RsaDecryptFile(filePath, outputFilePath, privateKey, keyFormat);
            }
        }

        [McpServerTool, Description(McpMethodDescriptions.ToolboxRsaKeyFormatConvert)]
        public object ToolboxRsaKeyFormatConvert(
            [Description("必填，密钥内容。必须与 sourceFormat 指定的格式匹配。")]
            string keyContent,
            [Description("必填，密钥类型，支持 Public 或 Private。决定按公钥还是私钥解析。")]
            string keyKind,
            [Description("必填，源格式，支持 XML、PEM、Base64。表示 keyContent 当前使用的格式。")]
            string sourceFormat,
            [Description("必填，目标格式，支持 XML、PEM、Base64。表示希望转换成的格式。")]
            string targetFormat)
        {
            using (PipeInvoker invoker = CreateInvoker())
            {
                return new ToolboxServiceClient(invoker).RsaKeyFormatConvert(keyContent, keyKind, sourceFormat, targetFormat);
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
