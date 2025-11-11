using System.ComponentModel;
using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace OrgaSys.Server.Core.Infra
{
    // Factory que cobre Enum e Nullable<Enum>
    public sealed class FlexibleEnumJsonConverterFactory : JsonConverterFactory
    {
        public override bool CanConvert(Type typeToConvert)
        {
            if (typeToConvert.IsEnum) return true;
            var underlying = Nullable.GetUnderlyingType(typeToConvert);
            return underlying != null && underlying.IsEnum;
        }

        public override JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options)
        {
            var underlying = Nullable.GetUnderlyingType(typeToConvert);
            if (underlying != null && underlying.IsEnum)
            {
                var converterType = typeof(FlexibleNullableEnumJsonConverter<>).MakeGenericType(underlying);
                return (JsonConverter)Activator.CreateInstance(converterType)!;
            }

            if (typeToConvert.IsEnum)
            {
                var converterType = typeof(FlexibleEnumJsonConverter<>).MakeGenericType(typeToConvert);
                return (JsonConverter)Activator.CreateInstance(converterType)!;
            }

            throw new InvalidOperationException($"Tipo não suportado por {nameof(FlexibleEnumJsonConverterFactory)}: {typeToConvert.FullName}");
        }
    }

    internal static class FlexibleEnumMapBuilder
    {
        public static Dictionary<string, TEnum> BuildLookup<TEnum>() where TEnum : struct, Enum
        {
            var dict = new Dictionary<string, TEnum>(StringComparer.OrdinalIgnoreCase);
            foreach (var val in Enum.GetValues(typeof(TEnum)).Cast<TEnum>())
            {
                var name = val.ToString();
                dict[Normalize(name)] = val;

                var num = Convert.ToInt64(val);
                dict[num.ToString()] = val;

                var fi = typeof(TEnum).GetField(name);
                var desc = fi?
                    .GetCustomAttributes(typeof(DescriptionAttribute), false)
                    .Cast<DescriptionAttribute>()
                    .FirstOrDefault()?.Description;
                if (!string.IsNullOrWhiteSpace(desc))
                    dict[Normalize(desc)] = val;
            }
            return dict;
        }

        public static string Normalize(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return string.Empty;
            var lower = input.Trim().ToLowerInvariant().Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder(lower.Length);
            foreach (var ch in lower)
            {
                var uc = CharUnicodeInfo.GetUnicodeCategory(ch);
                if (uc != UnicodeCategory.NonSpacingMark)
                    sb.Append(ch);
            }
            var noDiacritics = sb.ToString();
            return noDiacritics
                .Replace(" ", "")
                .Replace("-", "")
                .Replace("_", "");
        }
    }

    internal sealed class FlexibleEnumJsonConverter<TEnum> : JsonConverter<TEnum> where TEnum : struct, Enum
    {
        private readonly Dictionary<string, TEnum> _map = FlexibleEnumMapBuilder.BuildLookup<TEnum>();

        public override TEnum Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.Null)
                throw new JsonException($"Valor null não permitido para enum {typeof(TEnum).Name}.");

            string raw = reader.TokenType switch
            {
                JsonTokenType.String => reader.GetString() ?? "",
                JsonTokenType.Number => reader.GetInt64().ToString(),
                _ => throw new JsonException($"Token inválido para enum {typeof(TEnum).Name}: {reader.TokenType}")
            };

            var key = FlexibleEnumMapBuilder.Normalize(raw);
            if (_map.TryGetValue(key, out var val))
                return val;

            throw new JsonException($"Valor '{raw}' inválido para enum {typeof(TEnum).Name}.");
        }

        public override void Write(Utf8JsonWriter writer, TEnum value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.ToString());
        }
    }

    internal sealed class FlexibleNullableEnumJsonConverter<TEnum> : JsonConverter<TEnum?> where TEnum : struct, Enum
    {
        private readonly Dictionary<string, TEnum> _map = FlexibleEnumMapBuilder.BuildLookup<TEnum>();

        public override TEnum? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.Null)
                return null;

            string raw = reader.TokenType switch
            {
                JsonTokenType.String => reader.GetString() ?? "",
                JsonTokenType.Number => reader.GetInt64().ToString(),
                _ => throw new JsonException($"Token inválido para enum {typeof(TEnum).Name}: {reader.TokenType}")
            };

            if (string.IsNullOrWhiteSpace(raw))
                return null;

            var key = FlexibleEnumMapBuilder.Normalize(raw);
            if (_map.TryGetValue(key, out var val))
                return val;

            throw new JsonException($"Valor '{raw}' inválido para enum {typeof(TEnum).Name}.");
        }

        public override void Write(Utf8JsonWriter writer, TEnum? value, JsonSerializerOptions options)
        {
            if (value.HasValue)
                writer.WriteStringValue(value.Value.ToString());
            else
                writer.WriteNullValue();
        }
    }
}