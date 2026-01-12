using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CheckmarxFixer.Analyzers
{
    public class XssAnalyzer : IVulnerabilityAnalyzer
    {
        public async Task<IEnumerable<Result>> AnalyzeAsync(Project project)
        {
            var results = new List<Result>();

            foreach (var document in project.Documents)
            {
                var syntaxRoot = await document.GetSyntaxRootAsync();
                if (syntaxRoot == null) continue;

                var invocations = syntaxRoot.DescendantNodes().OfType<InvocationExpressionSyntax>();

                foreach (var invocation in invocations)
                {
                    // Look for Response.Write(input)
                    if (invocation.Expression.ToString() == "Response.Write")
                    {
                        var args = invocation.ArgumentList.Arguments;
                        if (args.Count > 0)
                        {
                            var arg = args[0].Expression;
                            
                            // If argument is NOT a string literal and NOT a call to HtmlEncode
                            if (!arg.IsKind(SyntaxKind.StringLiteralExpression) && 
                                !arg.ToString().Contains("HtmlEncode"))
                            {
                                results.Add(new Result 
                                { 
                                    DocumentId = document.Id, 
                                    Node = invocation, 
                                    Description = "Potential XSS: Unencoded usage of Response.Write detected." 
                                });
                            }
                        }
                    }
                }
            }

            return results;
        }
    }
}
