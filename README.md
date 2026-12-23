# Arta · expression evaluator

An educational C# project exploring how a small expression language separates syntax from meaning.

## Read the code in three passes

1. [Lexer](Arta/CodeAnalysis/Syntax/Lexer.cs) turns source text into tokens.
2. [Parser](Arta/CodeAnalysis/Syntax/Parser.cs) builds a syntax tree. Start at `ParseAssignmentExpression`, then follow `ParseBinaryExpression` to see how precedence affects grouping.
3. [Binder](Arta/CodeAnalysis/Binding/Binder.cs) dispatches on the syntax kind. Compare the paths for a name, a literal and a binary operator. Inspect `Diagnostics` when binding fails.

## Try a paper trace

Compare `2 + 3 * 4` with `(2 + 3) * 4`. Before running anything, draw each tree. With standard arithmetic precedence the first root is addition and the second is multiplication. Step through `ParsePrimaryExpression` to find where the parentheses change the grouping, then inspect `BindParenthesizedExpression`.

## Build the library

The [project file](Arta/Arta.csproj) targets .NET 6. With a compatible SDK and targeting pack, run from the repository root:

```sh
dotnet build Arta/Arta.csproj
```

This command builds the analysis library. To explore the parser interactively, use a debugger with a calling program or test in the same assembly.
