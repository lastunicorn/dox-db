using DustInTheWind.DoxDb.DoxFileSystem;
using DustInTheWind.DoxDb.Tests.Infrastructure;
using FluentAssertions;

namespace DustInTheWind.DoxDb.Tests.DoxFileSystem.DoxRootDirectoryTests.LabelDirectoryTests;

public sealed class NestedLabelsContainsOneDocumentTests : IDisposable
{
    private readonly TemporaryDatabase temporaryDatabase;
    private readonly DoxRootDirectory doxRootDirectory;

    public NestedLabelsContainsOneDocumentTests()
    {
        temporaryDatabase = new TemporaryDatabase();

        // Arrange
        temporaryDatabase.CreateSubdirectory("label1");
        temporaryDatabase.CreateSubdirectory("label1/label2");

        temporaryDatabase.CreateSubdirectory("label1/label2/customer-jane");
        temporaryDatabase.CreateTextFile("dox-data.json", "label1/label2/customer-jane");

        // Act
        doxRootDirectory = new DoxRootDirectory(temporaryDatabase.RootPath);
    }

    public void Dispose()
    {
        temporaryDatabase?.Dispose();
    }

    [Fact]
    public void Create_NestedLabelsWithDocument_RecognizesCorrectCounts()
    {
        // Assert
        doxRootDirectory.LabelDirectories.Should().ContainSingle();

        doxRootDirectory.DocumentDirectories.Should().BeEmpty();
        doxRootDirectory.DocumentFiles.Should().BeEmpty();
        doxRootDirectory.AttachmentFiles.Should().BeEmpty();
        doxRootDirectory.OrphanFiles.Should().BeEmpty();
    }

    [Fact]
    public void Create_NestedLabelsWithDocument_FirstLabelHasCorrectType()
    {
        // Assert
        DoxDirectory label1 = doxRootDirectory.LabelDirectories[0];

        label1.Should().NotBeNull();
        label1.DirectoryType.Should().Be(DoxDirectoryType.Label);
        label1.Parent.Should().BeNull();
    }

    [Fact]
    public void Create_NestedLabelsWithDocument_FirstLabelContainsNestedLabel()
    {
        // Assert
        DoxDirectory label1 = doxRootDirectory.LabelDirectories[0];

        label1.LabelDirectories.Should().ContainSingle();

        label1.DocumentDirectories.Should().BeEmpty();
        label1.DocumentFiles.Should().BeEmpty();
        label1.AttachmentFiles.Should().BeEmpty();
        label1.OrphanFiles.Should().BeEmpty();
    }

    [Fact]
    public void Create_NestedLabelsWithDocument_SecondLabelHasCorrectProperties()
    {
        // Assert
        DoxDirectory label1 = doxRootDirectory.LabelDirectories[0];
        DoxDirectory label2 = label1.LabelDirectories[0];
        
        label2.Should().NotBeNull();
        label2.DirectoryType.Should().Be(DoxDirectoryType.Label);
        label2.Parent.Should().BeSameAs(label1);
    }

    [Fact]
    public void Create_NestedLabelsWithDocument_SecondLabelContainsDocument()
    {
        // Assert
        DoxDirectory label1 = doxRootDirectory.LabelDirectories[0];
        DoxDirectory label2 = label1.LabelDirectories[0];
        
        label2.DocumentDirectories.Should().ContainSingle();
        label2.DocumentFiles.Should().BeEmpty();
        label2.AttachmentFiles.Should().BeEmpty();
        label2.OrphanFiles.Should().BeEmpty();
        label2.LabelDirectories.Should().BeEmpty();
    }

    [Fact]
    public void Create_NestedLabelsWithDocument_DocumentHasCorrectProperties()
    {
        // Assert
        DoxDirectory label1 = doxRootDirectory.LabelDirectories[0];
        DoxDirectory label2 = label1.LabelDirectories[0];
        DoxDirectory documentDirectory = label2.DocumentDirectories[0];
        
        documentDirectory.Should().NotBeNull();
        documentDirectory.DirectoryType.Should().Be(DoxDirectoryType.Document);
        documentDirectory.DocumentType.Should().Be("customer");
        documentDirectory.Parent.Should().BeSameAs(label2);
    }
}
