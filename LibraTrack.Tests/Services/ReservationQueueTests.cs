using LibraTrack.Models;
using LibraTrack.Services;
using LibraTrack.Tests.TestHelpers;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;

namespace LibraTrack.Tests.Services;

[TestFixture]
public class ReservationQueueTests
{
    private const int BookId = 9001;
    private const int OtherBookId = 9002;

    [Test]
    public async Task PassCopyOnAsync_WhenNoPendingReservationsForBook_MarksCopyAvailableAndCreatesNoNotification()
    {
        // Arrange
        using var context = TestDbContextFactory.Create();
        var book = CreateBook(BookId, "Clean Code");
        var otherBook = CreateBook(OtherBookId, "The Pragmatic Programmer");
        var copy = CreateCopy(book, CopyStatus.Borrowed);

        context.Books.AddRange(book, otherBook);
        context.BookCopies.Add(copy);
        context.Reservations.Add(new Reservation
        {
            BookId = OtherBookId,
            UserId = "other-book-user",
            Status = ReservationStatus.Pending,
            ReservedDate = DateTime.Now.AddHours(-1),
            QueuePosition = 1
        });
        await context.SaveChangesAsync();

        var queue = new ReservationQueue(context);

        // Act
        await queue.PassCopyOnAsync(copy);
        await context.SaveChangesAsync();

        // Assert
        context.ChangeTracker.Clear();
        var savedCopy = await context.BookCopies.AsNoTracking().SingleAsync(c => c.CopyId == copy.CopyId);
        var notifications = await context.Notifications.AsNoTracking().ToListAsync();

        Assert.Multiple(() =>
        {
            Assert.That(savedCopy.Status, Is.EqualTo(CopyStatus.Available));
            Assert.That(notifications, Is.Empty);
        });
    }

    [Test]
    public async Task PassCopyOnAsync_WithPendingReservation_AssignsOldestReservationAndCreatesPickupNotification()
    {
        // Arrange
        using var context = TestDbContextFactory.Create();
        var book = CreateBook(BookId, "Clean Code");
        var copy = CreateCopy(book, CopyStatus.Borrowed, branch: "Main");
        var oldest = new Reservation
        {
            BookId = BookId,
            UserId = "oldest-user",
            Status = ReservationStatus.Pending,
            ReservedDate = DateTime.Now.AddHours(-2),
            QueuePosition = 1
        };
        var newer = new Reservation
        {
            BookId = BookId,
            UserId = "newer-user",
            Status = ReservationStatus.Pending,
            ReservedDate = DateTime.Now.AddHours(-1),
            QueuePosition = 2
        };

        context.Books.Add(book);
        context.BookCopies.Add(copy);
        context.Reservations.AddRange(oldest, newer);
        await context.SaveChangesAsync();

        var queue = new ReservationQueue(context);

        // Act
        var before = DateTime.Now;
        await queue.PassCopyOnAsync(copy);
        var after = DateTime.Now;
        await context.SaveChangesAsync();

        // Assert
        context.ChangeTracker.Clear();
        var reservations = await context.Reservations.AsNoTracking()
            .Where(r => r.BookId == BookId)
            .OrderBy(r => r.ReservedDate)
            .ToListAsync();
        var first = reservations[0];
        var second = reservations[1];
        var savedCopy = await context.BookCopies.AsNoTracking().SingleAsync(c => c.CopyId == copy.CopyId);
        var notification = await context.Notifications.AsNoTracking().SingleAsync();

        Assert.Multiple(() =>
        {
            Assert.That(savedCopy.Status, Is.EqualTo(CopyStatus.Reserved));

            Assert.That(first.Status, Is.EqualTo(ReservationStatus.OnHold));
            Assert.That(first.CopyId, Is.EqualTo(copy.CopyId));
            Assert.That(first.QueuePosition, Is.Null);
            Assert.That(first.ExpiryDate, Is.Not.Null);
            Assert.That(first.ExpiryDate!.Value, Is.InRange(before.AddDays(1), after.AddDays(1)));

            Assert.That(second.Status, Is.EqualTo(ReservationStatus.Pending));
            Assert.That(second.CopyId, Is.Null);
            Assert.That(second.QueuePosition, Is.EqualTo(1));

            Assert.That(notification.UserId, Is.EqualTo("oldest-user"));
            Assert.That(notification.Type, Is.EqualTo(Notification_Type.Reservation));
            Assert.That(notification.IsRead, Is.False);
            Assert.That(notification.CreatedDate, Is.InRange(before, after));
            Assert.That(notification.Message, Is.EqualTo(
                $"\"{book.Title}\" is ready for you. Pick it up at Main by {first.ExpiryDate:MMM d}."));
        });
    }

