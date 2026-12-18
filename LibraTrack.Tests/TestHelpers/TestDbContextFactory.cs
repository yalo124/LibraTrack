using LibraTrack.Data;
using Microsoft.EntityFrameworkCore;

namespace LibraTrack.Tests.TestHelpers;

internal static class TestDbContextFactory
{
    public static ApplicationDbContext Create()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase($"LibraTrackTests-{Guid.NewGuid():N}")
            .Options;

        var context = new ApplicationDbContext(options);
        context.Database.EnsureCreated();
        return context;
    }
}
