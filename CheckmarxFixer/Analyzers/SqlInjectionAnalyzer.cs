using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CheckmarxFixer.Analyzers
{
    public class SqlInjectionAnalyzer : IVulnerabilityAnalyzer
    {
        public async Task<IEnumerable<Result>> AnalyzeAsync(Project project)
        {
            var results = new List<Result>();

            foreach (var document in project.Documents)
            {
                var syntaxRoot = await document.GetSyntaxRootAsync();
                if (syntaxRoot == null) continue;

                var objectCreations = syntaxRoot.DescendantNodes().OfType<ObjectCreationExpressionSyntax>();

                foreach (var creation in objectCreations)
                {
                    // Look for new SqlCommand(cmdText, connection)
                    // or new SqlCommand(cmdText)
                    var typeSymbol = (await document.GetSemanticModelAsync())?.GetTypeInfo(creation).Type;
                    if (typeSymbol != null && (typeSymbol.Name == "SqlCommand" || typeSymbol.Name == "SqlDataAdapter"))
                    {
                        if (creation.ArgumentList == null) continue;

                        var args = creation.ArgumentList.Arguments;
                        if (args.Count > 0)
                        {
                            var cmdTextArg = args[0].Expression;
                            
                            // Check if the argument is a string concatenation or interpolation
                            if (cmdTextArg is BinaryExpressionSyntax binaryData && binaryData.IsKind(SyntaxKind.AddExpression))
                            {
                                // Simple check for string concatenation "SELECT * FROM Users WHERE Name = '" + name + "'"
                                results.Add(new Result 
                                { 
                                    DocumentId = document.Id, 
                                    Node = creation, 
                                    Description = "Potential SQL Injection via concatenation detected." 
                                });
                            }
                            else if (cmdTextArg is InterpolatedStringExpressionSyntax)
                            {
                                // Check for interpolation $"SELECT * FROM Users WHERE Name = '{name}'"
                                results.Add(new Result 
                                { 
                                    DocumentId = document.Id, 
                                    Node = creation, 
                                    Description = "Potential SQL Injection via interpolation detected." 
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