    [Test]
    public async Task PassCopyOnAsync_WithSeveralWaitingUsers_AdvancesEveryQueuePositionBehindTheRecipient()
    {
        // Arrange
        using var context = TestDbContextFactory.Create();
        var book = CreateBook(BookId);
        var copy = CreateCopy(book, CopyStatus.Borrowed);
        var first = CreatePendingReservation(BookId, "first", DateTime.Now.AddHours(-3), 1);
        var second = CreatePendingReservation(BookId, "second", DateTime.Now.AddHours(-2), 2);
        var third = CreatePendingReservation(BookId, "third", DateTime.Now.AddHours(-1), 3);

        context.Books.Add(book);
        context.BookCopies.Add(copy);
        context.Reservations.AddRange(first, second, third);
        await context.SaveChangesAsync();

        var queue = new ReservationQueue(context);

        // Act
        await queue.PassCopyOnAsync(copy);
        await context.SaveChangesAsync();

        // Assert
        context.ChangeTracker.Clear();
        var reservations = await context.Reservations.AsNoTracking()
            .Where(r => r.BookId == BookId)
            .OrderBy(r => r.ReservedDate)
            .ToListAsync();

        Assert.Multiple(() =>
        {
            Assert.That(reservations[0].Status, Is.EqualTo(ReservationStatus.OnHold));
            Assert.That(reservations[0].QueuePosition, Is.Null);
            Assert.That(reservations[1].Status, Is.EqualTo(ReservationStatus.Pending));
            Assert.That(reservations[1].QueuePosition, Is.EqualTo(1));
            Assert.That(reservations[2].Status, Is.EqualTo(ReservationStatus.Pending));
            Assert.That(reservations[2].QueuePosition, Is.EqualTo(2));
        });
    }

    [Test]
    public async Task PassCopyOnAsync_OnlyConsidersPendingReservationsForTheSameBook()
    {
        // Arrange
        using var context = TestDbContextFactory.Create();
        var book = CreateBook(BookId, "Clean Code");
        var otherBook = CreateBook(OtherBookId, "Other Book");
        var copy = CreateCopy(book, CopyStatus.Borrowed);

        var otherBookPending = CreatePendingReservation(OtherBookId, "other-book-user", DateTime.Now.AddHours(-4), 1);
        var approvedSameBook = new Reservation
        {
            BookId = BookId,
            UserId = "approved-user",
            Status = ReservationStatus.Approved,
            ReservedDate = DateTime.Now.AddHours(-3),
            QueuePosition = null
        };
        var nextSameBook = CreatePendingReservation(BookId, "next-user", DateTime.Now.AddHours(-2), 1);
        var lastSameBook = CreatePendingReservation(BookId, "last-user", DateTime.Now.AddHours(-1), 2);

        context.Books.AddRange(book, otherBook);
        context.BookCopies.Add(copy);
        context.Reservations.AddRange(otherBookPending, approvedSameBook, nextSameBook, lastSameBook);
        await context.SaveChangesAsync();

        var queue = new ReservationQueue(context);

        // Act
        await queue.PassCopyOnAsync(copy);
        await context.SaveChangesAsync();

        // Assert
        context.ChangeTracker.Clear();
        var reservations = await context.Reservations.AsNoTracking().ToDictionaryAsync(r => r.ReservationId);
        var notification = await context.Notifications.AsNoTracking().SingleAsync();

        Assert.Multiple(() =>
        {
            Assert.That(reservations[otherBookPending.ReservationId].Status, Is.EqualTo(ReservationStatus.Pending));
            Assert.That(reservations[otherBookPending.ReservationId].CopyId, Is.Null);
            Assert.That(reservations[otherBookPending.ReservationId].QueuePosition, Is.EqualTo(1));

            Assert.That(reservations[approvedSameBook.ReservationId].Status, Is.EqualTo(ReservationStatus.Approved));
            Assert.That(reservations[approvedSameBook.ReservationId].CopyId, Is.Null);

            Assert.That(reservations[nextSameBook.ReservationId].Status, Is.EqualTo(ReservationStatus.OnHold));
            Assert.That(reservations[nextSameBook.ReservationId].CopyId, Is.EqualTo(copy.CopyId));
            Assert.That(reservations[nextSameBook.ReservationId].QueuePosition, Is.Null);

            Assert.That(reservations[lastSameBook.ReservationId].Status, Is.EqualTo(ReservationStatus.Pending));
            Assert.That(reservations[lastSameBook.ReservationId].QueuePosition, Is.EqualTo(1));

            Assert.That(notification.UserId, Is.EqualTo("next-user"));
            Assert.That(notification.Type, Is.EqualTo(Notification_Type.Reservation));
        });
    }

