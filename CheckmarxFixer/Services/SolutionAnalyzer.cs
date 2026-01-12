using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.MSBuild;
using CheckmarxFixer.Analyzers;
using CheckmarxFixer.Fixers;

namespace CheckmarxFixer.Services
{
    public class SolutionAnalyzer
    {
        public async Task AnalyzeSolutionAsync(string solutionPath)
        {
            using (var workspace = MSBuildWorkspace.Create())
            {
                workspace.WorkspaceFailed += (o, e) => Console.WriteLine($"Workspace Error: {e.Diagnostic.Message}");

                Console.WriteLine("Loading workspace...");
                
                if (solutionPath.EndsWith(".csproj") || solutionPath.EndsWith(".vbproj"))
                {
                    var project = await workspace.OpenProjectAsync(solutionPath);
                    Console.WriteLine($"Loaded project: {project.FilePath}");
                    
                    var analyzers = new IVulnerabilityAnalyzer[] { new SqlInjectionAnalyzer(), new XssAnalyzer() };
                    var fixers = new Dictionary<string, IFixer> 
                    { 
                        { typeof(SqlInjectionAnalyzer).Name, new SqlInjectionFixer() },
                        { typeof(XssAnalyzer).Name, new XssFixer() }
                    };
                    
                    await AnalyzeProjectAsync(project, analyzers, fixers, workspace);
                }
                else
                {
                    var solution = await workspace.OpenSolutionAsync(solutionPath);
                    Console.WriteLine($"Loaded solution: {solution.FilePath}");

                    var analyzers = new IVulnerabilityAnalyzer[] { new SqlInjectionAnalyzer(), new XssAnalyzer() };
                    var fixers = new Dictionary<string, IFixer> 
                    { 
                        { typeof(SqlInjectionAnalyzer).Name, new SqlInjectionFixer() },
                        { typeof(XssAnalyzer).Name, new XssFixer() }
                    };

                    foreach (var project in solution.Projects)
                    {
                        await AnalyzeProjectAsync(project, analyzers, fixers, workspace);
                    }
                }
            }
        }

        private async Task AnalyzeProjectAsync(Project project, IVulnerabilityAnalyzer[] analyzers, Dictionary<string, IFixer> fixers, MSBuildWorkspace workspace)
        {
            Console.WriteLine($"Analyzing Project: {project.Name}");
            bool changesMade = false;
            
            foreach (var analyzer in analyzers)
            {
                var results = await analyzer.AnalyzeAsync(project);
                foreach (var result in results)
                {
                    Console.WriteLine($"Vulnerability found in {result.DocumentId}: {result.Description}");
                    
                    if (fixers.TryGetValue(analyzer.GetType().Name, out var fixer))
                    {
                        Console.WriteLine("Applying fix...");
                        var newSolution = await fixer.FixAsync(workspace.CurrentSolution, result);
                        if (workspace.TryApplyChanges(newSolution))
                        {
                            Console.WriteLine("Fix applied.");
                            changesMade = true;
                            // Update project reference after change
                            project = workspace.CurrentSolution.GetProject(project.Id);
                        }
                        else
                        {
                            Console.WriteLine("Failed to apply fix.");
                        }
                    }
                }
            }
            
            if (changesMade)
            {
                 Console.WriteLine("Analysis and repairs completed for project.");
            }
        }
    }
}
