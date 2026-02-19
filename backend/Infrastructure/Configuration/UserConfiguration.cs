using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using task_manager_api.Domain.Models;

namespace task_manager_api.Infrastructure.Configuration;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Email)
               .IsRequired()
               .HasMaxLength(50);

        builder.Property(p => p.PasswordHash)
               .HasMaxLength(100)
               .IsRequired();
    }
}
