using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Acme.InternalProject.Connections.Ivytest;

public class IvytestContextFactory(ServerArgs args) : IDbContextFactory<IvytestContext>
{
    public IvytestContext CreateDbContext()
    {
        var optionsBuilder = new DbContextOptionsBuilder<IvytestContext>();

        optionsBuilder.UseSqlite("Data Source=./db.sqlite");

        if (args.Verbose)
        {
            optionsBuilder
                .EnableSensitiveDataLogging()
                .LogTo(Console.WriteLine, LogLevel.Information);
        }

        return new IvytestContext(optionsBuilder.Options);
    }
}