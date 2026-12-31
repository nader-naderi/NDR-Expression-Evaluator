# Start here — Arta Expression Evaluator

Install the [.NET 10 runtime](https://dotnet.microsoft.com/download/dotnet/10.0) if needed. Extract the full archive and open a terminal in the extracted directory.

```sh
dotnet NDRExpressionEvaluator.CodeAnalysis.dll --demo
dotnet NDRExpressionEvaluator.CodeAnalysis.dll --eval "2 + 3 * 4" --tree
dotnet NDRExpressionEvaluator.CodeAnalysis.dll --eval "1 / 0"
```

Expected demo lines:

```text
2 + 3 * 4 = 14
(2 + 3) * 4 = 20
!false = True
1 != 2 = True
false && (1 / 0 == 0) = False
```

The last command is an intentional error; it exits with status 1 and reports a division-by-zero diagnostic. Variable names and assignments are parsed, but their evaluation is deliberately unsupported. This is a learning/portfolio implementation, not a production language.
