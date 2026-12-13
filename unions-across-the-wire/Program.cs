WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
builder.Services.AddOpenApi();

WebApplication app = builder.Build();
app.MapOpenApi();

// Returning the union directly: the response is always 200 with the bare case
// value, so a client cannot tell "not found" from "forbidden".
app.MapGet("/products/{id:int}/raw", (int id) => LookUpProductById(id));

// Mapping each case to its own status code. Returning IResult hides the types
// from OpenAPI, so the possible responses are declared with Produces.
app.MapGet("/products/{id:int}", (int id) => LookUpProductById(id) switch
{
    Product product => Results.Ok(product),
    ProductNotFound notFound => Results.NotFound(notFound),
    ProductForbidden forbidden => Results.Json(forbidden, statusCode: StatusCodes.Status403Forbidden),
})
.Produces<Product>(StatusCodes.Status200OK)
.Produces<ProductNotFound>(StatusCodes.Status404NotFound)
.Produces<ProductForbidden>(StatusCodes.Status403Forbidden);

// A union as a request body. A number or an object can be told apart.
// A string cannot, because the web defaults also read numbers from strings.
app.MapPost("/identifiers", (Identifier identifier) => identifier switch
{
    int number => $"number {number}",
    string text => $"text {text}",
    Product product => $"product {product.Name}",
});

// A union whose cases have overlapping object shapes cannot be read back.
app.MapPost("/lookups", (ProductLookup lookup) => DescribeLookup(lookup));

// The same cases with a type classifier, read using a "type" property.
app.MapPost("/lookups/tagged", (TaggedProductLookup lookup) => lookup switch
{
    Product product => $"product {product.Name}",
    ProductNotFound notFound => $"not found {notFound.Id}",
    ProductForbidden forbidden => $"forbidden {forbidden.Id}",
});

app.Run();

static ProductLookup LookUpProductById(int id)
{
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

static string DescribeLookup(ProductLookup lookup) => lookup switch
{
    Product product => $"product {product.Name}",
    ProductNotFound notFound => $"not found {notFound.Id}",
    ProductForbidden forbidden => $"forbidden {forbidden.Id}",
};