    [Test]
    public async Task PassCopyOnAsync_WhenBranchIsMissing_UsesLibraryFallbackInNotification()
    {
        // Arrange
        using var context = TestDbContextFactory.Create();
        var book = CreateBook(BookId, "Clean Code");
        var copy = CreateCopy(book, CopyStatus.Borrowed, branch: null);
        var pending = CreatePendingReservation(BookId, "waiting-user", DateTime.Now.AddHours(-1), 1);

        context.Books.Add(book);
        context.BookCopies.Add(copy);
        context.Reservations.Add(pending);
        await context.SaveChangesAsync();

        var queue = new ReservationQueue(context);

        // Act
        await queue.PassCopyOnAsync(copy);
        await context.SaveChangesAsync();

        // Assert
        var notification = await context.Notifications.AsNoTracking().SingleAsync();
        Assert.That(notification.Message, Does.StartWith(
            $"\"{book.Title}\" is ready for you. Pick it up at library by "));
    }

    [Test]
    public async Task ReleaseExpiredAsync_WhenNoReservationIsEligible_ReturnsZeroAndChangesNothing()
    {
        // Arrange
        using var context = TestDbContextFactory.Create();
        var book = CreateBook(BookId);
        var copy = CreateCopy(book, CopyStatus.Reserved);
        var now = DateTime.Now;
        var futureApproved = CreateReservation(BookId, "future-approved", ReservationStatus.Approved, now.AddDays(1));
        var futureOnHold = CreateReservation(BookId, "future-on-hold", ReservationStatus.OnHold, now.AddHours(2));
        var pendingWithPastExpiry = CreateReservation(BookId, "pending-past", ReservationStatus.Pending, now.AddHours(-2));
        var approvedWithoutExpiry = CreateReservation(BookId, "approved-no-expiry", ReservationStatus.Approved, null);
        var alreadyExpired = CreateReservation(BookId, "already-expired", ReservationStatus.Expired, now.AddHours(-2));
        var completedWithPastExpiry = CreateReservation(BookId, "completed-past", ReservationStatus.Completed, now.AddHours(-2));

        context.Books.Add(book);
        context.BookCopies.Add(copy);
        context.Reservations.AddRange(
            futureApproved,
            futureOnHold,
            pendingWithPastExpiry,
            approvedWithoutExpiry,
            alreadyExpired,
            completedWithPastExpiry);
        await context.SaveChangesAsync();

        var queue = new ReservationQueue(context);

        // Act
        var releasedCount = await queue.ReleaseExpiredAsync();

        // Assert
        context.ChangeTracker.Clear();
        var reservations = await context.Reservations.AsNoTracking().ToDictionaryAsync(r => r.ReservationId);
        var savedCopy = await context.BookCopies.AsNoTracking().SingleAsync(c => c.CopyId == copy.CopyId);
        var notificationCount = await context.Notifications.AsNoTracking().CountAsync();

        Assert.Multiple(() =>
        {
            Assert.That(releasedCount, Is.Zero);
            Assert.That(reservations[futureApproved.ReservationId].Status, Is.EqualTo(ReservationStatus.Approved));
            Assert.That(reservations[futureOnHold.ReservationId].Status, Is.EqualTo(ReservationStatus.OnHold));
            Assert.That(reservations[pendingWithPastExpiry.ReservationId].Status, Is.EqualTo(ReservationStatus.Pending));
            Assert.That(reservations[approvedWithoutExpiry.ReservationId].Status, Is.EqualTo(ReservationStatus.Approved));
            Assert.That(reservations[alreadyExpired.ReservationId].Status, Is.EqualTo(ReservationStatus.Expired));
            Assert.That(reservations[completedWithPastExpiry.ReservationId].Status, Is.EqualTo(ReservationStatus.Completed));
            Assert.That(savedCopy.Status, Is.EqualTo(CopyStatus.Reserved));
            Assert.That(notificationCount, Is.Zero);
        });
    }

