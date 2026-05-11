using Microsoft.EntityFrameworkCore;

namespace TaskManager.Data;

public class AppDbContextFactory
{
    public AppDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>();

        options.UseSqlite("Data Source=tasks.db");

        return new AppDbContext(options.Options);
    }
}