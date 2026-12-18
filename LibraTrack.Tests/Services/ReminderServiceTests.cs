using LibraTrack.Data;
using LibraTrack.Models;
using LibraTrack.Services;
using LibraTrack.Tests.TestHelpers;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;

namespace LibraTrack.Tests.Services;

[TestFixture]
public class ReminderServiceTests
{
    private const string DefaultTitle = "Clean Code";

    [Test]
    public async Task RunAsync_WhenNoActiveBorrowingIsDueSoon_DoesNotCreateNotifications()
    {
        // Arrange
        using var context = TestDbContextFactory.Create();
        await SeedBorrowingAsync(
            context,
            id: 1,
            userId: "returned-user",
            dueDate: DateTime.Now.AddDays(-5),
            returnDate: DateTime.Now.AddDays(-1));
        await SeedBorrowingAsync(
            context,
            id: 2,
            userId: "future-user",
            dueDate: DateTime.Now.AddDays(3));

        var service = new ReminderService(context);

        // Act
        await service.RunAsync();

        // Assert
        Assert.That(await context.Notifications.AsNoTracking().CountAsync(), Is.Zero);
    }

    [Test]
    public async Task RunAsync_WhenBorrowingIsOverdue_CreatesOverdueNotificationWithDaysOverdue()
    {
        // Arrange
        using var context = TestDbContextFactory.Create();
        var dueDate = DateTime.Today.AddDays(-3).AddHours(12);
        var borrowing = await SeedBorrowingAsync(context, id: 1, userId: "overdue-user", dueDate: dueDate);
        var service = new ReminderService(context);

        // Act
        var before = DateTime.Now;
        await service.RunAsync();
        var after = DateTime.Now;

        // Assert
        var notification = await context.Notifications.AsNoTracking().SingleAsync();
        Assert.Multiple(() =>
        {
            Assert.That(notification.UserId, Is.EqualTo("overdue-user"));
            Assert.That(notification.BorrowingId, Is.EqualTo(borrowing.BorrowingId));
            Assert.That(notification.Type, Is.EqualTo(Notification_Type.Overdue));
            Assert.That(notification.IsRead, Is.False);
            Assert.That(notification.CreatedDate, Is.InRange(before, after));
            Assert.That(notification.Message, Is.EqualTo(
                $"The book: \"{DefaultTitle}\", is 3 day(s) overdue. Please return it to the library."));
        });
    }

    [Test]
    public async Task RunAsync_WhenBorrowingBecameOverdueEarlierToday_CreatesDueTodayOverdueMessage()
    {
        // Arrange
        using var context = TestDbContextFactory.Create();
        await SeedBorrowingAsync(context, id: 1, userId: "due-today-user", dueDate: DateTime.Today);
        var service = new ReminderService(context);

        // Act
        await service.RunAsync();

        // Assert
        var notification = await context.Notifications.AsNoTracking().SingleAsync();
        Assert.Multiple(() =>
        {
            Assert.That(notification.Type, Is.EqualTo(Notification_Type.Overdue));
            Assert.That(notification.Message, Is.EqualTo(
                $"The book: \"{DefaultTitle}\", was due today and is now overdue. Please return it to the library."));
        });
    }

    [Test]
    public async Task RunAsync_WhenBorrowingIsDueTomorrow_CreatesReminderNotification()
    {
        // Arrange
        using var context = TestDbContextFactory.Create();
        var dueDate = DateTime.Today.AddDays(1).AddHours(12);
        var borrowing = await SeedBorrowingAsync(context, id: 1, userId: "reminder-user", dueDate: dueDate);
        var service = new ReminderService(context);

        // Act
        var before = DateTime.Now;
        await service.RunAsync();
        var after = DateTime.Now;

        // Assert
        var notification = await context.Notifications.AsNoTracking().SingleAsync();
        Assert.Multiple(() =>
        {
            Assert.That(notification.UserId, Is.EqualTo("reminder-user"));
            Assert.That(notification.BorrowingId, Is.EqualTo(borrowing.BorrowingId));
            Assert.That(notification.Type, Is.EqualTo(Notification_Type.Reminder));
            Assert.That(notification.IsRead, Is.False);
            Assert.That(notification.CreatedDate, Is.InRange(before, after));
            Assert.That(notification.Message, Is.EqualTo(
                $"The book: \"{DefaultTitle}\", is due tomorrow ({dueDate:MMM d})."));
        });
    }

