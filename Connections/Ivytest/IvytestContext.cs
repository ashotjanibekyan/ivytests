using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Acme.InternalProject.Connections.Ivytest;

public partial class IvytestContext : DbContext
{
    public IvytestContext(DbContextOptions<IvytestContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
