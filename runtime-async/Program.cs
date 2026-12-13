using System.Reflection;

public static class Program
{
    private static async Task<int> WorkAsync()
    {
        await Task.Delay(1);
        return 1;
    }

    public static async Task Main()
    {
        int result = await WorkAsync();
        Console.WriteLine($"Result: {result}");

        // The C# compiler normally generates a nested state machine type for each
        // async method. With runtime-async=on it does not, so this count drops to 0.
        int stateMachineTypes = typeof(Program).GetNestedTypes(BindingFlags.NonPublic).Length;
        Console.WriteLine($"Compiler-generated nested types: {stateMachineTypes}");
    }
}
