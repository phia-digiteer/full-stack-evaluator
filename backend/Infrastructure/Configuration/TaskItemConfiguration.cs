using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using task_manager_api.Domain.Models;

namespace task_manager_api.Infrastructure.Configuration;

public class TaskItemConfiguration : IEntityTypeConfiguration<TaskItem>
{
    public void Configure(EntityTypeBuilder<TaskItem> builder)
    {
        builder.ToTable("Tasks");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Title)
            .HasMaxLength(100);

        builder.HasOne(p => p.User)
            .WithMany(p => p.Tasks)
            .HasForeignKey(dp => dp.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
