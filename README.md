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

This command builds the analysis library. To explore the parser interactively, use a debugger or a calling program invoking `SyntaxTree.Parse`.

## Scope and implementation notes

This historical .NET library contains a recursive syntax parser, typed operator binding and a tree-walking [Evaluator](Arta/CodeAnalysis/Evaluator.cs), including arithmetic and logical operator cases. It is useful as a compact compiler-front-end learning example.

The default branch's name and assignment binding methods currently throw `NotImplementedException`; they should not be described as supported language features. The lexer/parser and binder are internal, and no public command-line entry point was verified on this branch. The separate `Unary-Operators` branch contains earlier project structure and a Program.cs entry point; it is not the documented default build path.

**Status:** Educational prototype. GitHub Actions verified the Release build and all 14 syntax regression cases on the hardening branch ([run 52942864820](https://github.com/nader-naderi/NDR-Expression-Evaluator/actions/runs/52942864820)). No completed language implementation, runtime semantics coverage or production compatibility is asserted.

## Syntax hardening and regression tests

The hardening changes fix offset-based lexer lookahead, corrects the inequality lexeme and number diagnostic, uses unary precedence for prefix operators, distinguishes equality from assignment grammar and classification, and gives recovery/EOF tokens zero-width spans. Assignment syntax is parsed but binding remains intentionally unimplemented; no variable evaluation is claimed. The original implementation remains available in the repository history.

Run the xUnit regression project with a compatible .NET 6 SDK:

```sh
dotnet test Arta.Tests/Arta.Tests.csproj --configuration Release
```

The GitHub workflow runs tests only on the engineering branch, main and pull requests targeting main. Test coverage includes operator lexemes, precedence and grouping, invalid operators, overflow diagnostics and missing tokens. .NET 6 is the historical target and no support/security modernization is claimed. See the workflow run for actual test results.
