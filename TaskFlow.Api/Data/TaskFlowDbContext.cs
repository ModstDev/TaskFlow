using Microsoft.EntityFrameworkCore;
using TaskFlow.Api.Entities;
using System.Collections.Generic;

namespace TaskFlow.Api.Data;

public class TaskFlowDbContext : DbContext
{
    public TaskFlowDbContext(DbContextOptions<TaskFlowDbContext> options)
        : base(options)
    {
    }

    public DbSet<TaskItem> Tasks => Set<TaskItem>();
    public DbSet<User> Users => Set<User>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<Tag> Tags => Set<Tag>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TaskItem>(entity =>
        {
            entity.Property(t => t.Title)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(t => t.Description)
                .HasMaxLength(2000);

            entity.Property(t => t.Status)
                .HasDefaultValue(TaskItemStatus.Todo);

            entity.Property(t => t.Priority)
                .IsRequired();

            entity.Property(t => t.CreatedAt)
                .HasDefaultValueSql("SYSUTCDATETIME()");

            entity.Property(t => t.UpdatedAt)
                .HasDefaultValueSql("SYSUTCDATETIME()");

            entity.HasOne(t => t.User)
                .WithMany()
                .HasForeignKey(t => t.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.Property(u => u.Username)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(u => u.Email)
                .IsRequired()
                .HasMaxLength(255);

            entity.Property(u => u.PasswordHash)
                .IsRequired();

            entity.HasIndex(u => u.Username)
                .IsUnique();

            entity.HasIndex(u => u.Email)
                .IsUnique();
        });

        modelBuilder.Entity<RefreshToken>(entity =>
        {
            entity.Property(r => r.Token)
                .IsRequired()
                .HasMaxLength(500);

            entity.HasIndex(r => r.Token)
                .IsUnique();

            entity.HasOne(r => r.User)
                .WithMany()
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Tag>(entity =>
        {
            entity.Property(t => t.Name)
                .IsRequired()
                .HasMaxLength(50);

            // Tag names must be unique for each user.
            entity.HasIndex(t => new { t.UserId, t.Name })
                .IsUnique();

            entity.HasOne(t => t.User)
                .WithMany()
                .HasForeignKey(t => t.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Configure the many-to-many relationship.
        modelBuilder.Entity<TaskItem>()
        .HasMany(t => t.Tags)
        .WithMany(t => t.Tasks)
        .UsingEntity<Dictionary<string, object>>(
        "TaskTags",
        right => right
            .HasOne<Tag>()
            .WithMany()
            .HasForeignKey("TagsId")
            .OnDelete(DeleteBehavior.NoAction),
        left => left
            .HasOne<TaskItem>()
            .WithMany()
            .HasForeignKey("TasksId")
            .OnDelete(DeleteBehavior.Cascade),
        join => join.ToTable("TaskTags"));
    }
}