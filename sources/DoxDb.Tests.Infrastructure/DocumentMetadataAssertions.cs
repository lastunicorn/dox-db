using DustInTheWind.DoxDb.New;
using FluentAssertions;
using FluentAssertions.Execution;
using FluentAssertions.Primitives;

namespace DustInTheWind.DoxDb.Tests.Infrastructure;

/// <summary>
/// FluentAssertions assertions for DocumentMetadata instances providing deep comparison functionality.
/// </summary>
public class DocumentMetadataAssertions : ReferenceTypeAssertions<DocumentMetadata, DocumentMetadataAssertions>
{
    public DocumentMetadataAssertions(DocumentMetadata instance, AssertionChain assertionChain)
        : base(instance, assertionChain)
    {
    }

    protected override string Identifier => "DocumentMetadata";

    /// <summary>
    /// Asserts that the current DocumentMetadata is deeply equal to the expected DocumentMetadata.
    /// Compares TypeId, Directories collection, and Children collection recursively.
    /// Order of items in collections is not considered.
    /// </summary>
    /// <param name="expected">The expected DocumentMetadata instance</param>
    /// <param name="because">A formatted phrase as is supported by <see cref="string.Format(string,object[])" /> explaining why the assertion is needed</param>
    /// <param name="becauseArgs">Zero or more objects to format using the placeholders in <paramref name="because" /></param>
    /// <returns>An <see cref="AndConstraint{T}" /> which can be used to chain assertions</returns>
    public AndConstraint<DocumentMetadataAssertions> BeDeepEqualTo(DocumentMetadata expected, string because = "", params object[] becauseArgs)
    {
        using (new AssertionScope())
        {
            if (Subject is null && expected is null)
                return new AndConstraint<DocumentMetadataAssertions>(this);

            if (Subject is null && expected is not null)
            {
                AssertionChain.GetOrCreate()
                    .BecauseOf(because, becauseArgs)
                    .FailWith("Expected {context:DocumentMetadata} to be non-null{reason}, but found <null>.");
            }

            if (Subject is not null && expected is null)
            {
                AssertionChain.GetOrCreate()
                    .BecauseOf(because, becauseArgs)
                    .FailWith("Expected {context:DocumentMetadata} to be <null>{reason}, but found {0}.", Subject);
            }

            if (Subject is not null && expected is not null)
                DeepEqual(expected, Subject, "Root", [], []);
        }

        return new AndConstraint<DocumentMetadataAssertions>(this);
    }

    internal static void DeepEqual(DocumentMetadata expected, DocumentMetadata actual, string path, HashSet<DocumentMetadata> visitedExpected, HashSet<DocumentMetadata> visitedActual)
    {
        string currentPath = string.IsNullOrEmpty(path)
            ? "Root"
            : path;

        if (expected == null && actual == null)
            return;

        if (expected is null)
        {
            AssertionChain.GetOrCreate()
                .FailWith("Expected DocumentMetadata at {0} to be null, but was not null.", currentPath);
            return;
        }

        if (actual is null)
        {
            AssertionChain.GetOrCreate()
                .FailWith("Expected DocumentMetadata at {0} to not be null, but was null.", currentPath);
            return;
        }

        // Check for circular references
        if (visitedExpected.Contains(expected) || visitedActual.Contains(actual))
            return; // Skip circular references

        _ = visitedExpected.Add(expected);
        _ = visitedActual.Add(actual);

        try
        {
            // Compare TypeId
            if (expected.TypeId != actual.TypeId)
            {
                AssertionChain.GetOrCreate()
                    .FailWith("Expected TypeId at {0} to be {1}, but was {2}.", currentPath, expected.TypeId, actual.TypeId);
            }

            // Compare Directories (order-independent)
            DeepEqualOrderIndependent(expected.Directories, actual.Directories, $"{currentPath}.Directories");

            // Compare Parent references (but only TypeId to avoid infinite recursion)
            CompareParentReferences(expected.Parent, actual.Parent, $"{currentPath}.Parent");

            // Compare Children (order-independent)
            DeepEqualOrderIndependent(expected.Children, actual.Children, $"{currentPath}.Children", visitedExpected, visitedActual);
        }
        finally
        {
            _ = visitedExpected.Remove(expected);
            _ = visitedActual.Remove(actual);
        }
    }

    private static void CompareParentReferences(DocumentMetadata expectedParent, DocumentMetadata actualParent, string path)
    {
        if (expectedParent == null && actualParent == null)
            return;

        if (expectedParent is null)
        {
            AssertionChain.GetOrCreate()
                .FailWith("Expected Parent at {0} to be null, but was not null.", path);
            return;
        }

        if (actualParent is null)
        {
            AssertionChain.GetOrCreate()
                .FailWith("Expected Parent at {0} to not be null, but was null.", path);
            return;
        }

        // Only compare TypeId to avoid infinite recursion
        if (expectedParent.TypeId != actualParent.TypeId)
        {
            AssertionChain.GetOrCreate()
                .FailWith("Expected Parent TypeId at {0} to be {1}, but was {2}.", path, expectedParent.TypeId, actualParent.TypeId);
        }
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
                        DeepEqual(expectedItem, remainingActual[j], $"{path}[expected:{i}]", visitedExpected, visitedActual);
                        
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

    private static void DeepEqualOrderIndependent(IEnumerable<string> expected, IEnumerable<string> actual, string path)
    {
        List<string> expectedList = expected?.ToList() ?? [];
        List<string> actualList = actual?.ToList() ?? [];

        if (expectedList.Count != actualList.Count)
        {
            AssertionChain.GetOrCreate()
                .FailWith("Expected {0} to have {1} items, but had {2} items.", path, expectedList.Count, actualList.Count);
            return;
        }

        // Use HashSet for efficient order-independent comparison
        HashSet<string> expectedSet = new(expectedList);
        HashSet<string> actualSet = new(actualList);

        // Check for items in expected but not in actual
        HashSet<string> missingInActual = new(expectedSet);
        missingInActual.ExceptWith(actualSet);

        if (missingInActual.Count > 0)
        {
            string missing = string.Join(", ", missingInActual.Select(x => $"'{x}'"));
            AssertionChain.GetOrCreate()
                .FailWith("Expected {0} to contain items: {1}, but they were not found.", path, missing);
        }

        // Check for items in actual but not in expected
        HashSet<string> extraInActual = new(actualSet);
        extraInActual.ExceptWith(expectedSet);

        if (extraInActual.Count > 0)
        {
            string extra = string.Join(", ", extraInActual.Select(x => $"'{x}'"));
            AssertionChain.GetOrCreate()
                .FailWith("Found unexpected items in {0}: {1}.", path, extra);
        }
    }
}
