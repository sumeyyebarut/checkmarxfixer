using System.Threading.Tasks;
using CheckmarxFixer.Analyzers;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Editing;

namespace CheckmarxFixer.Fixers
{
    public class XssFixer : IFixer
    {
        public async Task<Solution> FixAsync(Solution solution, Result result)
        {
            var documentId = result.DocumentId;
            var document = solution.GetDocument(documentId);
            if (document == null) return solution;

            var editor = await DocumentEditor.CreateAsync(document);
            var generator = editor.Generator;

            var invocation = result.Node as InvocationExpressionSyntax;
            if (invocation == null) return solution;

            var args = invocation.ArgumentList.Arguments;
            if (args.Count == 0) return solution;
            var arg = args[0].Expression;

            // Create HttpUtility.HtmlEncode(arg)
            // Using ParseExpression is a shortcut, but simpler for now.
            // Ideally should use SyntaxFactory.InvocationExpression
            
            var encodedExpression = SyntaxFactory.ParseExpression($"System.Net.WebUtility.HtmlEncode({arg})");
            
            // Replace the argument
            var newArg = SyntaxFactory.Argument(encodedExpression);
            var newArgs = SyntaxFactory.ArgumentList(SyntaxFactory.SingletonSeparatedList(newArg));
            
            var newInvocation = invocation.WithArgumentList(newArgs);
            
            // Also need to ensure System.Web or System.Net.WebUtility is imported, but we'll assume standard naming for now.
            // Or use System.Net.WebUtility.HtmlEncode for .NET Core friendly code.
            
            editor.ReplaceNode(invocation, newInvocation);

            return editor.GetChangedDocument().Project.Solution;
        }
    }
}
