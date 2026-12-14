using System;
using System.Text.Json;
using System.Text.Json.Serialization;

public class IntConverter : JsonConverter<int>
{
    public override int Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        // Handle null values in the JSON
        if (reader.TokenType == JsonTokenType.Null)
        {
            throw new JsonException("Expected an integer but got null.");
        }

        // Handle numbers directly
        if (reader.TokenType == JsonTokenType.Number)
        {
            return reader.GetInt32(); // Return the integer value
        }

        // Handle string values that might represent numbers
        if (reader.TokenType == JsonTokenType.String)
        {
            var stringValue = reader.GetString();
            if (int.TryParse(stringValue, out var parsedValue))
            {
                return parsedValue; // Successfully parsed string to int
            }
            else
            {
                throw new JsonException($"Unable to convert '{stringValue}' to an integer.");
            }
        }

        // If the value cannot be parsed, throw an exception
        throw new JsonException($"Unexpected token type {reader.TokenType} for integer.");
    }

    public override void Write(Utf8JsonWriter writer, int value, JsonSerializerOptions options)
    {
        writer.WriteNumberValue(value); // Write the integer value
    }
}
