using Arta.CodeAnalysis.Syntax;
using Arta.CodeAnalysis.Binding;

namespace Arta.CodeAnalysis
{
    public class Compilation
    {
        public Compilation(SyntaxTree syntax) => Syntax = syntax;
        public SyntaxTree Syntax { get; }

        public EvaluationResult Evaluate()
        {
            if (Syntax.Diagnostics.Count != 0)
                return new EvaluationResult(Syntax.Diagnostics, null);

            var binder = new Binder();
            var boundExpression = binder.BindExpression(Syntax.Root);
            var diagnostics = binder.Diagnostics.ToArray();
            if (diagnostics.Length != 0)
                return new EvaluationResult(diagnostics, null);

            try
            {
                return new EvaluationResult(Array.Empty<Diagnostics>(), new Evaluator(boundExpression).Evaluate());
            }
            catch (DivideByZeroException)
            {
                return RuntimeError("Division by zero.");
            }
            catch (OverflowException)
            {
                return RuntimeError("Arithmetic overflow.");
            }
        }

        private EvaluationResult RuntimeError(string message) =>
            new(new[] { new Diagnostics(new TextSpan(0, Syntax.EndOfFileToken.Position), message) }, null);
    }
}
