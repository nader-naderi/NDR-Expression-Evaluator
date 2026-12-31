using Arta.CodeAnalysis;
using Arta.CodeAnalysis.Syntax;

namespace NDRExpressionEvaluator;

internal static class Program
{
    private static int Main(string[] args)
    {
        if (args.Length == 1 && args[0] == "--demo")
        {
            foreach (var source in new[] { "2 + 3 * 4", "(2 + 3) * 4", "!false", "1 != 2", "false && (1 / 0 == 0)" })
            {
                var result = Evaluate(source);
                if (result.Diagnostics.Count != 0)
                {
                    WriteDiagnostics(result);
                    return 1;
                }
                Console.WriteLine($"{source} = {result.Value}");
            }
            return 0;
        }

        if (args.Length is 2 or 3 && args[0] == "--eval" && (args.Length == 2 || args[2] == "--tree"))
            return Run(args[1], args.Length == 3);

        if (args.Length != 0)
        {
            Console.Error.WriteLine("Usage: --demo | --eval \"expression\" [--tree]");
            return 2;
        }

        var showTree = false;
        while (true)
        {
            Console.Write("> ");
            var line = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(line))
                return 0;
            if (line == "#showTree")
            {
                showTree = !showTree;
                Console.WriteLine(showTree ? "Showing parse tree." : "Hiding parse tree.");
                continue;
            }
            if (line == "#cls")
            {
                if (!Console.IsOutputRedirected) Console.Clear();
                continue;
            }
            Run(line, showTree);
        }
    }

    private static EvaluationResult Evaluate(string source) => new Compilation(SyntaxTree.Parse(source)).Evaluate();

    private static int Run(string source, bool showTree)
    {
        var tree = SyntaxTree.Parse(source);
        if (showTree) PrettyPrint(tree.Root);
        var result = new Compilation(tree).Evaluate();
        if (result.Diagnostics.Count != 0)
        {
            WriteDiagnostics(result);
            return 1;
        }
        Console.WriteLine($"Result: {result.Value}");
        return 0;
    }

    private static void WriteDiagnostics(EvaluationResult result)
    {
        foreach (var diagnostic in result.Diagnostics)
            Console.Error.WriteLine($"Error [{diagnostic.Span.Start},{diagnostic.Span.End}): {diagnostic.Message}");
    }

    private static void PrettyPrint(SyntaxNode node, string indent = "", bool isLast = true)
    {
        Console.Write(indent);
        Console.Write(isLast ? "└──" : "├──");
        Console.Write(node.Kind);
        if (node is SyntaxToken token && token.Value is not null)
            Console.Write($" {token.Value}");
        Console.WriteLine();
        indent += isLast ? "   " : "│  ";
        var children = node.GetChildern().ToArray();
        for (var i = 0; i < children.Length; i++)
            PrettyPrint(children[i], indent, i == children.Length - 1);
    }
}
