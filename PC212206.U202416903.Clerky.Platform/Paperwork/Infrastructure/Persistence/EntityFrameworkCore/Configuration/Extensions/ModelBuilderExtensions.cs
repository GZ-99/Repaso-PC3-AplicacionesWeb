using Microsoft.EntityFrameworkCore;
using PC212206.U202416903.Clerky.Platform.Paperwork.Domain.Model.Aggregate;

namespace PC212206.U202416903.Clerky.Platform.Paperwork.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;

public static class ModelBuilderExtensions
{
    public static void ApplyPaperWorkConfiguration(this ModelBuilder builder)
    {
        builder.Entity<Contract>().HasKey(c => c.Id);
        builder.Entity<Contract>().Property(c => c.Id).IsRequired().ValueGeneratedOnAdd();
        builder.Entity<Contract>().Property(c => c.DocumentIdentifier).IsRequired();
        builder.Entity<Contract>().Property(c => c.ClientId).IsRequired();
        builder.Entity<Contract>().Property(c => c.Period).IsRequired();
        builder.Entity<Contract>().Property(c => c.TotalValue).IsRequired();
        builder.Entity<Contract>().Property(c => c.Status).IsRequired();
        builder.Entity<Contract>().Property(c => c.Notes);
    }
}
