using System;
using System.Linq;
using Microsoft.Extensions.AI;
using Microsoft.SemanticKernel;

class Program
{
    static void Main()
    {
        PrintType(typeof(Embedding<float>));
        PrintType(typeof(GeneratedEmbeddings<Embedding<float>>));
    }

    static void PrintType(Type t)
    {
        Console.WriteLine($"Type: {t.FullName}");
        foreach (var c in t.GetConstructors())
        {
            Console.WriteLine(c);
            Console.WriteLine(string.Join(", ", c.GetParameters().Select(p => p.ParameterType.Name + " " + p.Name)));
        }
    }
}
