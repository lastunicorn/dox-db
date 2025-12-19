using DustInTheWind.DoxDb.DoxFileSystem;
using DustInTheWind.DoxDb.Tests.Infrastructure;
using FluentAssertions;

namespace DustInTheWind.DoxDb.Tests.DoxFileSystem.DoxRootDirectoryTests.LabelDirectoryTests;

public sealed class MultipleLabelsInRootTests : IDisposable
{
    private readonly TemporaryDatabase temporaryDatabase;
    private readonly DoxRootDirectory doxRootDirectory;

    public MultipleLabelsInRootTests()
    {
        temporaryDatabase = new TemporaryDatabase();

        // Arrange
        temporaryDatabase.CreateSubdirectory("customers");
        temporaryDatabase.CreateSubdirectory("customers/customer-john");
        temporaryDatabase.CreateTextFile("dox-data.json", "customers/customer-john");
        
        temporaryDatabase.CreateSubdirectory("orders");
        temporaryDatabase.CreateSubdirectory("orders/order-123");
        temporaryDatabase.CreateTextFile("dox-data.json", "orders/order-123");
        
        temporaryDatabase.CreateSubdirectory("invoices");
        temporaryDatabase.CreateSubdirectory("invoices/invoice-001");
        temporaryDatabase.CreateTextFile("dox-data.json", "invoices/invoice-001");

        // Act
        doxRootDirectory = new DoxRootDirectory(temporaryDatabase.RootPath);
    }

    public void Dispose()
    {
        temporaryDatabase?.Dispose();
    }

    [Fact]
    public void Create_MultipleLabelsInRoot_RecognizesCorrectCounts()
    {
        // Assert
        doxRootDirectory.LabelDirectories.Should().HaveCount(3);

        doxRootDirectory.ChildDocumentDirectories.Should().BeEmpty();
        doxRootDirectory.ChildDocumentFiles.Should().BeEmpty();
        doxRootDirectory.AttachmentFiles.Should().BeEmpty();
        doxRootDirectory.OrphanFiles.Should().BeEmpty();
    }

    [Fact]
    public void Create_MultipleLabelsInRoot_FirstLabelHasCorrectProperties()
    {
        // Assert
        DoxDirectory customersLabel = doxRootDirectory.LabelDirectories[0];

        customersLabel.Should().NotBeNull();
        customersLabel.DirectoryType.Should().Be(DoxDirectoryType.Label);
        customersLabel.Parent.Should().BeNull();
    }

    [Fact]
    public void Create_MultipleLabelsInRoot_SecondLabelHasCorrectProperties()
    {
        // Assert
        DoxDirectory invoicesLabel = doxRootDirectory.LabelDirectories[1];

        invoicesLabel.Should().NotBeNull();
        invoicesLabel.DirectoryType.Should().Be(DoxDirectoryType.Label);
        invoicesLabel.Parent.Should().BeNull();
    }

    [Fact]
    public void Create_MultipleLabelsInRoot_ThirdLabelHasCorrectProperties()
    {
        // Assert
        DoxDirectory ordersLabel = doxRootDirectory.LabelDirectories[2];

        ordersLabel.Should().NotBeNull();
        ordersLabel.DirectoryType.Should().Be(DoxDirectoryType.Label);
        ordersLabel.Parent.Should().BeNull();
    }

    [Fact]
    public void Create_MultipleLabelsInRoot_EachLabelContainsOneDocument()
    {
        // Assert - directories are returned in alphabetical order
        DoxDirectory customersLabel = doxRootDirectory.LabelDirectories[0];
        customersLabel.ChildDocumentDirectories.Should().ContainSingle();
        customersLabel.ChildDocumentDirectories[0].DocumentType.Should().Be("customer");

        DoxDirectory invoicesLabel = doxRootDirectory.LabelDirectories[1];
        invoicesLabel.ChildDocumentDirectories.Should().ContainSingle();
        invoicesLabel.ChildDocumentDirectories[0].DocumentType.Should().Be("invoice");

        DoxDirectory ordersLabel = doxRootDirectory.LabelDirectories[2];
        ordersLabel.ChildDocumentDirectories.Should().ContainSingle();
        ordersLabel.ChildDocumentDirectories[0].DocumentType.Should().Be("order");
    }
}
