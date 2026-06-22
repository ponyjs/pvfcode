using System.Globalization;
using System.Text;
using PvfCode.Models.Pvf;
using PvfCode.Services;

namespace PvfCode.Services.PvfNkpi
{
    internal static class NewNkpiScriptCodec
    {
        public static byte[] DecodeToLegacyScript(byte[] newData, NewNkpiStringPool stringPool)
        {
            if (newData == null || newData.Length == 0)
                return new byte[] { 0xB0, 0xD0 };

            using var stream = new MemoryStream(newData.Length + 2);
            stream.WriteByte(0xB0);
            stream.WriteByte(0xD0);
            var count = newData.Length / 5;
            for (var i = 0; i < count; i++)
            {
                var offset = i * 5;
                var type = newData[offset];
                var value = BitConverter.ToInt32(newData, offset + 1);
                switch (type)
                {
                    case 0:
                        WriteItem(stream, 2, value);
                        break;
                    case 2:
                        WriteItem(stream, 4, value);
                        break;
                    case 3:
                        WriteItem(stream, 5, stringPool.GetOldIdByMagic(value));
                        break;
                    case 5:
                        WriteItem(stream, 6, stringPool.GetOldIdByMagic(value));
                        break;
                    case 6:
                        WriteItem(stream, 7, stringPool.GetOldIdByMagic(value));
                        break;
                    case 7:
                        WriteItem(stream, 8, stringPool.GetOldIdByMagic(value));
                        break;
                    default:
                        WriteItem(stream, 3, unchecked((type << 24) | (value & 0x00FFFFFF)));
                        break;
                }
            }
            return stream.ToArray();
        }

        public static byte[] EncodeFromLegacyScript(byte[] legacyData, int dataLen, NewNkpiStringPool stringPool, Func<int, string> resolveOldString)
        {
            if (legacyData == null || dataLen <= 2)
                return Array.Empty<byte>();

            using var stream = new MemoryStream(Math.Max(0, dataLen - 2));
            var start = HasLegacyHeader(legacyData, dataLen) ? 2 : 0;
            for (var index = start; index + 4 < dataLen; index += 5)
            {
                var type = legacyData[index];
                var value = BitConverter.ToInt32(legacyData, index + 1);
                switch (type)
                {
                    case 2:
                        WriteItem(stream, 0, value);
                        break;
                    case 4:
                        WriteItem(stream, 2, value);
                        break;
                    case 5:
                        WriteItem(stream, 3, stringPool.GetMagicByOldId(value, resolveOldString));
                        break;
                    case 6:
                        WriteItem(stream, 5, stringPool.GetMagicByOldId(value, resolveOldString));
                        break;
                    case 7:
                        WriteItem(stream, 6, stringPool.GetMagicByOldId(value, resolveOldString));
                        break;
                    case 8:
                        WriteItem(stream, 7, stringPool.GetMagicByOldId(value, resolveOldString));
                        break;
                    case 10:
                        WriteItem(stream, 6, stringPool.GetMagicByOldId(value, resolveOldString));
                        break;
                    case 9:
                        break;
                    case 3:
                        var newType = (byte)((value >> 24) & 0xFF);
                        var newValue = value & 0x00FFFFFF;
                        if (newType == 5 || newType == 7)
                            WriteItem(stream, newType, newValue);
                        break;
                }
            }
            return stream.ToArray();
        }

        public static string DecompileNewScript(byte[] newData, NewNkpiStringPool stringPool)
        {
            var main = new StringBuilder("#PVF_File\r\n");
            if (newData == null || newData.Length == 0)
                return main.ToString();

            var hasLineData = false;
            var count = newData.Length / 5;
            for (var i = 0; i < count; i++)
            {
                var offset = i * 5;
                var type = newData[offset];
                var value = BitConverter.ToInt32(newData, offset + 1);
                switch (type)
                {
                    case 0:
                        AppendInline(main, value.ToString(CultureInfo.InvariantCulture), ref hasLineData);
                        break;
                    case 2:
                        var floatText = DataHelper.FormatFloat(BitConverter.ToSingle(newData, offset + 1));
                        AppendInline(main, floatText, ref hasLineData);
                        break;
                    case 3:
                        AppendSection(main, stringPool.Resolve(value), ref hasLineData);
                        break;
                    case 5:
                        AppendInline(main, FormatSymbolText(5, stringPool.Resolve(value)), ref hasLineData);
                        break;
                    case 6:
                        AppendLineToken(main, "`" + EscapeBacktick(stringPool.Resolve(value)) + "`", ref hasLineData);
                        break;
                    case 7:
                        AppendInline(main, FormatSymbolText(7, stringPool.Resolve(value)), ref hasLineData);
                        break;
                    default:
                        AppendInline(main, "{new:" + type.ToString(CultureInfo.InvariantCulture) + "=" + value.ToString(CultureInfo.InvariantCulture) + "}", ref hasLineData);
                        break;
                }
            }

            if (hasLineData)
                main.AppendLine();
            return main.ToString();
        }

