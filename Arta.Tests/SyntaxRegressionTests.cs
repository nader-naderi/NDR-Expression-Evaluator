using Arta.CodeAnalysis.Syntax;
using Xunit;

namespace Arta.Tests;

public sealed class SyntaxRegressionTests
{
    [Theory]
    [InlineData("1==2", SyntaxKind.EqualsEqualsToken, "==")]
    [InlineData("1!=2", SyntaxKind.BangEqualsToken, "!=")]
    [InlineData("true&&false", SyntaxKind.AmpersandAmpersandToken, "&&")]
    [InlineData("false||true", SyntaxKind.PipePipeToken, "||")]
    public void TwoCharacterOperatorsPreserveExactLexeme(string source, SyntaxKind kind, string text)
    {
        var tree = SyntaxTree.Parse(source);
        Assert.Empty(tree.Diagnostics);
        var binary = Assert.IsType<BinaryExpressionSyntax>(tree.Root);
        Assert.Equal(kind, binary.OperatorToken.Kind);
        Assert.Equal(text, binary.OperatorToken.Text);
        Assert.Equal(source.IndexOf(text, StringComparison.Ordinal), binary.OperatorToken.Position);
        Assert.Equal(2, binary.OperatorToken.Span.Length);
    }

    [Fact]
    public void IdentifierEqualityIsNotAnAssignment()
    {
        var tree = SyntaxTree.Parse("a==1");
        Assert.Empty(tree.Diagnostics);
        var binary = Assert.IsType<BinaryExpressionSyntax>(tree.Root);
        Assert.IsType<NameExpressionSyntax>(binary.Left);
        Assert.Equal(SyntaxKind.EqualsEqualsToken, binary.OperatorToken.Kind);
    }

    [Fact]
    public void AssignmentSyntaxIsRightAssociative()
    {
        var tree = SyntaxTree.Parse("a=b=1");
        Assert.Empty(tree.Diagnostics);
        var outer = Assert.IsType<AssignmentExpressionSyntax>(tree.Root);
        Assert.Equal(SyntaxKind.AssignmentExpression, outer.Kind);
        Assert.Equal(SyntaxKind.EqualsToken, outer.EqualsToken.Kind);
        var inner = Assert.IsType<AssignmentExpressionSyntax>(outer.Expression);
        Assert.Equal(SyntaxKind.AssignmentExpression, inner.Kind);
    }

    [Fact]
    public void UnaryNegationBindsTighterThanMultiplication()
    {
        var tree = SyntaxTree.Parse("-2*3");
        Assert.Empty(tree.Diagnostics);
        var product = Assert.IsType<BinaryExpressionSyntax>(tree.Root);
        Assert.Equal(SyntaxKind.StarToken, product.OperatorToken.Kind);
        var negation = Assert.IsType<UnaryExpressionSyntax>(product.Left);
        Assert.Equal(SyntaxKind.MinusToken, negation.OperatorToken.Kind);
    }

    [Fact]
    public void LogicalNegationIsAUnaryOperator()
    {
        var tree = SyntaxTree.Parse("!true");
        Assert.Empty(tree.Diagnostics);
        var unary = Assert.IsType<UnaryExpressionSyntax>(tree.Root);
        Assert.Equal(SyntaxKind.BangToken, unary.OperatorToken.Kind);
    }

    [Fact]
    public void ArithmeticPrecedenceAndGroupingArePreserved()
    {
        var ungrouped = SyntaxTree.Parse("2+3*4");
        Assert.Empty(ungrouped.Diagnostics);
        var addition = Assert.IsType<BinaryExpressionSyntax>(ungrouped.Root);
        Assert.Equal(SyntaxKind.PlusToken, addition.OperatorToken.Kind);
        Assert.Equal(SyntaxKind.StarToken, Assert.IsType<BinaryExpressionSyntax>(addition.Right).OperatorToken.Kind);

        var grouped = SyntaxTree.Parse("(2+3)*4");
        Assert.Empty(grouped.Diagnostics);
        var multiplication = Assert.IsType<BinaryExpressionSyntax>(grouped.Root);
        Assert.Equal(SyntaxKind.StarToken, multiplication.OperatorToken.Kind);
        Assert.Equal(SyntaxKind.ParanthesizedExpression, multiplication.Left.Kind);
    }

    [Theory]
    [InlineData("1&2", 1)]
    [InlineData("1|2", 1)]
    [InlineData("1&", 1)]
    public void IsolatedLogicalOperatorReportsBadCharacter(string source, int position)
    {
        var tree = SyntaxTree.Parse(source);
        Assert.Contains(tree.Diagnostics, diagnostic => diagnostic.Span.Start == position &&
            diagnostic.Span.Length == 1 && diagnostic.Message.Contains("Bad Charcater"));
    }

    [Fact]
    public void OverflowDiagnosticIdentifiesOnlyTheInvalidNumber()
    {
        var tree = SyntaxTree.Parse("1 + 2147483648");
        var diagnostic = Assert.Single(tree.Diagnostics);
        Assert.Equal(4, diagnostic.Span.Start);
        Assert.Equal(10, diagnostic.Span.Length);
        Assert.Contains("2147483648", diagnostic.Message);
        Assert.DoesNotContain("1 +", diagnostic.Message);
    }

    [Fact]
    public void MissingTokenAndEofSpansAreZeroWidth()
    {
        var tree = SyntaxTree.Parse("");
        Assert.NotEmpty(tree.Diagnostics);
        var missing = Assert.IsType<SyntaxToken>(Assert.Single(tree.Root.GetChildern()));
        Assert.Null(missing.Text);
        Assert.Equal(0, missing.Span.Length);
        Assert.Equal(0, tree.EndOfFileToken.Position);
        Assert.Equal(0, tree.EndOfFileToken.Span.Length);
    }
}
