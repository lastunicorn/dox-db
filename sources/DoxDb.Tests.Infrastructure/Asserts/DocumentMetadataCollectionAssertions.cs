using DustInTheWind.DoxDb.New;
using FluentAssertions;
using FluentAssertions.Collections;
using FluentAssertions.Execution;

namespace DustInTheWind.DoxDb.Tests.Infrastructure.Asserts;

/// <summary>
/// FluentAssertions assertion helper for collections of DocumentMetadata instances.
/// Provides deep equality comparison for collections without interfering with standard FluentAssertions extension methods.
/// </summary>
public static class DocumentMetadataCollectionAssertions
{
    /// <summary>
    /// Asserts that the collection of DocumentMetadata instances is deeply equal to the expected collection.
    /// Compares each item in the collections using deep comparison.
    /// Order of items in collections is not considered.
    /// </summary>
    /// <param name="actual">The actual collection of DocumentMetadata instances</param>
    /// <param name="expected">The expected collection of DocumentMetadata instances</param>
    /// <param name="because">A formatted phrase as is supported by <see cref="string.Format(string,object[])" /> explaining why the assertion is needed</param>
    /// <param name="becauseArgs">Zero or more objects to format using the placeholders in <paramref name="because" /></param>
    public static void BeDeepEqualTo(IEnumerable<DocumentMetadata> actual, IEnumerable<DocumentMetadata> expected, string because = "", params object[] becauseArgs)
    {
        using (new AssertionScope())
        {
            if (actual is null && expected is null)
                return;

            if (actual is null && expected is not null)
            {
                AssertionChain.GetOrCreate()
                    .BecauseOf(because, becauseArgs)
                    .FailWith("Expected {context:DocumentMetadata collection} to be non-null{reason}, but found <null>.");
            }

            if (actual is not null && expected is null)
            {
                AssertionChain.GetOrCreate()
                    .BecauseOf(because, becauseArgs)
                    .FailWith("Expected {context:DocumentMetadata collection} to be <null>{reason}, but found {0}.", actual);
            }

            if (actual is not null && expected is not null)
                DeepEqualOrderIndependent(expected, actual, "Root", [], []);
        }
    }

    /// <summary>
    /// Extension method to enable FluentAssertions syntax for collection deep equality assertions.
    /// </summary>
    /// <param name="assertions">The GenericCollectionAssertions instance</param>
    /// <param name="expected">The expected collection of DocumentMetadata instances</param>
    /// <param name="because">A formatted phrase explaining why the assertion is needed</param>
    /// <param name="becauseArgs">Zero or more objects to format using the placeholders in <paramref name="because" /></param>
    /// <returns>An <see cref="AndConstraint{T}" /> which can be used to chain assertions</returns>
    public static AndConstraint<GenericCollectionAssertions<DocumentMetadata>> BeDeepEqualTo(
        this GenericCollectionAssertions<DocumentMetadata> assertions,
        IEnumerable<DocumentMetadata> expected,
        string because = "",
        params object[] becauseArgs)
    {
        BeDeepEqualTo(assertions.Subject, expected, because, becauseArgs);
        return new AndConstraint<GenericCollectionAssertions<DocumentMetadata>>(assertions);
    }

    private static void DeepEqualOrderIndependent(IEnumerable<DocumentMetadata> expected, IEnumerable<DocumentMetadata> actual, string path, HashSet<DocumentMetadata> visitedExpected, HashSet<DocumentMetadata> visitedActual)
    {
        List<DocumentMetadata> expectedList = expected?.ToList() ?? [];
        List<DocumentMetadata> actualList = actual?.ToList() ?? [];

        if (expectedList.Count != actualList.Count)
        {
            AssertionChain.GetOrCreate()
                .FailWith("Expected {0} to have {1} items, but had {2} items.", path, expectedList.Count, actualList.Count);
            return;
        }

        // For each expected item, find a matching item in actual list
        List<DocumentMetadata> remainingActual = new(actualList);

        for (int i = 0; i < expectedList.Count; i++)
        {
            DocumentMetadata expectedItem = expectedList[i];
            bool found = false;

            for (int j = remainingActual.Count - 1; j >= 0; j--)
            {
                // Try to match this item using a nested assertion scope to contain any failures
                using (var scope = new AssertionScope())
                {
                    try
                    {
                        DocumentMetadataAssertions.DeepEqual(expectedItem, remainingActual[j], $"{path}[expected:{i}]", visitedExpected, visitedActual);
                        
                        // Check if there were any failures in the scope
                        var failures = scope.Discard();
                        if (failures.Length == 0)
                        {
                            // If no exception was thrown and no failures, we found a match
                            remainingActual.RemoveAt(j);
                            found = true;
                            break;
                        }
                    }
                    catch (Exception)
                    {
                        // Discard any failures from this failed match attempt
                        scope.Discard();
                        // This item doesn't match, continue searching
                    }
                }
            }

            if (!found)
            {
                AssertionChain.GetOrCreate()
                    .FailWith("Expected item at {0}[{1}] with TypeId {2} was not found in the actual collection.", path, i, expectedItem?.TypeId);
            }
        }
    }
}