        public static byte[] CompileToNewScript(string scriptText, NewNkpiStringPool stringPool)
        {
            using var stream = new MemoryStream();
            foreach (var token in Tokenize(scriptText))
            {
                if (token.IsString)
                {
                    WriteItem(stream, 6, stringPool.GetOrAddMagic(token.Text));
                    continue;
                }

                var text = token.Text.Trim();
                if (text.Length == 0 || IsHeader(text))
                    continue;

                if (TryCompileMarker(text, stringPool, stream))
                    continue;

                if (text[0] == '[' && text[text.Length - 1] == ']')
                {
                    WriteItem(stream, 3, stringPool.GetOrAddMagic(text));
                    continue;
                }

                if (TryParseInt(text, out var intValue))
                {
                    WriteItem(stream, 0, intValue);
                    continue;
                }

                if (LooksLikeFloat(text) && TryParseFloat(text, out var floatValue))
                {
                    WriteItem(stream, 2, BitConverter.ToInt32(BitConverter.GetBytes(floatValue), 0));
                    continue;
                }

                if (IsSeparatorSymbol(text))
                {
                    WriteItem(stream, 7, stringPool.GetOrAddMagic(text));
                    continue;
                }

                if (IsCommandSymbol(text) || IsSafeBareSymbol(text))
                {
                    WriteItem(stream, 5, stringPool.GetOrAddMagic(text));
                    continue;
                }

                throw new FormatException("无法识别新版脚本 token：" + text);
            }

            return stream.ToArray();
        }

        public static string DecompileLegacyView(PvfGroup group, PvfFile file, bool useCompatibleDecompiler)
        {
            if (file.FileType == PvfFileType.lst)
            {
                switch (file.FileName)
                {
                    case "n_quest/epicquest.lst":
                    case "n_quest/trainingquest.lst":
                    case "n_quest/dailyrandomquest.lst":
                        return useCompatibleDecompiler
                            ? new ScriptFileCompilerOl(group).Decompile(file)
                            : new PvfCode.Services.PvfParsingNew.ScriptFileParserNew(file, group).PraseText();

                    default:
                        return new ScriptFileCompilerOl(group).Decompile(file);
                }
            }

            return useCompatibleDecompiler
                ? new ScriptFileCompilerOl(group).Decompile(file)
                : new PvfCode.Services.PvfParsingNew.ScriptFileParserNew(file, group).PraseText();
        }

        private static IEnumerable<TextToken> Tokenize(string text)
        {
            if (string.IsNullOrEmpty(text))
                yield break;

            var index = 0;
            while (index < text.Length)
            {
                while (index < text.Length && char.IsWhiteSpace(text[index]))
                    index++;
                if (index >= text.Length)
                    yield break;

                if (text[index] == '/' && index + 1 < text.Length && text[index + 1] == '/')
                {
                    while (index < text.Length && text[index] != '\r' && text[index] != '\n')
                        index++;
                    continue;
                }

                if (text[index] == '`')
                {
                    yield return new TextToken(ReadQuotedString(text, ref index), true);
                    continue;
                }

                if (text[index] == '[')
                {
                    yield return new TextToken(ReadUntil(text, ref index, ']'), false);
                    continue;
                }

                if (text[index] == '{')
                {
                    yield return new TextToken(ReadMarker(text, ref index), false);
                    continue;
                }

                var start = index;
                while (index < text.Length && !char.IsWhiteSpace(text[index]))
                    index++;
                yield return new TextToken(text.Substring(start, index - start), false);
            }
        }

        private static string ReadQuotedString(string text, ref int index)
        {
            var builder = new StringBuilder();
            index++;
            while (index < text.Length)
            {
                var current = text[index];
                if (current == '`')
                {
                    if (index + 1 < text.Length && text[index + 1] == '`')
                    {
                        builder.Append('`');
                        index += 2;
                        continue;
                    }

                    index++;
                    break;
                }

                builder.Append(current);
                index++;
            }

            return builder.ToString();
        }

        private static string ReadUntil(string text, ref int index, char endChar)
        {
            var start = index;
            while (index < text.Length && text[index] != endChar)
                index++;
            if (index < text.Length)
                index++;
            return text.Substring(start, index - start);
        }

        private static string ReadMarker(string text, ref int index)
        {
            var start = index;
            var inString = false;
            index++;
            while (index < text.Length)
            {
                var current = text[index];
                if (current == '`')
                {
                    if (inString && index + 1 < text.Length && text[index + 1] == '`')
                    {
                        index += 2;
                        continue;
                    }

                    inString = !inString;
                    index++;
                    continue;
                }

                if (!inString && current == '}')
                {
                    index++;
                    break;
                }

                index++;
            }

            return text.Substring(start, index - start);
        }