    [Test]
    public async Task RunAsync_WhenBorrowingIsDueLaterToday_CreatesReminderWithTodayMessage()
    {
        // Arrange
        using var context = TestDbContextFactory.Create();
        var dueDate = DateTime.Today.AddDays(1).AddTicks(-1);
        await SeedBorrowingAsync(context, id: 1, userId: "due-later-user", dueDate: dueDate);
        var service = new ReminderService(context);

        // Act
        await service.RunAsync();

        // Assert
        var notification = await context.Notifications.AsNoTracking().SingleAsync();
        Assert.Multiple(() =>
        {
            Assert.That(notification.Type, Is.EqualTo(Notification_Type.Reminder));
            Assert.That(notification.Message, Is.EqualTo(
                $"The book: \"{DefaultTitle}\", is due today ({dueDate:MMM d})."));
        });
    }

    [Test]
    public async Task RunAsync_WhenBorrowingIsDueAtStartOfDayTwoDaysAway_UsesInTwoDaysMessage()
    {
        // Arrange
        using var context = TestDbContextFactory.Create();
        var dueDate = DateTime.Today.AddDays(2);
        await SeedBorrowingAsync(context, id: 1, userId: "two-days-user", dueDate: dueDate);
        var service = new ReminderService(context);

        // Act
        await service.RunAsync();

        // Assert
        var notification = await context.Notifications.AsNoTracking().SingleAsync();
        Assert.Multiple(() =>
        {
            Assert.That(notification.Type, Is.EqualTo(Notification_Type.Reminder));
            Assert.That(notification.Message, Is.EqualTo(
                $"The book: \"{DefaultTitle}\", is due in 2 days ({dueDate:MMM d})."));
        });
    }

    [Test]
    public async Task RunAsync_WhenReminderAlreadyExists_DoesNotCreateDuplicate()
    {
        // Arrange
        using var context = TestDbContextFactory.Create();
        var borrowing = await SeedBorrowingAsync(
            context,
            id: 1,
            userId: "reminder-user",
            dueDate: DateTime.Today.AddDays(1).AddHours(12));
        var existing = new Notification
        {
            UserId = "reminder-user",
            BorrowingId = borrowing.BorrowingId,
            Type = Notification_Type.Reminder,
            Message = "Existing reminder",
            CreatedDate = DateTime.Now.AddDays(-1),
            IsRead = true
        };
        context.Notifications.Add(existing);
        await context.SaveChangesAsync();

        var service = new ReminderService(context);

        // Act
        await service.RunAsync();

        // Assert
        var notifications = await context.Notifications.AsNoTracking().ToListAsync();
        Assert.Multiple(() =>
        {
            Assert.That(notifications, Has.Count.EqualTo(1));
            Assert.That(notifications[0].Message, Is.EqualTo("Existing reminder"));
            Assert.That(notifications[0].IsRead, Is.True);
        });
    }

    [Test]
    public async Task RunAsync_WhenExistingOverdueNotificationMatchesCurrentMessage_LeavesItUnchanged()
    {
        // Arrange
        using var context = TestDbContextFactory.Create();
        var borrowing = await SeedBorrowingAsync(
            context,
            id: 1,
            userId: "overdue-user",
            dueDate: DateTime.Today.AddDays(-3).AddHours(12));
        var originalCreatedDate = DateTime.Now.AddDays(-2);
        var message = $"The book: \"{DefaultTitle}\", is 3 day(s) overdue. Please return it to the library.";
        context.Notifications.Add(new Notification
        {
            UserId = "overdue-user",
            BorrowingId = borrowing.BorrowingId,
            Type = Notification_Type.Overdue,
            Message = message,
            CreatedDate = originalCreatedDate,
            IsRead = true
        });
        await context.SaveChangesAsync();

        var service = new ReminderService(context);

        // Act
        await service.RunAsync();

        // Assert
        var notification = await context.Notifications.AsNoTracking().SingleAsync();
        Assert.Multiple(() =>
        {
            Assert.That(notification.Message, Is.EqualTo(message));
            Assert.That(notification.CreatedDate, Is.EqualTo(originalCreatedDate));
            Assert.That(notification.IsRead, Is.True);
        });
    }

