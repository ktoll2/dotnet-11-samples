// The same "a product, or not found, or forbidden" lookup, modeled the way it was
// before union types. Each version lets a caller ignore an outcome.

public record Product(int Id, string Name);

public class ProductNotFoundException(int id) : Exception($"No product {id}");

public class ProductForbiddenException(int id) : Exception($"Not allowed to see {id}");

public enum LookupStatus
{
    Found,
    NotFound,
    Forbidden,
}

public class ProductResult
{
    public LookupStatus Status { get; init; }

    public Product? Product { get; init; }
}

public static class Program
{
    // 1. A nullable return. null means "no product", but not why.
    private static Product? LookUpWithNullable(int id)
    {
        return id == 1 ? new Product(1, "Keyboard") : null;
    }

    // 2. Exceptions. Nothing in the signature says it can throw.
    private static Product LookUpWithExceptions(int id)
    {
        return id switch
        {
            1 => new Product(1, "Keyboard"),
            2 => throw new ProductForbiddenException(2),
            _ => throw new ProductNotFoundException(id),
        };
    }

    // 3. A result with a status field. Callers must remember to read Status first.
    private static ProductResult LookUpWithStatus(int id)
    {
        return id switch
        {
            1 => new ProductResult { Status = LookupStatus.Found, Product = new Product(1, "Keyboard") },
            2 => new ProductResult { Status = LookupStatus.Forbidden },
            _ => new ProductResult { Status = LookupStatus.NotFound },
        };
    }

    // Runs a caller and prints what happened.
    private static void Run(string label, Func<string> caller)
    {
        try
        {
            Console.WriteLine($"{label}: {caller()}");
        }
        catch (Exception exception)
        {
            Console.WriteLine($"{label}: {exception.GetType().Name}");
        }
    }

    public static void Main()
    {
        // CS8602 warning: possibly null. The compiler cannot say why it was null.
        Run("nullable, id 2", () =>
        {
            Product? maybe = LookUpWithNullable(2);
            return maybe.Name;
        });

        // Compiles with no warning. The ProductForbiddenException is a surprise.
        Run("exceptions, id 2", () => LookUpWithExceptions(2).Name);

        // CS8602 warning: Status was never checked. Works for id 1 by luck.
        Run("status, id 1", () =>
        {
            ProductResult found = LookUpWithStatus(1);
            return found.Product.Name;
        });

        // The same unchecked call, with an id that is forbidden.
        Run("status, id 2", () =>
        {
            ProductResult forbidden = LookUpWithStatus(2);
            return forbidden.Product.Name;
        });
    }
}
