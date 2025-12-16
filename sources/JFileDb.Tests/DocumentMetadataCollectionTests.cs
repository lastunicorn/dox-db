using DustInTheWind.JFileDb.New;
using FluentAssertions;

namespace DustInTheWind.JFileDb.Tests;

public class DocumentMetadataCollectionTests
{
    [Fact]
    public void Add_WhenChildIsAdded_ParentIsSetAutomatically()
    {
        // Arrange
        DocumentMetadata parent = new DocumentMetadata { TypeId = "parent" };
        DocumentMetadata child = new DocumentMetadata { TypeId = "child" };

        // Act
        parent.Children.Add(child);

        // Assert
        child.Parent.Should().Be(parent);
    }

    [Fact]
    public void Indexer_WhenChildIsSetByIndex_ParentIsSetAutomatically()
    {
        // Arrange
        DocumentMetadata parent = new DocumentMetadata { TypeId = "parent" };
        DocumentMetadata child1 = new DocumentMetadata { TypeId = "child1" };
        DocumentMetadata child2 = new DocumentMetadata { TypeId = "child2" };

        parent.Children.Add(child1);

        // Act
        parent.Children[0] = child2;

        // Assert
        child2.Parent.Should().Be(parent);
        child1.Parent.Should().BeNull();
    }

    [Fact]
    public void Remove_WhenChildIsRemoved_ParentIsCleared()
    {
        // Arrange
        DocumentMetadata parent = new DocumentMetadata { TypeId = "parent" };
        DocumentMetadata child = new DocumentMetadata { TypeId = "child" };

        parent.Children.Add(child);

        // Act
        parent.Children.Remove(child);

        // Assert
        child.Parent.Should().BeNull();
    }

    [Fact]
    public void Clear_WhenCollectionIsCleared_AllParentsAreCleared()
    {
        // Arrange
        DocumentMetadata parent = new DocumentMetadata { TypeId = "parent" };
        DocumentMetadata child1 = new DocumentMetadata { TypeId = "child1" };
        DocumentMetadata child2 = new DocumentMetadata { TypeId = "child2" };

        parent.Children.Add(child1);
        parent.Children.Add(child2);

        // Act
        parent.Children.Clear();

        // Assert
        child1.Parent.Should().BeNull();
        child2.Parent.Should().BeNull();
    }

    [Fact]
    public void ParentChanged_WhenParentIsSet_EventIsRaised()
    {
        // Arrange
        DocumentMetadata child = new DocumentMetadata { TypeId = "child" };
        DocumentMetadata parent = new DocumentMetadata { TypeId = "parent" };
        
        ParentChangedEventArgs eventArgs = null;
        int eventCallCount = 0;
        
        child.ParentChanged += (sender, e) =>
        {
            eventArgs = e;
            eventCallCount++;
        };

        // Act
        child.Parent = parent;

        // Assert
        eventCallCount.Should().Be(1);
        eventArgs.Should().NotBeNull();
        eventArgs.OldParent.Should().BeNull();
        eventArgs.NewParent.Should().Be(parent);
    }

    [Fact]
    public void ParentChanged_WhenParentIsChanged_EventIsRaisedWithCorrectValues()
    {
        // Arrange
        DocumentMetadata child = new DocumentMetadata { TypeId = "child" };
        DocumentMetadata oldParent = new DocumentMetadata { TypeId = "oldParent" };
        DocumentMetadata newParent = new DocumentMetadata { TypeId = "newParent" };
        
        child.Parent = oldParent;
        
        ParentChangedEventArgs eventArgs = null;
        int eventCallCount = 0;
        
        child.ParentChanged += (sender, e) =>
        {
            eventArgs = e;
            eventCallCount++;
        };

        // Act
        child.Parent = newParent;

        // Assert
        eventCallCount.Should().Be(1);
        eventArgs.Should().NotBeNull();
        eventArgs.OldParent.Should().Be(oldParent);
        eventArgs.NewParent.Should().Be(newParent);
    }

    [Fact]
    public void ParentChanged_WhenParentIsSetToSameValue_EventIsNotRaised()
    {
        // Arrange
        DocumentMetadata child = new DocumentMetadata { TypeId = "child" };
        DocumentMetadata parent = new DocumentMetadata { TypeId = "parent" };
        
        child.Parent = parent;
        
        int eventCallCount = 0;
        
        child.Parent = parent;
        
        child.ParentChanged += (sender, e) =>
        {
            eventCallCount++;
        };

        // Act
        child.Parent = parent; // Set to same value

        // Assert
        eventCallCount.Should().Be(0);
    }

