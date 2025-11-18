using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ApiProductos.Models
{
    [JsonConverter(typeof(EmpresaJsonConverter))]
    public class Empresa
    {
        [JsonPropertyName("id")]
        public string? Id { get; set; }

        [JsonPropertyName("nombre")]
        public string? Nombre { get; set; }

        // Campo que identifica el tipo de empresa (p.ej. "LLC", "SA", ...)
        [JsonPropertyName("tipo")]
        public string? Tipo { get; set; }
    }

    internal class EmpresaJsonConverter : JsonConverter<Empresa?>
    {
        public override Empresa? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.Null)
                return null;

            // Si viene como string: p.ej. "Franey LLC" -> Nombre = "Franey LLC", Tipo = "LLC" (si aplica)
            if (reader.TokenType == JsonTokenType.String)
            {
                var s = reader.GetString();
                var empFromString = new Empresa
                {
                    Nombre = s,
                    Tipo = InferTipoFromNombre(s)
                };
                return empFromString;
            }

            // Si viene como objeto: parsear propiedades (case-insensitive)
            if (reader.TokenType == JsonTokenType.StartObject)
            {
                using var doc = JsonDocument.ParseValue(ref reader);
                var root = doc.RootElement;

                var emp = new Empresa();

                if (TryGetFirstProperty(root, new[] { "id" }, out var idEl))
                    emp.Id = idEl.ValueKind == JsonValueKind.String ? idEl.GetString() : idEl.ToString();

                if (TryGetFirstProperty(root, new[] { "nombre", "name", "companyName", "fabricante" }, out var nameEl))
                    emp.Nombre = nameEl.GetString();

                if (TryGetFirstProperty(root, new[] { "tipo", "type", "companyType" }, out var typeEl))
                    emp.Tipo = typeEl.GetString();

                // Inferir tipo a partir del nombre si no está presente (p.ej. "Franey LLC")
                if (string.IsNullOrWhiteSpace(emp.Tipo) && !string.IsNullOrWhiteSpace(emp.Nombre))
                    emp.Tipo = InferTipoFromNombre(emp.Nombre);

                return emp;
            }

            throw new JsonException("Formato de Empresa no soportado por el convertidor.");
        }

        public override void Write(Utf8JsonWriter writer, Empresa? value, JsonSerializerOptions options)
        {
            if (value == null)
            {
                writer.WriteNullValue();
                return;
            }

            writer.WriteStartObject();

            if (value.Id != null)
                writer.WriteString("id", value.Id);

            if (value.Nombre != null)
                writer.WriteString("nombre", value.Nombre);

            if (value.Tipo != null)
                writer.WriteString("tipo", value.Tipo);

            writer.WriteEndObject();
        }

        private static bool TryGetFirstProperty(JsonElement el, string[] candidates, out JsonElement value)
        {
            foreach (var prop in el.EnumerateObject())
            {
                foreach (var name in candidates)
                {
                    if (string.Equals(prop.Name, name, StringComparison.OrdinalIgnoreCase))
                    {
                        value = prop.Value;
                        return true;
                    }
                }
            }

            value = default;
            return false;
        }

        private static string? InferTipoFromNombre(string? nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                return null;

            if (nombre.IndexOf("LLC", StringComparison.OrdinalIgnoreCase) >= 0)
                return "LLC";

            // Puedes añadir más reglas si es necesario (Inc, GmbH, Ltd, etc.)
            return null;
        }
    }
}