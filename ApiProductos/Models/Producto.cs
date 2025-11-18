using System;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ApiProductos.Models
{
    [JsonConverter(typeof(ProductoJsonConverter))]
    public class Producto
    {
        [JsonPropertyName("id")]
        public string? Id { get; set; }

        // Nombre del producto
        [JsonPropertyName("nombre")]
        public string? Nombre { get; set; }

        // Precio en la moneda que utilice la API (acepta también números enviados como string)
        [JsonPropertyName("precio")]
        [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)]
        public decimal Precio { get; set; }

        // Material (ej. "metal", "vidrio", ...)
        [JsonPropertyName("material")]
        public string? Material { get; set; }

        // Objeto anidado con datos de la empresa
        [JsonPropertyName("empresa")]
        public Empresa? Empresa { get; set; }
    }

    internal class ProductoJsonConverter : JsonConverter<Producto>
    {
        public override Producto Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            using var doc = JsonDocument.ParseValue(ref reader);
            var root = doc.RootElement;

            var producto = new Producto();

            if (TryGetFirstProperty(root, new[] { "id" }, out var idEl))
                producto.Id = idEl.ValueKind == JsonValueKind.String ? idEl.GetString() : idEl.ToString();

            if (TryGetFirstProperty(root, new[] { "nombre", "name", "title" }, out var nameEl))
                producto.Nombre = nameEl.GetString();

            if (TryGetFirstProperty(root, new[] { "precio", "price", "valor" }, out var priceEl))
                producto.Precio = ParseDecimal(priceEl);

            if (TryGetFirstProperty(root, new[] { "material" }, out var matEl))
                producto.Material = matEl.GetString();

            // Empresa: puede venir como objeto, como string en 'empresa' o en 'fabricante'
            if (TryGetFirstProperty(root, new[] { "empresa", "company", "empresa_obj", "companyInfo", "fabricante", "manufacturer", "brand" }, out var empEl))
            {
                if (empEl.ValueKind == JsonValueKind.Object)
                {
                    try
                    {
                        producto.Empresa = JsonSerializer.Deserialize<Empresa>(empEl.GetRawText(), options);
                    }
                    catch
                    {
                        producto.Empresa = ParseEmpresaManual(empEl);
                    }
                }
                else if (empEl.ValueKind == JsonValueKind.String)
                {
                    var fabricante = empEl.GetString();
                    producto.Empresa = new Empresa
                    {
                        Nombre = fabricante,
                        Tipo = InferTipoFromNombre(fabricante)
                    };
                }
                // si viene otro tipo (número, null) lo ignoramos
            }

            return producto;
        }

        public override void Write(Utf8JsonWriter writer, Producto value, JsonSerializerOptions options)
        {
            writer.WriteStartObject();

            if (value.Id != null)
                writer.WriteString("id", value.Id);

            if (value.Nombre != null)
                writer.WriteString("nombre", value.Nombre);

            writer.WriteNumber("precio", value.Precio);

            if (value.Material != null)
                writer.WriteString("material", value.Material);

            if (value.Empresa != null)
            {
                writer.WritePropertyName("empresa");
                JsonSerializer.Serialize(writer, value.Empresa, options);
            }

            writer.WriteEndObject();
        }

        private static decimal ParseDecimal(JsonElement el)
        {
            if (el.ValueKind == JsonValueKind.Number)
            {
                try
                {
                    return el.GetDecimal();
                }
                catch
                {
                    // fallback a parsing como string
                }
            }

            if (el.ValueKind == JsonValueKind.String)
            {
                var s = el.GetString();
                if (!string.IsNullOrWhiteSpace(s))
                {
                    if (decimal.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out var d))
                        return d;
                    if (decimal.TryParse(s, NumberStyles.Any, CultureInfo.CurrentCulture, out d))
                        return d;
                }
            }

            return 0m;
        }

        private static Empresa ParseEmpresaManual(JsonElement empEl)
        {
            var emp = new Empresa();

            if (TryGetFirstProperty(empEl, new[] { "id" }, out var idEl))
                emp.Id = idEl.ValueKind == JsonValueKind.String ? idEl.GetString() : idEl.ToString();

            if (TryGetFirstProperty(empEl, new[] { "nombre", "name", "companyName", "fabricante" }, out var nameEl))
                emp.Nombre = nameEl.GetString();

            if (TryGetFirstProperty(empEl, new[] { "tipo", "type" }, out var typeEl))
                emp.Tipo = typeEl.GetString();

            if (string.IsNullOrWhiteSpace(emp.Tipo) && !string.IsNullOrWhiteSpace(emp.Nombre))
                emp.Tipo = InferTipoFromNombre(emp.Nombre);

            return emp;
        }

        private static string? InferTipoFromNombre(string? nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                return null;

            if (nombre.IndexOf("LLC", StringComparison.OrdinalIgnoreCase) >= 0)
                return "LLC";

            return null;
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
    }
}