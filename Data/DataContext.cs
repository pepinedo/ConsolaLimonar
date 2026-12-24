using Data.Models;
using Microsoft.EntityFrameworkCore;

namespace Data;

public class DataContext :  DbContext
{
    public DbSet<User> Users { get; set; }
    public DbSet<Reclamation> Reclamations { get; set; }
    public DbSet<Achievement> Achievements { get; set; }

    public string DbPath { get; }

    public DataContext()
    {
        var folder = Environment.SpecialFolder.LocalApplicationData;
        var path = Environment.GetFolderPath(folder);
        DbPath = System.IO.Path.Join(path, "consolaLimonar.db");
    }

    protected override void OnConfiguring(DbContextOptionsBuilder options) => options.UseSqlite($"Data Source={DbPath}");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>()
            .HasMany(user => user.Achievements)
            .WithMany(achievement => achievement.Users)
            .UsingEntity<Dictionary<string, object>>(
                "UserAchievement",
                right => right
                    .HasOne<Achievement>()
                    .WithMany()
                    .HasForeignKey("AchievementId")
                    .HasPrincipalKey(achievement => achievement.ID),
                left => left
                    .HasOne<User>()
                    .WithMany()
                    .HasForeignKey("UserId")
                    .HasPrincipalKey(user => user.Id),
                join =>
                {
                    join.HasKey("UserId", "AchievementId");
                    join.ToTable("UserAchievements");
                });
    }
}
