using ETicaretApi.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace ETicaretApi.Persistence;

public class DesignTimeDbContextFactory
    : IDesignTimeDbContextFactory<ETicaretApiDbContext>
{
    public ETicaretApiDbContext CreateDbContext(string[] args)
    {
        DbContextOptionsBuilder<ETicaretApiDbContext> options = new();

        options.UseNpgsql(Configuration.ConnectionString);

        return new ETicaretApiDbContext(options.Options);
    }
}
