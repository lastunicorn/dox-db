using DustInTheWind.DoxDb.EntityTracking;
using FluentAssertions;

namespace DustInTheWind.DoxDb.Tests.EntityTracking.TrackerEntryTests;

public class AcceptChangesTests
{
    private class TestEntity
    {
        public int Id { get; set; }
        
        public string Name { get; set; }
        
        public DateTime CreatedDate { get; set; }
    }

    [Fact]
    public void HavingTrackerEntryWithModifiedEntity_WhenAcceptChangesIsCalled_ThenChangesAreForgotten()
    {
        TestEntity entity = new()
        {
            Id = 1,
            Name = "Test"
        };
        DoxDocument doxDocument = new("test", "document", Path.GetTempPath());
        TrackerEntry<TestEntity> trackerEntry = new(entity, doxDocument, EntityState.Unchanged);

        entity.Name = "Modified";
        trackerEntry.AcceptChanges();

        trackerEntry.DetectChanges().Should().BeFalse();
    }

    [Fact]
    public void HavingTrackerEntryWithModifiedState_WhenAcceptChangesIsCalled_ThenSetsStateToUnchanged()
    {
        TestEntity entity = new()
        {
            Id = 1,
            Name = "Test"
        };
        DoxDocument doxDocument = new("test", "document", Path.GetTempPath());
        TrackerEntry<TestEntity> trackerEntry = new(entity, doxDocument, EntityState.Modified);

        entity.Name = "Modified";
        trackerEntry.AcceptChanges();

        trackerEntry.State.Should().Be(EntityState.Unchanged);
    }

    [Fact]
    public void HavingTrackerEntryWithModifiedEntity_WhenAcceptChangesIsCalledAfterModification_ThenStateBecomesUnchanged()
    {
        TestEntity entity = new()
        {
            Id = 1,
            Name = "Test"
        };
        DoxDocument doxDocument = new("test", "document", Path.GetTempPath());
        TrackerEntry<TestEntity> trackerEntry = new(entity, doxDocument, EntityState.Unchanged);

        entity.Name = "Modified";
        trackerEntry.AcceptChanges();

        trackerEntry.State.Should().Be(EntityState.Unchanged);
    }

    [Fact]
    public void HavingTrackerEntryWithUnchangedEntity_WhenAcceptChangesIsCalled_ThenStateRemainsUnchanged()
    {
        TestEntity entity = new()
        {
            Id = 1,
            Name = "Test"
        };
        DoxDocument doxDocument = new("test", "document", Path.GetTempPath());
        TrackerEntry<TestEntity> trackerEntry = new(entity, doxDocument, EntityState.Unchanged);

        trackerEntry.AcceptChanges();

        trackerEntry.State.Should().Be(EntityState.Unchanged);
    }

    [Fact]
    public void HavingTrackerEntryWithModifiedEntity_WhenAcceptChangesIsCalledOnModifiedEntity_ThenChangesStateToUnchanged()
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
        trackerEntry.AcceptChanges();

