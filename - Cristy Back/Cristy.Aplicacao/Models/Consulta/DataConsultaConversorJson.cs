using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Cristy.Aplicacao.Models.Consulta;

// Usado só na entrada da consulta: o que não for uma data AAAA-MM-DD vira DateOnly.MinValue,
// para a regra em ConsultaAplicacao recusar com a mensagem dela, e não com o erro automático do JSON.
public class DataConsultaConversorJson : JsonConverter<DateOnly>
{
    private const string Formato = "yyyy-MM-dd";

    public override bool HandleNull => true; // sem isto, null não chega ao Read

    public override DateOnly Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.String &&
            DateOnly.TryParseExact(reader.GetString(), Formato, CultureInfo.InvariantCulture, DateTimeStyles.None, out var data))
        {
            return data;
        }

        reader.TrySkip(); // consome objeto ou lista por inteiro
        return DateOnly.MinValue;
    }

    public override void Write(Utf8JsonWriter writer, DateOnly value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.ToString(Formato, CultureInfo.InvariantCulture));
    }
}
