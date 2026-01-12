using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Build.Locator;
using CheckmarxFixer.Services;

namespace CheckmarxFixer
{
    class Program
    {
        static async Task Main(string[] args)
        {
            if (args.Length == 0)
            {
                Console.WriteLine("Usage: CheckmarxFixer <path-to-solution-or-project>");
                return;
            }

            string targetPath = args[0];
            if (!File.Exists(targetPath))
            {
                Console.WriteLine($"Error: File not found: {targetPath}");
                return;
            }

            // Register MSBuild
            MSBuildLocator.RegisterDefaults();

            Console.WriteLine($"Analyzing: {targetPath}");

            var analyzer = new SolutionAnalyzer();
            await analyzer.AnalyzeSolutionAsync(targetPath);
        }
    }
}