    [Test]
    public async Task RunAsync_WhenExistingOverdueNotificationIsOutdated_UpdatesMessageTimestampAndMarksUnread()
    {
        // Arrange
        using var context = TestDbContextFactory.Create();
        var borrowing = await SeedBorrowingAsync(
            context,
            id: 1,
            userId: "overdue-user",
            dueDate: DateTime.Today.AddDays(-3).AddHours(12));
        var originalCreatedDate = DateTime.Now.AddDays(-2);
        context.Notifications.Add(new Notification
        {
            UserId = "overdue-user",
            BorrowingId = borrowing.BorrowingId,
            Type = Notification_Type.Overdue,
            Message = $"The book: \"{DefaultTitle}\", is 2 day(s) overdue. Please return it to the library.",
            CreatedDate = originalCreatedDate,
            IsRead = true
        });
        await context.SaveChangesAsync();

        var service = new ReminderService(context);

        // Act
        var before = DateTime.Now;
        await service.RunAsync();
        var after = DateTime.Now;

        // Assert
        var notification = await context.Notifications.AsNoTracking().SingleAsync();
        Assert.Multiple(() =>
        {
            Assert.That(notification.Message, Is.EqualTo(
                $"The book: \"{DefaultTitle}\", is 3 day(s) overdue. Please return it to the library."));
            Assert.That(notification.CreatedDate, Is.InRange(before, after));
            Assert.That(notification.CreatedDate, Is.GreaterThan(originalCreatedDate));
            Assert.That(notification.IsRead, Is.False);
        });
    }

    [Test]
    public async Task RunAsync_WhenExistingNotificationHasAnotherType_StillCreatesTheReminder()
    {
        // Arrange
        using var context = TestDbContextFactory.Create();
        var borrowing = await SeedBorrowingAsync(
            context,
            id: 1,
            userId: "reminder-user",
            dueDate: DateTime.Today.AddDays(1).AddHours(12));
        context.Notifications.Add(new Notification
        {
            UserId = "reminder-user",
            BorrowingId = borrowing.BorrowingId,
            Type = Notification_Type.Reservation,
            Message = "A reservation notification",
            CreatedDate = DateTime.Now.AddHours(-1),
            IsRead = false
        });
        await context.SaveChangesAsync();

        var service = new ReminderService(context);

        // Act
        await service.RunAsync();

        // Assert
        var notifications = await context.Notifications.AsNoTracking().ToListAsync();
        Assert.Multiple(() =>
        {
            Assert.That(notifications, Has.Count.EqualTo(2));
            Assert.That(notifications.Count(n => n.Type == Notification_Type.Reminder), Is.EqualTo(1));
            Assert.That(notifications.Count(n => n.Type == Notification_Type.Reservation), Is.EqualTo(1));
        });
    }

    private static async Task<Borrowing> SeedBorrowingAsync(
        ApplicationDbContext context,
        int id,
        string userId,
        DateTime dueDate,
        DateTime? returnDate = null,
        string title = DefaultTitle)
    {
        var bookId = 9000 + id;
        var book = new Book
        {
            BookId = bookId,
            Title = title,
            Author = "Test Author",
            ISBN = $"TEST-{id}",
            CategoryId = 1
        };
        var copy = new BookCopy
        {
            CopyId = bookId,
            BookId = bookId,
            Book = book,
            Barcode = $"TEST-{id:000}",
            Branch = "Main",
            Status = returnDate == null ? CopyStatus.Borrowed : CopyStatus.Available
        };
        var borrowing = new Borrowing
        {
            BorrowingId = id,
            UserId = userId,
            CopyId = copy.CopyId,
            Copy = copy,
            BorrowDate = dueDate.AddDays(-7),
            DueDate = dueDate,
            ReturnDate = returnDate
        };

        context.Borrowings.Add(borrowing);
        await context.SaveChangesAsync();
        return borrowing;
    }
}