    [Test]
    public async Task ReleaseExpiredAsync_WhenApprovedHoldExpires_MarksExpiredNotifiesUserAndReleasesCopy()
    {
        // Arrange
        using var context = TestDbContextFactory.Create();
        var book = CreateBook(BookId, "Clean Code");
        var copy = CreateCopy(book, CopyStatus.Reserved, branch: "Main");
        var expired = CreateReservation(BookId, "expired-user", ReservationStatus.Approved, DateTime.Now.AddHours(-1));
        expired.CopyId = copy.CopyId;

        context.Books.Add(book);
        context.BookCopies.Add(copy);
        context.Reservations.Add(expired);
        await context.SaveChangesAsync();

        var queue = new ReservationQueue(context);

        // Act
        var before = DateTime.Now;
        var releasedCount = await queue.ReleaseExpiredAsync();
        var after = DateTime.Now;

        // Assert
        context.ChangeTracker.Clear();
        var savedReservation = await context.Reservations.AsNoTracking().SingleAsync(r => r.ReservationId == expired.ReservationId);
        var savedCopy = await context.BookCopies.AsNoTracking().SingleAsync(c => c.CopyId == copy.CopyId);
        var notification = await context.Notifications.AsNoTracking().SingleAsync();

        Assert.Multiple(() =>
        {
            Assert.That(releasedCount, Is.EqualTo(1));
            Assert.That(savedReservation.Status, Is.EqualTo(ReservationStatus.Expired));
            Assert.That(savedCopy.Status, Is.EqualTo(CopyStatus.Available));

            Assert.That(notification.UserId, Is.EqualTo("expired-user"));
            Assert.That(notification.Type, Is.EqualTo(Notification_Type.Reservation));
            Assert.That(notification.Message, Does.Contain(book.Title));
            Assert.That(notification.Message, Does.Contain("expired because it was not picked up"));
            Assert.That(notification.CreatedDate, Is.InRange(before, after));
        });
    }

    [Test]
    public async Task ReleaseExpiredAsync_WhenOnHoldExpiresWithWaitlist_PassesCopyToNextPendingUserAndUpdatesQueue()
    {
        // Arrange
        using var context = TestDbContextFactory.Create();
        var book = CreateBook(BookId, "Clean Code");
        var copy = CreateCopy(book, CopyStatus.Reserved, branch: "Main");

        var expiredOnHold = CreateReservation(BookId, "expired-user", ReservationStatus.OnHold, DateTime.Now.AddHours(-1));
        expiredOnHold.CopyId = copy.CopyId;
        expiredOnHold.ReservedDate = DateTime.Now.AddDays(-2);
        var nextPending = CreatePendingReservation(BookId, "next-user", DateTime.Now.AddHours(-2), 1);
        var lastPending = CreatePendingReservation(BookId, "last-user", DateTime.Now.AddHours(-1), 2);

        context.Books.Add(book);
        context.BookCopies.Add(copy);
        context.Reservations.AddRange(expiredOnHold, nextPending, lastPending);
        await context.SaveChangesAsync();

        var queue = new ReservationQueue(context);

        // Act
        var before = DateTime.Now;
        var releasedCount = await queue.ReleaseExpiredAsync();
        var after = DateTime.Now;

        // Assert
        context.ChangeTracker.Clear();
        var reservations = await context.Reservations.AsNoTracking().ToDictionaryAsync(r => r.ReservationId);
        var savedCopy = await context.BookCopies.AsNoTracking().SingleAsync(c => c.CopyId == copy.CopyId);
        var notifications = await context.Notifications.AsNoTracking().ToListAsync();

        var savedExpired = reservations[expiredOnHold.ReservationId];
        var savedNext = reservations[nextPending.ReservationId];
        var savedLast = reservations[lastPending.ReservationId];

        Assert.Multiple(() =>
        {
            Assert.That(releasedCount, Is.EqualTo(1));

            Assert.That(savedExpired.Status, Is.EqualTo(ReservationStatus.Expired));

            Assert.That(savedNext.Status, Is.EqualTo(ReservationStatus.OnHold));
            Assert.That(savedNext.CopyId, Is.EqualTo(copy.CopyId));
            Assert.That(savedNext.QueuePosition, Is.Null);
            Assert.That(savedNext.ExpiryDate, Is.Not.Null);
            Assert.That(savedNext.ExpiryDate!.Value, Is.InRange(before.AddDays(1), after.AddDays(1)));

            Assert.That(savedLast.Status, Is.EqualTo(ReservationStatus.Pending));
            Assert.That(savedLast.QueuePosition, Is.EqualTo(1));

            Assert.That(savedCopy.Status, Is.EqualTo(CopyStatus.Reserved));

            Assert.That(notifications, Has.Count.EqualTo(2));
            Assert.That(notifications.Count(n => n.UserId == "expired-user" && n.Type == Notification_Type.Reservation), Is.EqualTo(1));
            Assert.That(notifications.Count(n => n.UserId == "next-user" && n.Type == Notification_Type.Reservation), Is.EqualTo(1));
            Assert.That(notifications.Single(n => n.UserId == "next-user").Message, Does.Contain("is ready for you"));
        });
    }

