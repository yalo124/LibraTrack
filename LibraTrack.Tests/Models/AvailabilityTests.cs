using LibraTrack.Models;
using NUnit.Framework;

namespace LibraTrack.Tests.Models;

[TestFixture]
public class AvailabilityTests
{
    [TestCase(CopyStatus.Available, AvailabilityLevel.Green)]
    [TestCase(CopyStatus.Reserved, AvailabilityLevel.Orange)]
    [TestCase(CopyStatus.Borrowed, AvailabilityLevel.Red)]
    [TestCase((CopyStatus)99, AvailabilityLevel.Red)]
    public void GetAvailability_ForBookCopy_MapsStatusToExpectedLevel(
        CopyStatus status,
        AvailabilityLevel expectedLevel)
    {
        // Arrange
        var copy = new BookCopy { Status = status };

        // Act
        var result = copy.GetAvailability();

        // Assert
        Assert.That(result, Is.EqualTo(expectedLevel));
    }

    [TestCase(AvailabilityLevel.Green, "text-bg-success")]
    [TestCase(AvailabilityLevel.Orange, "text-bg-warning")]
    [TestCase(AvailabilityLevel.Red, "text-bg-danger")]
    [TestCase((AvailabilityLevel)99, "text-bg-danger")]
    public void BadgeClass_ReturnsBootstrapClassForLevel(
        AvailabilityLevel level,
        string expectedClass)
    {
        // Arrange
        var availabilityLevel = level;

        // Act
        var result = availabilityLevel.BadgeClass();

        // Assert
        Assert.That(result, Is.EqualTo(expectedClass));
    }

    [Test]
    public void GetAvailability_ForBookWithNoCopies_ReturnsRedNoCopiesState()
    {
        // Arrange
        var book = new Book();

        // Act
        var result = book.GetAvailability();

        // Assert
        Assert.Multiple(() =>
        {
            Assert.That(result.Level, Is.EqualTo(AvailabilityLevel.Red));
            Assert.That(result.AvailableCount, Is.Zero);
            Assert.That(result.TotalCopies, Is.Zero);
            Assert.That(result.HasNoCopies, Is.True);
            Assert.That(result.Message(), Is.EqualTo("No copies"));
        });
    }

    [Test]
    public void GetAvailability_WhenAllCopiesAreDeleted_ReturnsRedNoCopiesState()
    {
        // Arrange
        var book = new Book
        {
            Copies =
            [
                new BookCopy { Status = CopyStatus.Available, IsDeleted = true },
                new BookCopy { Status = CopyStatus.Borrowed, IsDeleted = true }
            ]
        };

        // Act
        var result = book.GetAvailability();

        // Assert
        Assert.Multiple(() =>
        {
            Assert.That(result.Level, Is.EqualTo(AvailabilityLevel.Red));
            Assert.That(result.AvailableCount, Is.Zero);
            Assert.That(result.TotalCopies, Is.Zero);
            Assert.That(result.HasNoCopies, Is.True);
            Assert.That(result.Message(), Is.EqualTo("No copies"));
        });
    }

    [Test]
    public void GetAvailability_WithAtLeastOneAvailableCopy_ReturnsGreenAndCountsOnlyNonDeletedCopies()
    {
        // Arrange
        var book = new Book
        {
            Copies =
            [
                new BookCopy { Status = CopyStatus.Available },
                new BookCopy { Status = CopyStatus.Available },
                new BookCopy { Status = CopyStatus.Reserved },
                new BookCopy { Status = CopyStatus.Borrowed },
                new BookCopy { Status = CopyStatus.Available, IsDeleted = true }
            ]
        };

        // Act
        var result = book.GetAvailability();

        // Assert
        Assert.Multiple(() =>
        {
            Assert.That(result.Level, Is.EqualTo(AvailabilityLevel.Green));
            Assert.That(result.AvailableCount, Is.EqualTo(2));
            Assert.That(result.TotalCopies, Is.EqualTo(4));
            Assert.That(result.HasNoCopies, Is.False);
            Assert.That(result.Message(), Is.EqualTo("2 of 4 available"));
        });
    }

    [Test]
    public void GetAvailability_WithReservedCopyButNoAvailableCopy_ReturnsOrangeRegardlessOfBorrowedCopies()
    {
        // Arrange
        var book = new Book
        {
            Copies =
            [
                new BookCopy { Status = CopyStatus.Reserved },
                new BookCopy { Status = CopyStatus.Borrowed },
                new BookCopy { Status = CopyStatus.Available, IsDeleted = true }
            ]
        };

        // Act
        var result = book.GetAvailability();

        // Assert
        Assert.Multiple(() =>
        {
            Assert.That(result.Level, Is.EqualTo(AvailabilityLevel.Orange));
            Assert.That(result.AvailableCount, Is.Zero);
            Assert.That(result.TotalCopies, Is.EqualTo(2));
            Assert.That(result.HasNoCopies, Is.False);
            Assert.That(result.Message(), Is.EqualTo("Reserved"));
        });
    }

    [Test]
    public void GetAvailability_WhenAllRemainingCopiesAreBorrowed_ReturnsRedAllBorrowedState()
    {
        // Arrange
        var book = new Book
        {
            Copies =
            [
                new BookCopy { Status = CopyStatus.Borrowed },
                new BookCopy { Status = CopyStatus.Borrowed }
            ]
        };

        // Act
        var result = book.GetAvailability();

        // Assert
        Assert.Multiple(() =>
        {
            Assert.That(result.Level, Is.EqualTo(AvailabilityLevel.Red));
            Assert.That(result.AvailableCount, Is.Zero);
            Assert.That(result.TotalCopies, Is.EqualTo(2));
            Assert.That(result.HasNoCopies, Is.False);
            Assert.That(result.Message(), Is.EqualTo("All copies borrowed"));
        });
    }
}
