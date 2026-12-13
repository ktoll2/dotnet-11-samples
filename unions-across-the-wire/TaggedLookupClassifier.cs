using System.Text.Json;
using System.Text.Json.Serialization;

// Chooses the case type of a TaggedProductLookup from the "type" property:
//   {"type":"product","id":1,"name":"Keyboard"}
//   {"type":"notFound","id":7}
//   {"type":"forbidden","id":2}
public sealed class TaggedLookupClassifier : JsonTypeClassifierFactory<TaggedProductLookup>
{
    public override JsonTypeClassifier CreateJsonClassifier(
        JsonTypeClassifierContext context,
        JsonSerializerOptions options)
    {
        return (ref Utf8JsonReader reader) =>
        {
            // Parse from a copy so the serializer's reader is not advanced.
            Utf8JsonReader copy = reader;
            using JsonDocument document = JsonDocument.ParseValue(ref copy);

            if (document.RootElement.ValueKind != JsonValueKind.Object ||
                !document.RootElement.TryGetProperty("type", out JsonElement typeElement))
            {
                throw new JsonException("Expected a JSON object with a \"type\" property.");
            }

            string? tag = typeElement.GetString();
            return tag switch
            {
                "product" => typeof(Product),
                "notFound" => typeof(ProductNotFound),
                "forbidden" => typeof(ProductForbidden),
                _ => throw new JsonException($"Unknown lookup type '{tag}'."),
            };
        };
    }
}