    [Test]
    public async Task ReleaseExpiredAsync_WhenExpiredReservationHasNoCopy_MarksExpiredWithoutThrowing()
    {
        // Arrange
        using var context = TestDbContextFactory.Create();
        var book = CreateBook(BookId, "Clean Code");
        var expired = CreateReservation(BookId, "expired-user", ReservationStatus.Approved, DateTime.Now.AddHours(-1));
        expired.CopyId = null;

        context.Books.Add(book);
        context.Reservations.Add(expired);
        await context.SaveChangesAsync();

        var queue = new ReservationQueue(context);

        // Act
        var releasedCount = await queue.ReleaseExpiredAsync();

        // Assert
        context.ChangeTracker.Clear();
        var savedReservation = await context.Reservations.AsNoTracking().SingleAsync(r => r.ReservationId == expired.ReservationId);
        var notifications = await context.Notifications.AsNoTracking().ToListAsync();

        Assert.Multiple(() =>
        {
            Assert.That(releasedCount, Is.EqualTo(1));
            Assert.That(savedReservation.Status, Is.EqualTo(ReservationStatus.Expired));
            Assert.That(notifications, Has.Count.EqualTo(1));
            Assert.That(notifications[0].UserId, Is.EqualTo("expired-user"));
        });
    }

    [Test]
    public async Task ReleaseExpiredAsync_WithMultipleExpiredReservations_ExpiresAllAndReturnsTotalCount()
    {
        // Arrange
        using var context = TestDbContextFactory.Create();
        var firstBook = CreateBook(BookId, "First Book");
        var secondBook = CreateBook(OtherBookId, "Second Book");
        var firstCopy = CreateCopy(firstBook, CopyStatus.Reserved);
        var secondCopy = CreateCopy(secondBook, CopyStatus.Reserved);

        var firstExpired = CreateReservation(BookId, "first-user", ReservationStatus.Approved, DateTime.Now.AddHours(-1));
        firstExpired.CopyId = firstCopy.CopyId;
        var secondExpired = CreateReservation(OtherBookId, "second-user", ReservationStatus.OnHold, DateTime.Now.AddHours(-2));
        secondExpired.CopyId = secondCopy.CopyId;

        context.Books.AddRange(firstBook, secondBook);
        context.BookCopies.AddRange(firstCopy, secondCopy);
        context.Reservations.AddRange(firstExpired, secondExpired);
        await context.SaveChangesAsync();

        var queue = new ReservationQueue(context);

        // Act
        var releasedCount = await queue.ReleaseExpiredAsync();

        // Assert
        context.ChangeTracker.Clear();
        var reservations = await context.Reservations.AsNoTracking().ToListAsync();
        var copies = await context.BookCopies.AsNoTracking().ToListAsync();
        var notifications = await context.Notifications.AsNoTracking().ToListAsync();

        Assert.Multiple(() =>
        {
            Assert.That(releasedCount, Is.EqualTo(2));
            Assert.That(reservations.All(r => r.Status == ReservationStatus.Expired), Is.True);
            Assert.That(copies.All(c => c.Status == CopyStatus.Available), Is.True);
            Assert.That(notifications, Has.Count.EqualTo(2));
            Assert.That(notifications.Select(n => n.UserId), Is.EquivalentTo(new[] { "first-user", "second-user" }));
        });
    }

    private static Book CreateBook(int bookId, string title = "Test Book") => new()
    {
        BookId = bookId,
        Title = title,
        Author = "Test Author",
        ISBN = $"TEST-{bookId}",
        CategoryId = 1
    };

    private static BookCopy CreateCopy(
        Book book,
        CopyStatus status,
        string? branch = "Main") => new()
    {
        CopyId = book.BookId,
        BookId = book.BookId,
        Barcode = $"TEST-COPY-{book.BookId}",
        Branch = branch,
        Status = status
    };

    private static Reservation CreatePendingReservation(
        int bookId,
        string userId,
        DateTime reservedDate,
        int queuePosition) => new()
    {
        BookId = bookId,
        UserId = userId,
        Status = ReservationStatus.Pending,
        ReservedDate = reservedDate,
        QueuePosition = queuePosition
    };

    private static Reservation CreateReservation(
        int bookId,
        string userId,
        ReservationStatus status,
        DateTime? expiryDate) => new()
    {
        BookId = bookId,
        UserId = userId,
        Status = status,
        ReservedDate = DateTime.Now.AddDays(-1),
        QueuePosition = null,
        ExpiryDate = expiryDate
    };
}
