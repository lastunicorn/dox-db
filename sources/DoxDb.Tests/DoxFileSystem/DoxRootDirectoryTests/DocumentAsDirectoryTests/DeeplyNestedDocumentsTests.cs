using DustInTheWind.DoxDb.DoxFileSystem;
using DustInTheWind.DoxDb.Tests.Infrastructure;
using FluentAssertions;

namespace DustInTheWind.DoxDb.Tests.DoxFileSystem.DoxRootDirectoryTests.DocumentAsDirectoryTests;

public sealed class DeeplyNestedDocumentsTests : IDisposable
{
    private readonly TemporaryDatabase temporaryDatabase;
    private readonly DoxRootDirectory doxRootDirectory;

    public DeeplyNestedDocumentsTests()
    {
        temporaryDatabase = new TemporaryDatabase();

        temporaryDatabase.CreateSubdirectory("customer-john");
        temporaryDatabase.CreateTextFile("dox-data.json", "customer-john");
        
        temporaryDatabase.CreateSubdirectory("customer-john/order-123");
        temporaryDatabase.CreateTextFile("dox-data.json", "customer-john/order-123");
        
        temporaryDatabase.CreateSubdirectory("customer-john/order-123/shipment-456");
        temporaryDatabase.CreateTextFile("dox-data.json", "customer-john/order-123/shipment-456");
        
        temporaryDatabase.CreateSubdirectory("customer-john/order-123/shipment-456/package-789");
        temporaryDatabase.CreateTextFile("dox-data.json", "customer-john/order-123/shipment-456/package-789");

        doxRootDirectory = new DoxRootDirectory(temporaryDatabase.RootPath);
    }

    public void Dispose()
    {
        temporaryDatabase?.Dispose();
    }

    [Fact]
    public void Create_DeeplyNestedDocuments_RecognizesCorrectCountsAtRoot()
    {
        doxRootDirectory.ChildDocumentDirectories.Should().ContainSingle();

        doxRootDirectory.ChildDocumentFiles.Should().BeEmpty();
        doxRootDirectory.AttachmentFiles.Should().BeEmpty();
        doxRootDirectory.OrphanFiles.Should().BeEmpty();
        doxRootDirectory.LabelDirectories.Should().BeEmpty();
    }

    [Fact]
    public void Create_DeeplyNestedDocuments_FirstLevelDocumentIsRecognized()
    {
        DoxDirectory customerDirectory = doxRootDirectory.ChildDocumentDirectories[0];
        
        customerDirectory.DirectoryType.Should().Be(DoxDirectoryType.Document);
        customerDirectory.DocumentType.Should().Be("customer");
        customerDirectory.Parent.Should().BeNull();
    }

    [Fact]
    public void Create_DeeplyNestedDocuments_SecondLevelDocumentIsRecognized()
    {
        DoxDirectory customerDirectory = doxRootDirectory.ChildDocumentDirectories[0];
        
        customerDirectory.ChildDocumentDirectories.Should().ContainSingle();
        
        DoxDirectory orderDirectory = customerDirectory.ChildDocumentDirectories[0];
        orderDirectory.DirectoryType.Should().Be(DoxDirectoryType.Document);
        orderDirectory.DocumentType.Should().Be("order");
        orderDirectory.Parent.Should().Be(customerDirectory);
    }

    [Fact]
    public void Create_DeeplyNestedDocuments_ThirdLevelDocumentIsRecognized()
    {
        DoxDirectory customerDirectory = doxRootDirectory.ChildDocumentDirectories[0];
        DoxDirectory orderDirectory = customerDirectory.ChildDocumentDirectories[0];
        
        orderDirectory.ChildDocumentDirectories.Should().ContainSingle();
        
        DoxDirectory shipmentDirectory = orderDirectory.ChildDocumentDirectories[0];
        shipmentDirectory.DirectoryType.Should().Be(DoxDirectoryType.Document);
        shipmentDirectory.DocumentType.Should().Be("shipment");
        shipmentDirectory.Parent.Should().Be(orderDirectory);
    }

    [Fact]
    public void Create_DeeplyNestedDocuments_FourthLevelDocumentIsRecognized()
    {
        DoxDirectory customerDirectory = doxRootDirectory.ChildDocumentDirectories[0];
        DoxDirectory orderDirectory = customerDirectory.ChildDocumentDirectories[0];
        DoxDirectory shipmentDirectory = orderDirectory.ChildDocumentDirectories[0];
        
        shipmentDirectory.ChildDocumentDirectories.Should().ContainSingle();
        
        DoxDirectory packageDirectory = shipmentDirectory.ChildDocumentDirectories[0];
        packageDirectory.DirectoryType.Should().Be(DoxDirectoryType.Document);
        packageDirectory.DocumentType.Should().Be("package");
        packageDirectory.Parent.Should().Be(shipmentDirectory);
    }

    [Fact]
    public void Create_DeeplyNestedDocuments_DeepestLevelHasNoChildren()
    {
        DoxDirectory customerDirectory = doxRootDirectory.ChildDocumentDirectories[0];
        DoxDirectory orderDirectory = customerDirectory.ChildDocumentDirectories[0];
        DoxDirectory shipmentDirectory = orderDirectory.ChildDocumentDirectories[0];
        DoxDirectory packageDirectory = shipmentDirectory.ChildDocumentDirectories[0];
        
        packageDirectory.ChildDocumentDirectories.Should().BeEmpty();
        packageDirectory.ChildDocumentFiles.Should().BeEmpty();
        packageDirectory.AttachmentFiles.Should().BeEmpty();
        packageDirectory.OrphanFiles.Should().BeEmpty();
        packageDirectory.LabelDirectories.Should().BeEmpty();
    }
}
