using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CheckmarxFixer.Analyzers;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Editing;

namespace CheckmarxFixer.Fixers
{
    public class SqlInjectionFixer : IFixer
    {
        public async Task<Solution> FixAsync(Solution solution, Result result)
        {
            var documentId = result.DocumentId;
            var document = solution.GetDocument(documentId);
            if (document == null) return solution;

            var editor = await DocumentEditor.CreateAsync(document);
            var generator = editor.Generator;

            var creation = result.Node as ObjectCreationExpressionSyntax;
            if (creation == null) return solution;
            
            // This is a simplified logic. 
            // Real-world scenarios require complex data flow analysis to extract variables from the string.
            // For now, we will add a comment TODO to manually review.
            // In a full implementation, we would replace the query and add parameters.
            
            var comment = SyntaxFactory.Comment("// TODO: Fix SQL Injection. Use parameters instead of concatenation.\n");
            
            // Appending comment as leading trivia
            var newCreation = creation.WithLeadingTrivia(creation.GetLeadingTrivia().Add(comment));
            
            editor.ReplaceNode(creation, newCreation);

            return editor.GetChangedDocument().Project.Solution;
        }
    }
}
