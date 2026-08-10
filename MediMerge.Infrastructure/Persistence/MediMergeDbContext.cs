namespace MediMerge.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;
using MediMerge.Domain.Entities;

public sealed class MediMergeDbContext(DbContextOptions<MediMergeDbContext> options) : DbContext(options)
{
    public DbSet<MedicalResult> MedicalResults => Set<MedicalResult>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<MedicalResult>(entity =>
        {
            entity.HasKey(result => result.Id);
            entity.Property(result => result.PatientName).IsRequired();
            entity.Property(result => result.TestName).IsRequired();
            entity.Property(result => result.Scale).IsRequired();
            entity.Property(result => result.Result).IsRequired();
            entity.Property(result => result.Severity).IsRequired();
        });
    }
}