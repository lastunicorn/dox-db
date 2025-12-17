using DustInTheWind.DoxDb.New;
using FluentAssertions;
using FluentAssertions.Execution;
using FluentAssertions.Primitives;

namespace DustInTheWind.DoxDb.Tests.Infrastructure.Asserts;

/// <summary>
/// Extension methods to enable FluentAssertions syntax for DocumentMetadata deep equality assertions.
/// </summary>
public static class DocumentMetadataAssertionsExtensions
{
    /// <summary>
    /// Asserts that the DocumentMetadata instance is deeply equal to the expected DocumentMetadata.
    /// This is an extension method that can be used with FluentAssertions Should() syntax.
    /// </summary>
    /// <param name="assertions">The ObjectAssertions instance</param>
    /// <param name="expected">The expected DocumentMetadata instance</param>
    /// <param name="because">A formatted phrase explaining why the assertion is needed</param>
    /// <param name="becauseArgs">Zero or more objects to format using the placeholders in <paramref name="because" /></param>
    /// <returns>An <see cref="AndConstraint{T}" /> which can be used to chain assertions</returns>
    public static AndConstraint<ObjectAssertions> BeDeepEqualTo(
        this ObjectAssertions assertions,
        DocumentMetadata expected,
        string because = "",
        params object[] becauseArgs)
    {
        DocumentMetadata actual = assertions.Subject as DocumentMetadata;
        
        DocumentMetadataAssertions documentAssertions = new(actual, AssertionChain.GetOrCreate());
        documentAssertions.BeDeepEqualTo(expected, because, becauseArgs);
        
        return new AndConstraint<ObjectAssertions>(assertions);
    }
}
