using DustInTheWind.DoxDb.EntityTracking;
using FluentAssertions;

namespace DustInTheWind.DoxDb.Tests.EntityTracking.TrackerEntryTests;

public class StateTests
{
    private class TestEntity
    {
        public int Id { get; set; }

        public string Name { get; set; }
    }

    [Fact]
    public void HavingTrackerEntryWithUnchangedState_WhenStateIsChangedToModified_ThenStateBecomesModified()
    {
        TestEntity entity = new()
        {
            Id = 1,
            Name = "Test"
        };
        DoxDocument doxDocument = new("test", "document", Path.GetTempPath());
        TrackerEntry<TestEntity> trackerEntry = new(entity, doxDocument, EntityState.Unchanged);

        trackerEntry.State = EntityState.Modified;

        trackerEntry.State.Should().Be(EntityState.Modified);
    }

    [Fact]
    public void HavingTrackerEntryWithUnchangedState_WhenStateIsChangedToAdded_ThenStateBecomesAdded()
    {
        TestEntity entity = new()
        {
            Id = 1,
            Name = "Test"
        };
        DoxDocument doxDocument = new("test", "document", Path.GetTempPath());
        TrackerEntry<TestEntity> trackerEntry = new(entity, doxDocument, EntityState.Unchanged);

        trackerEntry.State = EntityState.Added;

        trackerEntry.State.Should().Be(EntityState.Added);
    }

    [Fact]
    public void HavingTrackerEntryWithUnchangedState_WhenStateIsChangedToDeleted_ThenStateBecomesDeleted()
    {
        TestEntity entity = new()
        {
            Id = 1,
            Name = "Test"
        };
        DoxDocument doxDocument = new("test", "document", Path.GetTempPath());
        TrackerEntry<TestEntity> trackerEntry = new(entity, doxDocument, EntityState.Unchanged);

        trackerEntry.State = EntityState.Deleted;

        trackerEntry.State.Should().Be(EntityState.Deleted);
    }

    [Fact]
    public void HavingTrackerEntryWithUnchangedState_WhenPropertyIsChangedAndDetectChangesIsCalled_ThenStateBecomesModified()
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
    public void HavingTrackerEntryWithModifiedState_WhenChangesAreRevertedAndDetectChangesIsCalled_ThenStateBecomesUnchanged()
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
    public void HavingTrackerEntryWithAddedState_WhenPropertyIsChangedAndDetectChangesIsCalled_ThenStateRemainsAdded()
    {
        TestEntity entity = new()
        {
            Id = 1,
            Name = "Test"
        };
        DoxDocument doxDocument = new("test", "document", Path.GetTempPath());
        TrackerEntry<TestEntity> trackerEntry = new(entity, doxDocument, EntityState.Added);

        entity.Name = "Modified";
        trackerEntry.DetectChanges();

        trackerEntry.State.Should().Be(EntityState.Added);
    }

    [Fact]
    public void HavingTrackerEntryWithDeletedState_WhenPropertyIsChangedAndDetectChangesIsCalled_ThenStateRemainsDeleted()
    {
        TestEntity entity = new()
        {
            Id = 1,
            Name = "Test"
        };
        DoxDocument doxDocument = new("test", "document", Path.GetTempPath());
        TrackerEntry<TestEntity> trackerEntry = new(entity, doxDocument, EntityState.Deleted);

        entity.Name = "Modified";
        trackerEntry.DetectChanges();

        trackerEntry.State.Should().Be(EntityState.Deleted);
    }

    [Fact]
    public void HavingTrackerEntryWithModifiedState_WhenAcceptChangesIsCalled_ThenStateBecomesUnchanged()
    {
        TestEntity entity = new()
        {
            Id = 1,
            Name = "Test"
        };
        DoxDocument doxDocument = new("test", "document", Path.GetTempPath());
        TrackerEntry<TestEntity> trackerEntry = new(entity, doxDocument, EntityState.Modified);

        trackerEntry.AcceptChanges();

        trackerEntry.State.Should().Be(EntityState.Unchanged);
    }

    [Fact]
    public void HavingTrackerEntryWithDeletedState_WhenAcceptChangesIsCalled_ThenStateRemainsDeleted()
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
    public void HavingTrackerEntryWithAddedState_WhenGoingThroughFullLifecycle_ThenStateTransitionsCorrectly()
    {
        TestEntity entity = new()
        {
            Id = 1,
            Name = "Test"
        };
        DoxDocument doxDocument = new("test", "document", Path.GetTempPath());
        TrackerEntry<TestEntity> trackerEntry = new(entity, doxDocument, EntityState.Added);

        trackerEntry.State.Should().Be(EntityState.Added);

        trackerEntry.AcceptChanges();
        trackerEntry.State.Should().Be(EntityState.Unchanged);

        entity.Name = "Modified";
        trackerEntry.DetectChanges();
        trackerEntry.State.Should().Be(EntityState.Modified);

        trackerEntry.AcceptChanges();
        trackerEntry.State.Should().Be(EntityState.Unchanged);

        trackerEntry.State = EntityState.Deleted;
        trackerEntry.State.Should().Be(EntityState.Deleted);
    }

    [Fact]
    public void HavingTrackerEntryWithModifiedState_WhenStateIsManuallySetToUnchanged_ThenStateBecomesUnchanged()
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
        trackerEntry.State = EntityState.Unchanged;

        trackerEntry.State.Should().Be(EntityState.Unchanged);
    }

    [Fact]
    public void HavingTrackerEntryWithModifiedEntity_WhenStateIsManuallySetToUnchanged_ThenSnapshotIsNotAffected()
    {
        TestEntity entity = new()
        {
            Id = 1,
            Name = "Test"
        };
        DoxDocument doxDocument = new("test", "document", Path.GetTempPath());
        TrackerEntry<TestEntity> trackerEntry = new(entity, doxDocument, EntityState.Unchanged);

        entity.Name = "Modified";
        trackerEntry.State = EntityState.Unchanged;

        bool hasChanges = trackerEntry.DetectChanges();
        hasChanges.Should().BeTrue();
        trackerEntry.State.Should().Be(EntityState.Modified);
    }

    [Fact]
    public void HavingTrackerEntryWithUnchangedState_WhenStateIsChangedToAllPossibleStates_ThenAllTransitionsSucceed()
    {
        TestEntity entity = new()
        {
            Id = 1,
            Name = "Test"
        };
        DoxDocument doxDocument = new("test", "document", Path.GetTempPath());
        TrackerEntry<TestEntity> trackerEntry = new(entity, doxDocument, EntityState.Unchanged);

        trackerEntry.State = EntityState.Added;
        trackerEntry.State.Should().Be(EntityState.Added);

        trackerEntry.State = EntityState.Modified;
        trackerEntry.State.Should().Be(EntityState.Modified);

        trackerEntry.State = EntityState.Deleted;
        trackerEntry.State.Should().Be(EntityState.Deleted);

        trackerEntry.State = EntityState.Unchanged;
        trackerEntry.State.Should().Be(EntityState.Unchanged);
    }
}
