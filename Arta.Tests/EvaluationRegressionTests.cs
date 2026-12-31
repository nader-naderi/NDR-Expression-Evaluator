using Arta.CodeAnalysis;
using Arta.CodeAnalysis.Syntax;
using Xunit;

namespace Arta.Tests;

public sealed class EvaluationRegressionTests
{
    [Theory]
    [InlineData("2 + 3 * 4", 14)]
    [InlineData("(2 + 3) * 4", 20)]
    [InlineData("-2 * 3", -6)]
    [InlineData("!false", true)]
    [InlineData("1 != 2", true)]
    [InlineData("true == false", false)]
    [InlineData("false && (1 / 0 == 0)", false)]
    [InlineData("true || (1 / 0 == 0)", true)]
    public void SupportedExpressionsProduceTypedResults(string expression, object expected)
    {
        var result = new Compilation(SyntaxTree.Parse(expression)).Evaluate();
        Assert.Empty(result.Diagnostics);
        Assert.Equal(expected, result.Value);
    }

    [Theory]
    [InlineData("x", "not supported")]
    [InlineData("x = 1", "not supported")]
    [InlineData("1 / 0", "Division by zero")]
    [InlineData("1 + true", "Binary operator")]
    public void InvalidOrUnsupportedExpressionsReturnDiagnostics(string expression, string fragment)
    {
        var result = new Compilation(SyntaxTree.Parse(expression)).Evaluate();
        Assert.Null(result.Value);
        Assert.Contains(result.Diagnostics, d => d.Message.Contains(fragment));
        Assert.All(result.Diagnostics, d => Assert.InRange(d.Span.End, 0, expression.Length));
    }

    [Fact]
    public void InvalidSyntaxIsReportedBeforeBinding()
    {
        var result = new Compilation(SyntaxTree.Parse("x =")).Evaluate();
        Assert.Null(result.Value);
        Assert.NotEmpty(result.Diagnostics);
        Assert.DoesNotContain(result.Diagnostics, d => d.Message.Contains("not supported"));
    }
}
