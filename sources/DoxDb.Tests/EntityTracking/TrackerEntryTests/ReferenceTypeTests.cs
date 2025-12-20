using DustInTheWind.DoxDb.EntityTracking;
using FluentAssertions;

namespace DustInTheWind.DoxDb.Tests.EntityTracking.TrackerEntryTests;

public class ReferenceTypeTests
{
    private class TestEntity
    {
        public int Id { get; set; }
        
        public List<string> Items { get; set; }
        
        public ComplexObject ComplexProperty { get; set; }
    }

    private class ComplexObject
    {
        public string Value { get; set; }
    }

    [Fact]
    public void HavingTrackerEntryWithReferenceTypeProperty_WhenPropertyIsReplacedWithNewInstance_ThenDetectsChange()
    {
        List<string> originalList = new() { "Item1" };
        TestEntity entity = new()
        {
            Id = 1,
            Items = originalList
        };
        DoxDocument doxDocument = new("test", "document", Path.GetTempPath());
        TrackerEntry<TestEntity> trackerEntry = new(entity, doxDocument, EntityState.Unchanged);

        entity.Items = new List<string> { "Item1" };
        bool hasChanges = trackerEntry.DetectChanges();

        hasChanges.Should().BeTrue();
    }

    [Fact]
    public void HavingTrackerEntryWithReferenceTypeProperty_WhenPropertyIsSetToNull_ThenDetectsChange()
    {
        TestEntity entity = new()
        {
            Id = 1,
            Items = new List<string> { "Item1" }
        };
        DoxDocument doxDocument = new("test", "document", Path.GetTempPath());
        TrackerEntry<TestEntity> trackerEntry = new(entity, doxDocument, EntityState.Unchanged);

        entity.Items = null;
        bool hasChanges = trackerEntry.DetectChanges();

        hasChanges.Should().BeTrue();
    }

    [Fact]
    public void HavingTrackerEntryWithNullReferenceTypeProperty_WhenPropertyIsSetFromNull_ThenDetectsChange()
    {
        TestEntity entity = new()
        {
            Id = 1,
            Items = null
        };
        DoxDocument doxDocument = new("test", "document", Path.GetTempPath());
        TrackerEntry<TestEntity> trackerEntry = new(entity, doxDocument, EntityState.Unchanged);

        entity.Items = new List<string> { "Item1" };
        bool hasChanges = trackerEntry.DetectChanges();

        hasChanges.Should().BeTrue();
    }

    [Fact]
    public void HavingTrackerEntryWithReferenceTypeProperty_WhenPropertyIsNotReplaced_ThenDoesNotDetectChange()
    {
        List<string> originalList = new() { "Item1" };
        TestEntity entity = new()
        {
            Id = 1,
            Items = originalList
        };
        DoxDocument doxDocument = new("test", "document", Path.GetTempPath());
        TrackerEntry<TestEntity> trackerEntry = new(entity, doxDocument, EntityState.Unchanged);

        bool hasChanges = trackerEntry.DetectChanges();

        hasChanges.Should().BeFalse();
    }

    [Fact]
    public void HavingTrackerEntryWithCollectionProperty_WhenCollectionIsMutatedWithoutReplacement_ThenDoesNotDetectChange()
    {
        List<string> originalList = new() { "Item1" };
        TestEntity entity = new()
        {
            Id = 1,
            Items = originalList
        };
        DoxDocument doxDocument = new("test", "document", Path.GetTempPath());
        TrackerEntry<TestEntity> trackerEntry = new(entity, doxDocument, EntityState.Unchanged);

        entity.Items.Add("Item2");
        bool hasChanges = trackerEntry.DetectChanges();

        hasChanges.Should().BeFalse();
    }

    [Fact]
    public void HavingTrackerEntryWithComplexObjectProperty_WhenObjectIsMutatedWithoutReplacement_ThenDoesNotDetectChange()
    {
        ComplexObject complexObj = new()
        {
            Value = "Original"
        };
        TestEntity entity = new()
        {
            Id = 1,
            ComplexProperty = complexObj
        };
        DoxDocument doxDocument = new("test", "document", Path.GetTempPath());
        TrackerEntry<TestEntity> trackerEntry = new(entity, doxDocument, EntityState.Unchanged);

        entity.ComplexProperty.Value = "Modified";
        bool hasChanges = trackerEntry.DetectChanges();

        hasChanges.Should().BeFalse();
    }

