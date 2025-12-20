using DustInTheWind.DoxDb.EntityTracking;
using FluentAssertions;

namespace DustInTheWind.DoxDb.Tests.EntityTracking.TrackerEntryTests;

public class DetectChangesTests
{
    private class TestEntity
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public DateTime CreatedDate { get; set; }
    }

    [Fact]
    public void HavingTrackerEntryWithAddedState_WhenDetectChangesIsCalled_ThenReturnsTrue()
    {
        TestEntity entity = new()
        {
            Id = 1,
            Name = "Test"
        };
        DoxDocument doxDocument = new("test", "document", Path.GetTempPath());
        TrackerEntry<TestEntity> trackerEntry = new(entity, doxDocument, EntityState.Added);

        bool result = trackerEntry.DetectChanges();

        result.Should().BeTrue();
    }

    [Fact]
    public void HavingTrackerEntryWithAddedState_WhenDetectChangesIsCalled_ThenStateRemainsAdded()
    {
        TestEntity entity = new()
        {
            Id = 1,
            Name = "Test"
        };
        DoxDocument doxDocument = new("test", "document", Path.GetTempPath());
        TrackerEntry<TestEntity> trackerEntry = new(entity, doxDocument, EntityState.Added);

        trackerEntry.DetectChanges();

        trackerEntry.State.Should().Be(EntityState.Added);
    }

    [Fact]
    public void HavingTrackerEntryWithDeletedState_WhenDetectChangesIsCalled_ThenReturnsTrue()
    {
        TestEntity entity = new()
        {
            Id = 1,
            Name = "Test"
        };
        DoxDocument doxDocument = new("test", "document", Path.GetTempPath());
        TrackerEntry<TestEntity> trackerEntry = new(entity, doxDocument, EntityState.Deleted);

        bool result = trackerEntry.DetectChanges();

        result.Should().BeTrue();
    }

    [Fact]
    public void HavingTrackerEntryWithDeletedState_WhenDetectChangesIsCalled_ThenStateRemainsDeleted()
    {
        TestEntity entity = new()
        {
            Id = 1,
            Name = "Test"
        };
        DoxDocument doxDocument = new("test", "document", Path.GetTempPath());
        TrackerEntry<TestEntity> trackerEntry = new(entity, doxDocument, EntityState.Deleted);

        trackerEntry.DetectChanges();

        trackerEntry.State.Should().Be(EntityState.Deleted);
    }

    [Fact]
    public void HavingTrackerEntryWithUnchangedEntity_WhenDetectChangesIsCalled_ThenReturnsFalse()
    {
        TestEntity entity = new()
        {
            Id = 1,
            Name = "Test"
        };
        DoxDocument doxDocument = new("test", "document", Path.GetTempPath());
        TrackerEntry<TestEntity> trackerEntry = new(entity, doxDocument, EntityState.Unchanged);

        bool result = trackerEntry.DetectChanges();

        result.Should().BeFalse();
    }

    [Fact]
    public void HavingTrackerEntryWithUnchangedEntity_WhenDetectChangesIsCalled_ThenStateRemainsUnchanged()
    {
        TestEntity entity = new()
        {
            Id = 1,
            Name = "Test"
        };
        DoxDocument doxDocument = new("test", "document", Path.GetTempPath());
        TrackerEntry<TestEntity> trackerEntry = new(entity, doxDocument, EntityState.Unchanged);

        trackerEntry.DetectChanges();

        trackerEntry.State.Should().Be(EntityState.Unchanged);
    }

    [Fact]
    public void HavingTrackerEntryWithChangedProperty_WhenDetectChangesIsCalled_ThenReturnsTrue()
    {
        TestEntity entity = new()
        {
            Id = 1,
            Name = "Test"
        };
        DoxDocument doxDocument = new("test", "document", Path.GetTempPath());
        TrackerEntry<TestEntity> trackerEntry = new(entity, doxDocument, EntityState.Unchanged);

        entity.Name = "Modified";
        bool result = trackerEntry.DetectChanges();

        result.Should().BeTrue();
    }

    [Fact]
    public void HavingTrackerEntryWithUnchangedStateAndChangedProperty_WhenDetectChangesIsCalled_ThenChangesStateToModified()
    {
        TestEntity entity = new()
        {
            Id = 1,
            Name = "Test"
        };
        DoxDocument doxDocument = new("test", "document", Path.GetTempPath());
        TrackerEntry<TestEntity> trackerEntry = new(entity, doxDocument, EntityState.Unchanged);

        entity.Name = "Modified";
        trackerEntry.DetectChanges();

        trackerEntry.State.Should().Be(EntityState.Modified);
    }

    [Fact]
    public void HavingTrackerEntryWithModifiedStateAndChangedProperty_WhenDetectChangesIsCalled_ThenStateRemainsModified()
    {
        TestEntity entity = new()
        {
            Id = 1,
            Name = "Test"
        };
        DoxDocument doxDocument = new("test", "document", Path.GetTempPath());
        TrackerEntry<TestEntity> trackerEntry = new(entity, doxDocument, EntityState.Modified);

        entity.Name = "Modified Again";
        trackerEntry.DetectChanges();

        trackerEntry.State.Should().Be(EntityState.Modified);
    }

    [Fact]
    public void HavingTrackerEntryWithMultipleChangedProperties_WhenDetectChangesIsCalled_ThenReturnsTrue()
    {
        TestEntity entity = new()
        {
            Id = 1,
            Name = "Test",
            CreatedDate = DateTime.Today
        };
        DoxDocument doxDocument = new("test", "document", Path.GetTempPath());
        TrackerEntry<TestEntity> trackerEntry = new(entity, doxDocument, EntityState.Unchanged);

        entity.Name = "Modified";
        entity.Id = 2;
        entity.CreatedDate = DateTime.Today.AddDays(1);
        bool result = trackerEntry.DetectChanges();

        result.Should().BeTrue();
    }

    [Fact]
    public void HavingTrackerEntryWithPropertyChangedBackToOriginal_WhenDetectChangesIsCalled_ThenReturnsFalse()
    {
        TestEntity entity = new()
        {
            Id = 1,
            Name = "Test"
        };
        DoxDocument doxDocument = new("test", "document", Path.GetTempPath());
        TrackerEntry<TestEntity> trackerEntry = new(entity, doxDocument, EntityState.Unchanged);

        entity.Name = "Modified";
        trackerEntry.DetectChanges();
        entity.Name = "Test";
        bool result = trackerEntry.DetectChanges();

        result.Should().BeFalse();
    }

    [Fact]
    public void HavingTrackerEntryWithModifiedStateAndPropertyChangedBackToOriginal_WhenDetectChangesIsCalled_ThenChangesStateToUnchanged()
    {
        TestEntity entity = new()
        {
            Id = 1,
            Name = "Test"
        };
        DoxDocument doxDocument = new("test", "document", Path.GetTempPath());
        TrackerEntry<TestEntity> trackerEntry = new(entity, doxDocument, EntityState.Unchanged);

        entity.Name = "Modified";
        trackerEntry.DetectChanges();
        entity.Name = "Test";
        trackerEntry.DetectChanges();

        trackerEntry.State.Should().Be(EntityState.Unchanged);
    }

    [Fact]
    public void HavingTrackerEntryWithChangedValueTypeProperty_WhenDetectChangesIsCalled_ThenDetectsChange()
    {
        TestEntity entity = new()
        {
            Id = 1,
            Name = "Test"
        };
        DoxDocument doxDocument = new("test", "document", Path.GetTempPath());
        TrackerEntry<TestEntity> trackerEntry = new(entity, doxDocument, EntityState.Unchanged);

        entity.Id = 2;
        bool result = trackerEntry.DetectChanges();

        result.Should().BeTrue();
    }

    [Fact]
    public void HavingTrackerEntryWithStringPropertyChangedToNull_WhenDetectChangesIsCalled_ThenDetectsChange()
    {
        TestEntity entity = new()
        {
            Id = 1,
            Name = "Test"
        };
        DoxDocument doxDocument = new("test", "document", Path.GetTempPath());
        TrackerEntry<TestEntity> trackerEntry = new(entity, doxDocument, EntityState.Unchanged);

        entity.Name = null;
        bool result = trackerEntry.DetectChanges();

        result.Should().BeTrue();
    }

    [Fact]
    public void HavingTrackerEntryWithStringPropertyChangedFromNull_WhenDetectChangesIsCalled_ThenDetectsChange()
    {
        TestEntity entity = new()
        {
            Id = 1,
            Name = null
        };
        DoxDocument doxDocument = new("test", "document", Path.GetTempPath());
        TrackerEntry<TestEntity> trackerEntry = new(entity, doxDocument, EntityState.Unchanged);

        entity.Name = "Test";
        bool result = trackerEntry.DetectChanges();

        result.Should().BeTrue();
    }

    [Fact]
    public void HavingTrackerEntryWithChangedDateTimeProperty_WhenDetectChangesIsCalled_ThenDetectsChange()
    {
        DateTime originalDate = DateTime.Today;
        TestEntity entity = new()
        {
            Id = 1,
            Name = "Test",
            CreatedDate = originalDate
        };
        DoxDocument doxDocument = new("test", "document", Path.GetTempPath());
        TrackerEntry<TestEntity> trackerEntry = new(entity, doxDocument, EntityState.Unchanged);

        entity.CreatedDate = originalDate.AddDays(1);
        bool result = trackerEntry.DetectChanges();

        result.Should().BeTrue();
    }

    [Fact]
    public void HavingTrackerEntry_WhenDetectChangesIsCalledMultipleTimes_ThenCanDetectChangesEachTime()
    {
        TestEntity entity = new()
        {
            Id = 1,
            Name = "Test"
        };
        DoxDocument doxDocument = new("test", "document", Path.GetTempPath());
        TrackerEntry<TestEntity> trackerEntry = new(entity, doxDocument, EntityState.Unchanged);

        trackerEntry.DetectChanges().Should().BeFalse();

        entity.Name = "Modified";
        trackerEntry.DetectChanges().Should().BeTrue();

        entity.Id = 2;
        trackerEntry.DetectChanges().Should().BeTrue();
    }
}
