using System;
using System.Reflection;
using Microsoft.Extensions.AI;

public class Program
{
    public static void Main()
    {
        var type = typeof(IEmbeddingGenerator<string, Embedding<float>>);
        Console.WriteLine($"Type: {type.FullName}");

        foreach (var method in type.GetMethods())
        {
            Console.WriteLine($"Method: {method.Name}, ReturnType: {method.ReturnType}, Parameters: {string.Join(", ", method.GetParameters().Select(p => $"{p.ParameterType.Name} {p.Name}"))}");
        }
    }
}
