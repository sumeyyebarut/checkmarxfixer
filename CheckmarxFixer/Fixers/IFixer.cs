using System.Threading.Tasks;
using CheckmarxFixer.Analyzers;
using Microsoft.CodeAnalysis;

namespace CheckmarxFixer.Fixers
{
    public interface IFixer
    {
        Task<Solution> FixAsync(Solution solution, Result result);
    }
}