    [Fact]
    public void ParentChanged_WhenParentIsClearedToNull_EventIsRaised()
    {
        // Arrange
        DocumentMetadata child = new DocumentMetadata { TypeId = "child" };
        DocumentMetadata parent = new DocumentMetadata { TypeId = "parent" };
        
        child.Parent = parent;
        
        ParentChangedEventArgs eventArgs = null;
        int eventCallCount = 0;
        
        child.ParentChanged += (sender, e) =>
        {
            eventArgs = e;
            eventCallCount++;
        };

        // Act
        child.Parent = null;

        // Assert
        eventCallCount.Should().Be(1);
        eventArgs.Should().NotBeNull();
        eventArgs.OldParent.Should().Be(parent);
        eventArgs.NewParent.Should().BeNull();
    }

    [Fact]
    public void AutoRemoval_WhenChildParentIsChangedToDifferentParent_ChildIsRemovedFromCollection()
    {
        // Arrange
        DocumentMetadata parent1 = new DocumentMetadata { TypeId = "parent1" };
        DocumentMetadata parent2 = new DocumentMetadata { TypeId = "parent2" };
        DocumentMetadata child = new DocumentMetadata { TypeId = "child" };

        parent1.Children.Add(child);

        // Act - Change child's parent to a different parent
        child.Parent = parent2;

        // Assert
        parent1.Children.Should().NotContain(child);
        parent1.Children.Should().BeEmpty();
        child.Parent.Should().Be(parent2);
    }

    [Fact]
    public void AutoRemoval_WhenChildParentIsSetToNull_ChildIsRemovedFromCollection()
    {
        // Arrange
        DocumentMetadata parent = new DocumentMetadata { TypeId = "parent" };
        DocumentMetadata child = new DocumentMetadata { TypeId = "child" };

        parent.Children.Add(child);

        // Act - Set child's parent to null
        child.Parent = null;

        // Assert
        parent.Children.Should().NotContain(child);
        parent.Children.Should().BeEmpty();
        child.Parent.Should().BeNull();
    }

    [Fact]
    public void AutoRemoval_WhenMultipleChildrenAndOneParentChanges_OnlyThatChildIsRemoved()
    {
        // Arrange
        DocumentMetadata parent1 = new DocumentMetadata { TypeId = "parent1" };
        DocumentMetadata parent2 = new DocumentMetadata { TypeId = "parent2" };
        DocumentMetadata child1 = new DocumentMetadata { TypeId = "child1" };
        DocumentMetadata child2 = new DocumentMetadata { TypeId = "child2" };

        parent1.Children.Add(child1);
        parent1.Children.Add(child2);

        // Act - Change only child1's parent
        child1.Parent = parent2;

        // Assert
        parent1.Children.Should().NotContain(child1);
        parent1.Children.Should().Contain(child2);
        parent1.Children.Should().ContainSingle();
        child1.Parent.Should().Be(parent2);
        child2.Parent.Should().Be(parent1);
    }

    [Fact]
    public void AutoRemoval_WhenChildIsMovedToAnotherCollection_BothCollectionsAreUpdatedCorrectly()
    {
        // Arrange
        DocumentMetadata parent1 = new DocumentMetadata { TypeId = "parent1" };
        DocumentMetadata parent2 = new DocumentMetadata { TypeId = "parent2" };
        DocumentMetadata child = new DocumentMetadata { TypeId = "child" };

        parent1.Children.Add(child);

        // Act - Add child to parent2's collection (this should change the parent)
        parent2.Children.Add(child);

        // Assert
        parent1.Children.Should().NotContain(child);
        parent2.Children.Should().Contain(child);
        parent1.Children.Should().BeEmpty();
        parent2.Children.Should().ContainSingle();
        child.Parent.Should().Be(parent2);
    }

    [Fact]
    public void EventSubscription_WhenChildIsRemovedExplicitly_EventHandlerIsUnsubscribed()
    {
        // Arrange
        DocumentMetadata parent = new DocumentMetadata { TypeId = "parent" };
        DocumentMetadata child = new DocumentMetadata { TypeId = "child" };

        parent.Children.Add(child);

        // Verify event is subscribed (child is automatically removed when parent changes)
        parent.Children.Remove(child);
        
        // Act - Change parent after removal - should not affect the collection
        int originalCount = parent.Children.Count;
        child.Parent = new DocumentMetadata { TypeId = "otherParent" };

        // Assert - Collection count should remain the same
        parent.Children.Count.Should().Be(originalCount);
    }
}