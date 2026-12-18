using LibraTrack.Data;
using LibraTrack.Models;
using NUnit.Framework;

namespace LibraTrack.Tests.Data;

[TestFixture]
public class BorrowingQueriesTests
{
    [Test]
    public void ForUser_ReturnsOnlyBorrowingsForRequestedUserIncludingReturnedOnes()
    {
        // Arrange
        var borrowings = new List<Borrowing>
        {
            new() { BorrowingId = 1, UserId = "user-a", BorrowDate = new DateTime(2026, 1, 10) },
            new() { BorrowingId = 2, UserId = "user-b", BorrowDate = new DateTime(2026, 1, 11) },
            new() { BorrowingId = 3, UserId = "user-a", BorrowDate = new DateTime(2026, 1, 12), ReturnDate = new DateTime(2026, 1, 15) }
        }.AsQueryable();

        // Act
        var result = borrowings.ForUser("user-a").ToList();

        // Assert
        Assert.That(result.Select(b => b.BorrowingId), Is.EquivalentTo(new[] { 1, 3 }));
    }

    [Test]
    public void ForUser_OrdersBorrowingsByBorrowDateDescending()
    {
        // Arrange
        var borrowings = new List<Borrowing>
        {
            new() { BorrowingId = 1, UserId = "user-a", BorrowDate = new DateTime(2026, 1, 10) },
            new() { BorrowingId = 2, UserId = "user-a", BorrowDate = new DateTime(2026, 1, 20) },
            new() { BorrowingId = 3, UserId = "user-a", BorrowDate = new DateTime(2026, 1, 15) }
        }.AsQueryable();

        // Act
        var result = borrowings.ForUser("user-a").ToList();

        // Assert
        Assert.That(result.Select(b => b.BorrowingId), Is.EqualTo(new[] { 2, 3, 1 }));
    }

    [Test]
    public void ForUser_WhenUserHasNoBorrowings_ReturnsEmptySequence()
    {
        // Arrange
        var borrowings = new List<Borrowing>
        {
            new() { BorrowingId = 1, UserId = "user-a", BorrowDate = new DateTime(2026, 1, 10) }
        }.AsQueryable();

        // Act
        var result = borrowings.ForUser("user-without-borrowings").ToList();

        // Assert
        Assert.That(result, Is.Empty);
    }
}
