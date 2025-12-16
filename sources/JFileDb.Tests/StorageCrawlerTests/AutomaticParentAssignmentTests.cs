using DustInTheWind.JFileDb.New;
using DustInTheWind.JFileDb.Tests.Infrastructure;
using FluentAssertions;

namespace DustInTheWind.JFileDb.Tests.StorageCrawlerTests;

public class AutomaticParentAssignmentTests
{
    [Fact]
    public void Open_WhenCrawlingDocuments_ParentIsSetAutomaticallyByCollection()
    {
        // Arrange
        using TemporaryDatabase temporaryDatabase = new();
        temporaryDatabase.CreateMainDocument("issuer");
        temporaryDatabase.CreateChildDocument("emission");
        temporaryDatabase.CreateChildDocument("coin");

        StorageCrawler storageCrawler = new(temporaryDatabase.RootPath);

        // Act
        storageCrawler.Open();

        // Assert
        storageCrawler.Items.Should().ContainSingle();
        
        DocumentMetadata issuer = storageCrawler.Items[0];
        issuer.TypeId.Should().Be("issuer");
        issuer.Parent.Should().BeNull();
        
        issuer.Children.Should().HaveCount(2);
        
        DocumentMetadata emission = issuer.Children.FirstOrDefault(x => x.TypeId == "emission");
        emission.Should().NotBeNull();
        emission.Parent.Should().Be(issuer);
        
        DocumentMetadata coin = issuer.Children.FirstOrDefault(x => x.TypeId == "coin");
        coin.Should().NotBeNull();
        coin.Parent.Should().Be(issuer);
    }
    
    [Fact]
    public void Open_WhenCrawlingNestedDocuments_ParentChainIsSetAutomaticallyByCollections()
    {
        // Arrange
        using TemporaryDatabase temporaryDatabase = new();
        temporaryDatabase.CreateMainDocument("issuer");
        temporaryDatabase.CreateMainDocument("emission", "romania");
        temporaryDatabase.CreateChildDocument("banknote", "romania");

        StorageCrawler storageCrawler = new(temporaryDatabase.RootPath);

        // Act
        storageCrawler.Open();

        // Assert
        DocumentMetadata issuer = storageCrawler.Items[0];
        DocumentMetadata emission = issuer.Children[0];
        DocumentMetadata banknote = emission.Children[0];

        // Verify the entire parent chain was set automatically
        issuer.Parent.Should().BeNull();
        emission.Parent.Should().Be(issuer);
        banknote.Parent.Should().Be(emission);
    }
}