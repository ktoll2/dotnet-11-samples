using System.Text.Json;

public record Product(int Id, string Name);
public record ProductNotFound(int Id);
public record ProductForbidden(int Id);

// A lookup is exactly one of these three outcomes.
public union ProductLookup(Product, ProductNotFound, ProductForbidden);

// Cases that look different in JSON (number, string, object), so it can be read back.
public union Identifier(int, string, Product);

public static class Program
{
    private static ProductLookup LookUpProductById(int id)
    {
        // Each return hands back a plain case value. The union's implicit
        // conversion turns it into a ProductLookup.
        if (id == 1)
        {
            return new Product(1, "Keyboard");
        }

        if (id == 2)
        {
            return new ProductForbidden(2);
        }

        return new ProductNotFound(id);
    }

    private static string ToUserMessage(ProductLookup lookup) => lookup switch
    {
        Product p => $"Found {p.Name}",
        ProductNotFound n => $"No product {n.Id}",
#if !OMIT_FORBIDDEN_CASE
        ProductForbidden f => $"Not allowed to see {f.Id}",
#endif
    };

    private static string DescribeIdentifier(Identifier identifier) => identifier switch
    {
        int number => $"number {number}",
        string text => $"text {text}",
        Product product => $"product {product.Name}",
    };

    private static void ReadIdentifier(string json)
    {
        Identifier? identifier = JsonSerializer.Deserialize<Identifier>(json);
        Console.WriteLine($"  {json} -> {DescribeIdentifier(identifier!.Value)}");
    }

    public static void Main()
    {
        Console.WriteLine("Switching over a union:");
        for (int id = 1; id <= 3; id++)
        {
            Console.WriteLine($"  {ToUserMessage(LookUpProductById(id))}");
        }

        Console.WriteLine();
        Console.WriteLine("A union is its own type, not its case:");
        ProductLookup lookup = LookUpProductById(1);
        Console.WriteLine($"  typeof(ProductLookup) == typeof(Product): {typeof(ProductLookup) == typeof(Product)}");
        Console.WriteLine($"  lookup.GetType(): {lookup.GetType()}");
        Console.WriteLine($"  lookup is Product: {lookup is Product}");

        Console.WriteLine();
        Console.WriteLine("Writing JSON writes the case value itself:");
        Console.WriteLine($"  {JsonSerializer.Serialize(lookup)}");

        Console.WriteLine();
        Console.WriteLine("Reading JSON works when the cases look different:");
        ReadIdentifier("42");
        ReadIdentifier("\"abc\"");
        ReadIdentifier("""{"Id":1,"Name":"Keyboard"}""");

        Console.WriteLine();
        Console.WriteLine("Reading JSON fails when several cases are objects:");
        try
        {
            JsonSerializer.Deserialize<ProductLookup>("""{"Id":1,"Name":"Keyboard"}""");
        }
        catch (JsonException exception)
        {
            Console.WriteLine($"  {exception.GetType().Name}: {exception.Message}");
        }
    }
}