    [Fact]
    public void HavingTrackerEntryWithComplexObjectProperty_WhenPropertyIsReplaced_ThenDetectsChange()
    {
        ComplexObject complexObj = new()
        {
            Value = "Original"
        };
        TestEntity entity = new()
        {
            Id = 1,
            ComplexProperty = complexObj
        };
        DoxDocument doxDocument = new("test", "document", Path.GetTempPath());
        TrackerEntry<TestEntity> trackerEntry = new(entity, doxDocument, EntityState.Unchanged);

        entity.ComplexProperty = new ComplexObject
        {
            Value = "Original"
        };
        bool hasChanges = trackerEntry.DetectChanges();

        hasChanges.Should().BeTrue();
    }

    [Fact]
    public void HavingTrackerEntryWithReferenceTypeProperty_WhenPropertyIsReplacedWithSameReference_ThenDoesNotDetectChange()
    {
        List<string> originalList = new() { "Item1" };
        TestEntity entity = new()
        {
            Id = 1,
            Items = originalList
        };
        DoxDocument doxDocument = new("test", "document", Path.GetTempPath());
        TrackerEntry<TestEntity> trackerEntry = new(entity, doxDocument, EntityState.Unchanged);

        entity.Items = originalList;
        bool hasChanges = trackerEntry.DetectChanges();

        hasChanges.Should().BeFalse();
    }

    [Fact]
    public void HavingTrackerEntryWithReferenceTypeProperty_WhenPropertyIsReplaced_ThenStateChangesToModified()
    {
        TestEntity entity = new()
        {
            Id = 1,
            Items = new List<string> { "Item1" }
        };
        DoxDocument doxDocument = new("test", "document", Path.GetTempPath());
        TrackerEntry<TestEntity> trackerEntry = new(entity, doxDocument, EntityState.Unchanged);

        entity.Items = new List<string> { "Item2" };
        trackerEntry.DetectChanges();

        trackerEntry.State.Should().Be(EntityState.Modified);
    }

    [Fact]
    public void HavingTrackerEntryWithMutatedCollection_WhenAcceptChangesIsCalledAfterCollectionMutation_ThenTakesSnapshotOfCurrentReference()
    {
        List<string> originalList = new() { "Item1" };
        TestEntity entity = new()
        {
            Id = 1,
            Items = originalList
        };
        DoxDocument doxDocument = new("test", "document", Path.GetTempPath());
        TrackerEntry<TestEntity> trackerEntry = new(entity, doxDocument, EntityState.Unchanged);

        entity.Items.Add("Item2");
        trackerEntry.AcceptChanges();

        entity.Items = new List<string> { "Item3" };
        bool hasChanges = trackerEntry.DetectChanges();

        hasChanges.Should().BeTrue();
    }

    [Fact]
    public void HavingTrackerEntryWithNullReferenceTypes_WhenPropertiesAreSetToValue_ThenCanDetectChanges()
    {
        TestEntity entity = new()
        {
            Id = 1,
            Items = null,
            ComplexProperty = null
        };
        DoxDocument doxDocument = new("test", "document", Path.GetTempPath());
        TrackerEntry<TestEntity> trackerEntry = new(entity, doxDocument, EntityState.Unchanged);

        entity.Items = new List<string> { "Item1" };
        bool hasItemsChanged = trackerEntry.DetectChanges();

        entity.ComplexProperty = new ComplexObject { Value = "Test" };
        bool hasBothChanged = trackerEntry.DetectChanges();

        hasItemsChanged.Should().BeTrue();
        hasBothChanged.Should().BeTrue();
    }

    [Fact]
    public void HavingTrackerEntryWithBothReferenceAndValueTypeProperties_WhenBothAreChanged_ThenDetectsBoth()
    {
        TestEntity entity = new()
        {
            Id = 1,
            Items = new List<string> { "Item1" }
        };
        DoxDocument doxDocument = new("test", "document", Path.GetTempPath());
        TrackerEntry<TestEntity> trackerEntry = new(entity, doxDocument, EntityState.Unchanged);

        entity.Id = 2;
        entity.Items = new List<string> { "Item2" };
        bool hasChanges = trackerEntry.DetectChanges();

        hasChanges.Should().BeTrue();
        trackerEntry.State.Should().Be(EntityState.Modified);
    }
}
