using System.IO;
using EmployeeTimeTrackingSystem.Database.DataModels;
using Microsoft.EntityFrameworkCore;

namespace EmployeeTimeTrackingSystem.Database;

public class CalendarContext : DbContext
{
    public DbSet<Employee> Employees { get; set; }
    public DbSet<Month> Months { get; set; }
    public DbSet<Day> Days { get; set; }
    public DbSet<TimeEntry> TimeEntries { get; set; }

    private string dbPath;

    public CalendarContext()
    {
        //ToDo: Change to dynamic path
        dbPath = @"C:\Repos\EmployeeTimeTrackingSystem\EmployeeTimeTrackingSystem\bin\Debug\net8.0-windows\EmployeeTimeTrackingSystem.db";
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite($"Data Source={dbPath}");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasKey(e => e.EmployeeId);

            entity.HasMany(e => e.Months)
                .WithOne(m => m.Employee)
                .HasForeignKey(m => m.EmployeeId);
        });

        modelBuilder.Entity<Month>(entity =>
        {
            entity.HasKey(m => m.MonthId);
            
            entity.HasOne(m => m.Employee)
                .WithMany(e => e.Months)
                .HasForeignKey(m => m.EmployeeId);

            entity.HasMany(m => m.Days)
                .WithOne(d => d.Month)
                .HasForeignKey(d => d.MonthId);
        });

        modelBuilder.Entity<Day>(entity =>
        {
            entity.HasKey(d => d.DayId);

            entity.HasOne(d => d.Month)
                .WithMany(m => m.Days)
                .HasForeignKey(d => d.MonthId);

            entity.HasMany(d => d.TimeEntries)
                .WithOne(te => te.Day)
                .HasForeignKey(te => te.DayId);
        });

        modelBuilder.Entity<TimeEntry>(entity =>
        {
            entity.HasKey(te => te.EntryId);

            entity.HasOne(te => te.Day)
                .WithMany(d => d.TimeEntries)
                .HasForeignKey(te => te.DayId);
        });
    }
}