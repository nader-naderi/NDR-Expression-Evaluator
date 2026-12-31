# Arta · Expression Evaluator

A compact C# compiler-front-end and tree-walking expression evaluator. The original educational implementation explored how a language separates syntax, meaning and execution. This branch adds a small runnable CLI showcase, regression checks and a supported .NET 10 target without claiming a complete programming language.

## Quick demo

Requires the .NET 10 SDK. Run from the repository root:

```sh
dotnet run --project NDRExpressionEvaluator.CodeAnalysis -- --demo
dotnet run --project NDRExpressionEvaluator.CodeAnalysis -- --eval "2 + 3 * 4" --tree
dotnet test Arta.Tests/Arta.Tests.csproj --configuration Release
```

The demo should show 14 for `2 + 3 * 4`, 20 for `(2 + 3) * 4`, True for `!false` and `1 != 2`, and False for `false && (1 / 0 == 0)`. Invalid inputs return diagnostics and a nonzero status via `--eval`. Without arguments the program starts the interactive REPL; blank input exits. `#showTree` toggles syntax-tree printing.

## Architecture tour

1. [Lexer](Arta/CodeAnalysis/Syntax/Lexer.cs) recognizes tokens and source spans.
2. [Parser](Arta/CodeAnalysis/Syntax/Parser.cs) builds a syntax tree with unary and binary precedence, grouping and assignment syntax.
3. [Binder](Arta/CodeAnalysis/Binding/Binder.cs) resolves supported operators using operand types; names and assignment are diagnosed as unsupported.
4. [Compilation](Arta/CodeAnalysis/Compilation.cs) stops at syntax or binding errors rather than evaluating invalid trees.
5. [Evaluator](Arta/CodeAnalysis/Evaluator.cs) walks the bound tree, including short-circuit semantics for logical operators.
6. [CLI](NDRExpressionEvaluator.CodeAnalysis/Program.cs) and [tests](Arta.Tests) expose the behavior for review.

## Scope and verification

This is an expression-only educational prototype. No variable storage, function calls, bytecode, JIT, or production-language support is claimed. Integer arithmetic generally follows historical C# int behavior; division-by-zero and thrown arithmetic overflow return diagnostics. No checked arithmetic guarantee.

The earlier syntax hardening was verified at [this post-merge CI run](https://github.com/nader-naderi/NDR-Expression-Evaluator/actions/runs/52945897115) (14 syntax regression checks). The [recruiter-demo CI run 53023951275](https://github.com/nader-naderi/NDR-Expression-Evaluator/actions/runs/53023951275) passed 27/27 tests on Windows and Linux under .NET 10, and the actual published CLI matched its expected transcript, syntax-tree output and diagnostic exit cases. [Windows demo archive](https://github.com/nader-naderi/NDR-Expression-Evaluator/actions/runs/53023951275/artifacts/18353921503) · [Linux demo archive](https://github.com/nader-naderi/NDR-Expression-Evaluator/actions/runs/53023951275/artifacts/18353706969). These artifacts are subject to Actions retention; source instructions remain reproducible. Continue checking the latest [Actions](https://github.com/nader-naderi/NDR-Expression-Evaluator/actions) for subsequent commits. The project history distinguishes original learning work from later AI-assisted verification and demonstration improvements. Existing license remains unchanged.
