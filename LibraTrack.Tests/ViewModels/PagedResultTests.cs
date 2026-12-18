using LibraTrack.ViewModels;
using NUnit.Framework;

namespace LibraTrack.Tests.ViewModels;

[TestFixture]
public class PagedResultTests
{
    [TestCase(0, 10, 0)]
    [TestCase(1, 10, 1)]
    [TestCase(10, 10, 1)]
    [TestCase(11, 10, 2)]
    [TestCase(25, 10, 3)]
    [TestCase(20, 5, 4)]
    public void TotalPages_RoundsUpTotalItemsDividedByPageSize(
        int totalItems,
        int pageSize,
        int expectedPages)
    {
        // Arrange
        var result = new PagedResult<int>
        {
            TotalItems = totalItems,
            PageSize = pageSize
        };

        // Act
        var totalPages = result.TotalPages;

        // Assert
        Assert.That(totalPages, Is.EqualTo(expectedPages));
    }

    [TestCase(1, 0, 10, false, false)]
    [TestCase(1, 25, 10, false, true)]
    [TestCase(2, 25, 10, true, true)]
    [TestCase(3, 25, 10, true, false)]
    [TestCase(4, 25, 10, true, false)]
    public void NavigationFlags_ReflectCurrentPageAndTotalPages(
        int page,
        int totalItems,
        int pageSize,
        bool expectedHasPrevious,
        bool expectedHasNext)
    {
        // Arrange
        var result = new PagedResult<int>
        {
            Page = page,
            PageSize = pageSize,
            TotalItems = totalItems
        };

        // Act
        var hasPrevious = result.HasPrevious;
        var hasNext = result.HasNext;

        // Assert
        Assert.Multiple(() =>
        {
            Assert.That(hasPrevious, Is.EqualTo(expectedHasPrevious));
            Assert.That(hasNext, Is.EqualTo(expectedHasNext));
        });
    }

    [Test]
    public void NewPagedResult_InitializesCollectionsAndOptionalCategory()
    {
        // Arrange & Act
        var result = new PagedResult<int>();

        // Assert
        Assert.Multiple(() =>
        {
            Assert.That(result.Items, Is.Not.Null);
            Assert.That(result.Items, Is.Empty);
            Assert.That(result.Categories, Is.Not.Null);
            Assert.That(result.Categories, Is.Empty);
            Assert.That(result.CategoryId, Is.Null);
        });
    }
}