        private static bool TryCompileMarker(string text, NewNkpiStringPool stringPool, Stream stream)
        {
            if (text.Length < 4 || text[0] != '{' || text[text.Length - 1] != '}')
                return false;

            var body = text.Substring(1, text.Length - 2);
            var equalIndex = body.IndexOf('=');
            if (equalIndex <= 0)
                return false;

            var typeText = body.Substring(0, equalIndex);
            var valueText = body.Substring(equalIndex + 1);
            if (typeText.StartsWith("new:", StringComparison.OrdinalIgnoreCase))
            {
                if (!byte.TryParse(typeText.Substring(4), NumberStyles.Integer, CultureInfo.InvariantCulture, out var newType))
                    return false;

                WriteItem(stream, newType, ParseNewMarkerValue(valueText, stringPool));
                return true;
            }

            if (!byte.TryParse(typeText, NumberStyles.Integer, CultureInfo.InvariantCulture, out var legacyType))
                return false;

            switch (legacyType)
            {
                case 2:
                    if (TryParseInt(valueText, out var intValue))
                        WriteItem(stream, 0, intValue);
                    return true;
                case 3:
                    if (TryParseInt(valueText, out var rawValue))
                    {
                        var newType = (byte)((rawValue >> 24) & 0xFF);
                        var newValue = rawValue & 0x00FFFFFF;
                        if (newType == 5 || newType == 7)
                            WriteItem(stream, newType, newValue);
                    }
                    return true;
                case 5:
                    WriteItem(stream, 3, ParseStringMarkerValue(valueText, stringPool));
                    return true;
                case 6:
                    WriteItem(stream, 5, ParseStringMarkerValue(valueText, stringPool));
                    return true;
                case 7:
                    WriteItem(stream, 6, ParseStringMarkerValue(valueText, stringPool));
                    return true;
                case 8:
                    WriteItem(stream, 7, ParseStringMarkerValue(valueText, stringPool));
                    return true;
                default:
                    return false;
            }
        }

        private static int ParseNewMarkerValue(string valueText, NewNkpiStringPool stringPool)
        {
            if (TryParseInt(valueText, out var rawValue))
                return rawValue;
            return ParseStringMarkerValue(valueText, stringPool);
        }

        private static int ParseStringMarkerValue(string valueText, NewNkpiStringPool stringPool)
        {
            if (valueText.Length >= 2 && valueText[0] == '`' && valueText[valueText.Length - 1] == '`')
                valueText = valueText.Substring(1, valueText.Length - 2).Replace("``", "`");
            return stringPool.GetOrAddMagic(valueText);
        }

        private static string FormatSymbolText(int type, string text)
        {
            if (type == 7 && IsSeparatorSymbol(text))
                return text;
            if (type == 5 && (IsCommandSymbol(text) || IsSafeBareSymbol(text)))
                return text;
            return "{new:" + type.ToString(CultureInfo.InvariantCulture) + "=`" + EscapeBacktick(text) + "`}";
        }

        private static bool IsHeader(string text)
        {
            return text.Equals("#PVF_File", StringComparison.OrdinalIgnoreCase)
                || text.Equals("#PVF_File_Add", StringComparison.OrdinalIgnoreCase);
        }

        private static bool IsSeparatorSymbol(string text)
        {
            return text == "," || text == "&";
        }

        private static bool IsCommandSymbol(string text)
        {
            return text.Length >= 2 && text[0] == '(' && text[text.Length - 1] == ')';
        }

        private static bool IsSafeBareSymbol(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return false;
            if (text.Any(char.IsWhiteSpace))
                return false;
            if (text.IndexOfAny(new[] { '`', '{', '}', '[', ']' }) >= 0)
                return false;
            if (IsHeader(text) || IsSeparatorSymbol(text))
                return false;
            if (TryParseInt(text, out _) || (LooksLikeFloat(text) && TryParseFloat(text, out _)))
                return false;
            return true;
        }

        private static bool LooksLikeFloat(string text)
        {
            return text.IndexOf('.') >= 0 || text.IndexOf('e') >= 0 || text.IndexOf('E') >= 0;
        }

        private static bool TryParseInt(string text, out int value)
        {
            return int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out value);
        }

        private static bool TryParseFloat(string text, out float value)
        {
            return float.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value)
                || float.TryParse(text, NumberStyles.Float, CultureInfo.CurrentCulture, out value);
        }

        private static string EscapeBacktick(string text)
        {
            return (text ?? string.Empty).Replace("`", "``");
        }

        private static void AppendSection(StringBuilder builder, string text, ref bool hasLineData)
        {
            if (hasLineData)
                builder.AppendLine();
            builder.AppendLine(text);
            hasLineData = false;
        }

        private static void AppendLineToken(StringBuilder builder, string text, ref bool hasLineData)
        {
            builder.Append(text);
            builder.AppendLine();
            hasLineData = false;
        }

        private static void AppendInline(StringBuilder builder, string text, ref bool hasLineData)
        {
            builder.Append(text);
            builder.Append('\t');
            hasLineData = true;
        }

        private static bool HasLegacyHeader(byte[] data, int dataLen)
        {
            return dataLen >= 2 && data[0] == 0xB0 && data[1] == 0xD0;
        }

        private static void WriteItem(Stream stream, int type, int value)
        {
            stream.WriteByte((byte)type);
            var bytes = BitConverter.GetBytes(value);
            stream.Write(bytes, 0, bytes.Length);
        }

        private readonly struct TextToken
        {
            public TextToken(string text, bool isString)
            {
                Text = text;
                IsString = isString;
            }

            public string Text { get; }
            public bool IsString { get; }
        }
    }
}
