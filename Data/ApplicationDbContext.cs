using Microsoft.EntityFrameworkCore;
using PDF_REPORT.Entities;

namespace PDF_REPORT.Data
{
    public class ApplicationDbContext: DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Position> Positions { get; set; }
        public  DbSet<EmployeeSalaryHistory> EmployeeSalaryHistories { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Department
            modelBuilder.Entity<Department>(entity =>
            {
                entity.HasKey(d => d.Id);
                entity.Property(d => d.Name)
                      .IsRequired()
                      .HasMaxLength(100);
            });

            // Position
            modelBuilder.Entity<Position>(entity =>
            {
                entity.HasKey(p => p.Id);
                entity.Property(p => p.Name)
                      .IsRequired()
                      .HasMaxLength(100);

                entity.HasOne(p => p.Dept)
                      .WithMany(d => d.Positions)
                      .HasForeignKey(p => p.DeptID)
                      .OnDelete(DeleteBehavior.Cascade);
            });
            modelBuilder.Entity<EmployeeSalaryHistory>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.SalaryAmount)
                      .IsRequired()
                      .HasColumnType("decimal(18,2)");
               entity.Property(e => e.Year)
                      .IsRequired();
                entity.Property(e => e.Month)
                   .IsRequired();
                entity.HasOne(e => e.Employee)
                      .WithMany()
                      .HasForeignKey(e => e.Id)
                      .OnDelete(DeleteBehavior.Cascade);
            }); 

            // Employee
            modelBuilder.Entity<Employee>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name)
                      .IsRequired()
                      .HasMaxLength(100);
                entity.Property(e => e.Email)
                      .IsRequired()
                      .HasMaxLength(150);
                entity.Property(e => e.Mobile)
                      .HasMaxLength(20);

                entity.HasOne(e => e.Dept)
                      .WithMany(d => d.Employees)
                      .HasForeignKey(e => e.DeptID)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Position)
                      .WithMany()
                      .HasForeignKey(e => e.PositionID)
                      .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
   
