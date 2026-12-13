using System.Text.Json.Serialization;

public record Product(int Id, string Name);
public record ProductNotFound(int Id);
public record ProductForbidden(int Id);

// The outcome of looking up a product. Fine to write as JSON, but it cannot be
// read back from JSON: ProductNotFound and ProductForbidden have the same shape.
public union ProductLookup(Product, ProductNotFound, ProductForbidden);

// Same three cases, but with a type classifier that picks the case from a
// "type" property in the JSON, so it can be read back.
[JsonUnion(TypeClassifier = typeof(TaggedLookupClassifier))]
public union TaggedProductLookup(Product, ProductNotFound, ProductForbidden);

// Cases that look different on the wire: a number, a string or an object.
public union Identifier(int, string, Product);
