using DustInTheWind.DoxDb.New;
using DustInTheWind.DoxDb.Tests.Infrastructure.Asserts;
using FluentAssertions;

namespace DustInTheWind.DoxDb.Tests.Infrastructure.Tests.DocumentMetadataAssertTests;

/// <summary>
/// Tests specifically focused on verifying that order of items in collections doesn't matter.
/// These tests ensure that the DeepEqual method performs order-independent comparisons
/// for Children collections.
/// </summary>
public class DeepEqual_OrderIndependence_Tests
{
    [Fact]
    public void DeepEqual_ChildrenInReverseOrder_DoesNotThrow()
    {
        // Arrange
        DocumentMetadata expected = new()
        {
            TypeId = "issuer",
            Children = [
                new DocumentMetadata { TypeId = "first" },
                new DocumentMetadata { TypeId = "second" },
                new DocumentMetadata { TypeId = "third" }
            ]
        };

        DocumentMetadata actual = new()
        {
            TypeId = "issuer",
            Children = [
                new DocumentMetadata { TypeId = "third" },
                new DocumentMetadata { TypeId = "second" },
                new DocumentMetadata { TypeId = "first" }
            ]
        };

        // Act & Assert
        actual.Should().BeDeepEqualTo(expected);
    }

    [Fact]
    public void DeepEqual_ChildrenInRandomOrder_DoesNotThrow()
    {
        // Arrange
        DocumentMetadata expected = new()
        {
            TypeId = "issuer",
            Children = [
                new DocumentMetadata { TypeId = "alpha" },
                new DocumentMetadata { TypeId = "beta" },
                new DocumentMetadata { TypeId = "gamma" },
                new DocumentMetadata { TypeId = "delta" }
            ]
        };

        DocumentMetadata actual = new()
        {
            TypeId = "issuer",
            Children = [
                new DocumentMetadata { TypeId = "gamma" },
                new DocumentMetadata { TypeId = "alpha" },
                new DocumentMetadata { TypeId = "delta" },
                new DocumentMetadata { TypeId = "beta" }
            ]
        };

        // Act & Assert
        actual.Should().BeDeepEqualTo(expected);
    }

    [Fact]
    public void DeepEqual_ChildrenInDifferentOrder_DoesNotThrow()
    {
        // Arrange
        DocumentMetadata expected = new()
        {
            TypeId = "issuer",
            Children = [
                new DocumentMetadata { TypeId = "child1" },
                new DocumentMetadata { TypeId = "child2" },
                new DocumentMetadata { TypeId = "child3" }
            ]
        };

        DocumentMetadata actual = new()
        {
            TypeId = "issuer",
            Children = [
                new DocumentMetadata { TypeId = "child2" },
                new DocumentMetadata { TypeId = "child3" },
                new DocumentMetadata { TypeId = "child1" }
            ]
        };

        // Act & Assert
        actual.Should().BeDeepEqualTo(expected);
    }

    [Fact]
    public void DeepEqual_MultiLevelNestingWithDifferentOrders_DoesNotThrow()
    {
        // Arrange
        DocumentMetadata expected = new()
        {
            TypeId = "root",
            Children = [
                new DocumentMetadata
                {
                    TypeId = "level1-a",
                    Children = [
                        new DocumentMetadata 
                        { 
                            TypeId = "level2-a1"
                        },
                        new DocumentMetadata 
                        { 
                            TypeId = "level2-a2"
                        }
                    ]
                },
                new DocumentMetadata
                {
                    TypeId = "level1-b",
                    Children = []
                }
            ]
        };

        DocumentMetadata actual = new()
        {
            TypeId = "root",
            Children = [
                new DocumentMetadata
                {
                    TypeId = "level1-b",
                    Children = []
                },
                new DocumentMetadata
                {
                    TypeId = "level1-a",
                    Children = [
                        new DocumentMetadata 
                        { 
                            TypeId = "level2-a2"
                        },
                        new DocumentMetadata 
                        { 
                            TypeId = "level2-a1"
                        }
                    ]
                }
            ]
        };

        // Act & Assert
        actual.Should().BeDeepEqualTo(expected);
    }

    [Fact]
    public void DeepEqual_CollectionWithComplexOrderDifferences_DoesNotThrow()
    {
        // Arrange
        List<DocumentMetadata> expected = [
            new DocumentMetadata
            {
                TypeId = "first-doc",
                Children = [
                    new DocumentMetadata { TypeId = "first-child1" },
                    new DocumentMetadata { TypeId = "first-child2" }
                ]
            },
            new DocumentMetadata
            {
                TypeId = "second-doc",
                Children = [
                    new DocumentMetadata { TypeId = "second-child1" }
                ]
            },
            new DocumentMetadata
            {
                TypeId = "third-doc",
                Children = []
            }
        ];

        List<DocumentMetadata> actual = [
            new DocumentMetadata
            {
                TypeId = "third-doc",
                Children = []
            },
            new DocumentMetadata
            {
                TypeId = "first-doc",
                Children = [
                    new DocumentMetadata { TypeId = "first-child2" },
                    new DocumentMetadata { TypeId = "first-child1" }
                ]
            },
            new DocumentMetadata
            {
                TypeId = "second-doc",
                Children = [
                    new DocumentMetadata { TypeId = "second-child1" }
                ]
            }
        ];

        // Act & Assert
        actual.Should().BeDeepEqualTo(expected);
    }

    [Fact]
    public void DeepEqual_SingleItemCollections_DoesNotThrow()
    {
        // Arrange
        DocumentMetadata expected = new()
        {
            TypeId = "issuer",
            Children = [
                new DocumentMetadata { TypeId = "single-child" }
            ]
        };

        DocumentMetadata actual = new()
        {
            TypeId = "issuer",
            Children = [
                new DocumentMetadata { TypeId = "single-child" }
            ]
        };

        // Act & Assert
        actual.Should().BeDeepEqualTo(expected);
    }

    [Fact]
    public void DeepEqual_EmptyCollections_DoesNotThrow()
    {
        // Arrange
        DocumentMetadata expected = new()
        {
            TypeId = "issuer",
            Children = []
        };

        DocumentMetadata actual = new()
        {
            TypeId = "issuer",
            Children = []
        };

        // Act & Assert
        actual.Should().BeDeepEqualTo(expected);
    }
}