        trackerEntry.State.Should().Be(EntityState.Unchanged);
    }

    [Fact]
    public void HavingTrackerEntryWithAddedEntity_WhenAcceptChangesIsCalled_ThenChangesStateToUnchanged()
    {
        TestEntity entity = new()
        {
            Id = 1,
            Name = "Test"
        };
        DoxDocument doxDocument = new("test", "document", Path.GetTempPath());
        TrackerEntry<TestEntity> trackerEntry = new(entity, doxDocument, EntityState.Added);

        trackerEntry.AcceptChanges();

        trackerEntry.State.Should().Be(EntityState.Unchanged);
    }

    [Fact]
    public void HavingTrackerEntryWithAddedEntity_WhenAcceptChangesIsCalled_ThenUpdatesSnapshot()
    {
        TestEntity entity = new()
        {
            Id = 1,
            Name = "Test"
        };
        DoxDocument doxDocument = new("test", "document", Path.GetTempPath());
        TrackerEntry<TestEntity> trackerEntry = new(entity, doxDocument, EntityState.Added);

        trackerEntry.AcceptChanges();

        entity.Name = "Modified";
        trackerEntry.DetectChanges().Should().BeTrue();
    }

    [Fact]
    public void HavingTrackerEntryWithDeletedEntity_WhenAcceptChangesIsCalled_ThenDoesNotChangeState()
    {
        TestEntity entity = new()
        {
            Id = 1,
            Name = "Test"
        };
        DoxDocument doxDocument = new("test", "document", Path.GetTempPath());
        TrackerEntry<TestEntity> trackerEntry = new(entity, doxDocument, EntityState.Deleted);

        trackerEntry.AcceptChanges();

        trackerEntry.State.Should().Be(EntityState.Deleted);
    }

    [Fact]
    public void HavingTrackerEntryWithDeletedEntity_WhenAcceptChangesIsCalled_ThenDoesNotUpdateSnapshot()
    {
        TestEntity entity = new()
        {
            Id = 1,
            Name = "Test"
        };
        DoxDocument doxDocument = new("test", "document", Path.GetTempPath());
        TrackerEntry<TestEntity> trackerEntry = new(entity, doxDocument, EntityState.Deleted);

        entity.Name = "Modified";
        trackerEntry.AcceptChanges();

        trackerEntry.DetectChanges().Should().BeTrue();
    }

    [Fact]
    public void HavingTrackerEntryWithMultipleChangedProperties_WhenAcceptChangesIsCalled_ThenUpdatesAllProperties()
    {
        TestEntity entity = new()
        {
            Id = 1,
            Name = "Test",
            CreatedDate = DateTime.Today
        };
        DoxDocument doxDocument = new("test", "document", Path.GetTempPath());
        TrackerEntry<TestEntity> trackerEntry = new(entity, doxDocument, EntityState.Unchanged);

        DateTime newDate = DateTime.Today.AddDays(1);
        entity.Id = 2;
        entity.Name = "Modified";
        entity.CreatedDate = newDate;
        trackerEntry.AcceptChanges();

        trackerEntry.DetectChanges().Should().BeFalse();
    }

    [Fact]
    public void HavingTrackerEntry_WhenAcceptChangesIsCalledTwice_ThenWorksCorrectly()
    {
        TestEntity entity = new()
        {
            Id = 1,
            Name = "Test"
        };
        DoxDocument doxDocument = new("test", "document", Path.GetTempPath());
        TrackerEntry<TestEntity> trackerEntry = new(entity, doxDocument, EntityState.Unchanged);

        entity.Name = "Modified1";
        trackerEntry.AcceptChanges();

        entity.Name = "Modified2";
        trackerEntry.AcceptChanges();

        trackerEntry.DetectChanges().Should().BeFalse();
        trackerEntry.State.Should().Be(EntityState.Unchanged);
    }

    [Fact]
    public void HavingTrackerEntryWithPropertySetToNull_WhenAcceptChangesIsCalled_ThenUpdatesSnapshotToNull()
    {
        TestEntity entity = new()
        {
            Id = 1,
            Name = "Test"
        };
        DoxDocument doxDocument = new("test", "document", Path.GetTempPath());
        TrackerEntry<TestEntity> trackerEntry = new(entity, doxDocument, EntityState.Unchanged);

        entity.Name = null;
        trackerEntry.AcceptChanges();

        entity.Name = "NewValue";
        trackerEntry.DetectChanges().Should().BeTrue();
    }

    [Fact]
    public void HavingTrackerEntryWithPropertySetFromNull_WhenAcceptChangesIsCalled_ThenUpdatesSnapshot()
    {
        TestEntity entity = new()
        {
            Id = 1,
            Name = null
        };
        DoxDocument doxDocument = new("test", "document", Path.GetTempPath());
        TrackerEntry<TestEntity> trackerEntry = new(entity, doxDocument, EntityState.Unchanged);

        entity.Name = "Test";
        trackerEntry.AcceptChanges();

        entity.Name = null;
        trackerEntry.DetectChanges().Should().BeTrue();
    }

    [Fact]
    public void HavingTrackerEntryWithAcceptedChanges_WhenEntityIsModifiedAndDetectChangesIsCalled_ThenCanDetectNewChanges()
    {
        TestEntity entity = new()
        {
            Id = 1,
            Name = "Test"
        };
        DoxDocument doxDocument = new("test", "document", Path.GetTempPath());
        TrackerEntry<TestEntity> trackerEntry = new(entity, doxDocument, EntityState.Unchanged);

        entity.Name = "Modified1";
        trackerEntry.AcceptChanges();

        entity.Name = "Modified2";
        bool hasChanges = trackerEntry.DetectChanges();

        hasChanges.Should().BeTrue();
        trackerEntry.State.Should().Be(EntityState.Modified);
    }

    [Fact]
    public void HavingTrackerEntry_WhenAcceptChangesIsCalledMultipleTimesWithoutChanges_ThenStateRemainsUnchanged()
    {
        TestEntity entity = new()
        {
            Id = 1,
            Name = "Test"
        };
        DoxDocument doxDocument = new("test", "document", Path.GetTempPath());
        TrackerEntry<TestEntity> trackerEntry = new(entity, doxDocument, EntityState.Unchanged);

        trackerEntry.AcceptChanges();
        trackerEntry.AcceptChanges();
        trackerEntry.AcceptChanges();

        trackerEntry.State.Should().Be(EntityState.Unchanged);
    }
}
