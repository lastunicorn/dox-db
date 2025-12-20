using DustInTheWind.DoxDb.EntityTracking;
using FluentAssertions;

namespace DustInTheWind.DoxDb.Tests.EntityTracking.TrackerEntryTests;

public class ConstructorTests
{
    private class TestEntity
    {
        public int Id { get; set; }

        public string Name { get; set; }
    }

    [Fact]
    public void HavingNullEntity_WhenConstructorIsCalled_ThenThrowsArgumentNullException()
    {
        DoxDocument doxDocument = new("test", "document", Path.GetTempPath());

        Action action = () => new TrackerEntry<TestEntity>(null, doxDocument);

        action.Should().Throw<ArgumentNullException>()
            .WithMessage("*entity*");
    }

    [Fact]
    public void HavingNullDoxDocument_WhenConstructorIsCalled_ThenThrowsArgumentNullException()
    {
        TestEntity entity = new();

        Action action = () => new TrackerEntry<TestEntity>(entity, null);

        action.Should().Throw<ArgumentNullException>()
            .WithMessage("*doxDocument*");
    }

    [Fact]
    public void HavingInvalidState_WhenConstructorIsCalled_ThenThrowsInvalidEnumArgumentException()
    {
        TestEntity entity = new();
        DoxDocument doxDocument = new("test", "document", Path.GetTempPath());
        EntityState invalidState = (EntityState)999;

        Action action = () => new TrackerEntry<TestEntity>(entity, doxDocument, invalidState);

        action.Should().Throw<System.ComponentModel.InvalidEnumArgumentException>()
            .WithMessage("*state*");
    }

    [Fact]
    public void HavingValidParameters_WhenConstructorIsCalled_ThenStoresEntity()
    {
        TestEntity entity = new()
        {
            Id = 1,
            Name = "Test"
        };
        DoxDocument doxDocument = new("test", "document", Path.GetTempPath());

        TrackerEntry<TestEntity> trackerEntry = new(entity, doxDocument);

        trackerEntry.Entity.Should().BeSameAs(entity);
    }

    [Fact]
    public void HavingValidParameters_WhenConstructorIsCalled_ThenStoresDoxDocument()
    {
        TestEntity entity = new();
        DoxDocument doxDocument = new("test", "document", Path.GetTempPath());

        TrackerEntry<TestEntity> trackerEntry = new(entity, doxDocument);

        trackerEntry.DoxDocument.Should().BeSameAs(doxDocument);
    }

    [Fact]
    public void HavingNoStateParameter_WhenConstructorIsCalled_ThenDefaultsToUnchanged()
    {
        TestEntity entity = new();
        DoxDocument doxDocument = new("test", "document", Path.GetTempPath());

        TrackerEntry<TestEntity> trackerEntry = new(entity, doxDocument);

        trackerEntry.State.Should().Be(EntityState.Unchanged);
    }

    [Fact]
    public void HavingUnchangedState_WhenConstructorIsCalled_ThenDoesNotDetectChanges()
    {
        TestEntity entity = new()
        {
            Id = 1,
            Name = "Test"
        };
        DoxDocument doxDocument = new("test", "document", Path.GetTempPath());

        TrackerEntry<TestEntity> trackerEntry = new(entity, doxDocument, EntityState.Unchanged);

        trackerEntry.DetectChanges().Should().BeFalse();
    }

    [Fact]
    public void HavingModifiedState_WhenConstructorIsCalled_ThenTakesSnapshot()
    {
        TestEntity entity = new()
        {
            Id = 1,
            Name = "Test"
        };
        DoxDocument doxDocument = new("test", "document", Path.GetTempPath());

        TrackerEntry<TestEntity> trackerEntry = new(entity, doxDocument, EntityState.Modified);

        trackerEntry.DetectChanges().Should().BeFalse();
    }

    [Fact]
    public void HavingDeletedState_WhenConstructorIsCalled_ThenTakesSnapshot()
    {
        TestEntity entity = new()
        {
            Id = 1,
            Name = "Test"
        };
        DoxDocument doxDocument = new("test", "document", Path.GetTempPath());

        TrackerEntry<TestEntity> trackerEntry = new(entity, doxDocument, EntityState.Deleted);

        entity.Name = "Modified";
        trackerEntry.DetectChanges().Should().BeTrue();
    }

    [Fact]
    public void HavingAddedState_WhenConstructorIsCalled_ThenDoesNotTakeSnapshot()
    {
        TestEntity entity = new()
        {
            Id = 1,
            Name = "Test"
        };
        DoxDocument doxDocument = new("test", "document", Path.GetTempPath());

        TrackerEntry<TestEntity> trackerEntry = new(entity, doxDocument, EntityState.Added);

        entity.Name = "Modified";
        trackerEntry.DetectChanges().Should().BeTrue();
    }

    [Fact]
    public void HavingStateParameter_WhenConstructorIsCalled_ThenStoresState()
    {
        TestEntity entity = new();
        DoxDocument doxDocument = new("test", "document", Path.GetTempPath());

        TrackerEntry<TestEntity> trackerEntry = new(entity, doxDocument, EntityState.Added);

        trackerEntry.State.Should().Be(EntityState.Added);
    }

    [Fact]
    public void HavingEntityWithReadOnlyProperty_WhenConstructorIsCalled_ThenIgnoresIt()
    {
        EntityWithReadOnlyProperty entity = new();
        DoxDocument doxDocument = new("test", "document", Path.GetTempPath());

        TrackerEntry<EntityWithReadOnlyProperty> trackerEntry = new(entity, doxDocument);

        entity.Id = 999;
        trackerEntry.DetectChanges().Should().BeTrue();
    }

    [Fact]
    public void HavingEntityWithWriteOnlyProperty_WhenConstructorIsCalled_ThenIgnoresIt()
    {
        EntityWithWriteOnlyProperty entity = new();
        DoxDocument doxDocument = new("test", "document", Path.GetTempPath());

        TrackerEntry<EntityWithWriteOnlyProperty> trackerEntry = new(entity, doxDocument);

        entity.Id = 999;
        trackerEntry.DetectChanges().Should().BeTrue();
    }

    [Fact]
    public void HavingEntityWithNullProperty_WhenConstructorIsCalled_ThenCanDetectChange()
    {
        TestEntity entity = new()
        {
            Id = 1,
            Name = null
        };
        DoxDocument doxDocument = new("test", "document", Path.GetTempPath());

        TrackerEntry<TestEntity> trackerEntry = new(entity, doxDocument);

        entity.Name = "Changed";
        trackerEntry.DetectChanges().Should().BeTrue();
    }

    private class EntityWithReadOnlyProperty
    {
        public int Id { get; set; }

        public string ReadOnlyProperty => "ReadOnly";
    }

    private class EntityWithWriteOnlyProperty
    {
        private string writeOnlyValue;

        public int Id { get; set; }

        public string WriteOnlyProperty { set => writeOnlyValue = value; }
    }
}
