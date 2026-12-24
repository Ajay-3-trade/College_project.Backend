using College_project.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace College_project.Infrastructure.Data
{
    public class AppDbcontext:DbContext
    {
        public AppDbcontext(DbContextOptions<AppDbcontext>options):base(options) { }

        public DbSet<Role> Roles { get; set; }

        public DbSet<User> Users { get; set; }  
        public DbSet<UserDetails>userDetails { get; set; }  
        public DbSet <Attendance> attendances { get; set; }

        // Configures how entity relationships work in the database,
        // including primary keys, foreign keys, and relationship rules.
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User - Role (Many-to-One)
            modelBuilder.Entity<User>()
                .HasOne(u => u.Role)
                .WithMany(r => r.Users)
                .HasForeignKey(u => u.RoleID);

            // User - UserDetails (One-to-One)
            modelBuilder.Entity<User>()
                .HasOne(u => u.UserDetails)
                .WithOne(ud => ud.User)
                .HasForeignKey<UserDetails>(ud => ud.UserID);

            // User - Attendance (Student)
            modelBuilder.Entity<Attendance>()
                .HasOne(a => a.User)
                .WithMany(u => u.Attendances)
                .HasForeignKey(a => a.UserID)
                .OnDelete(DeleteBehavior.Restrict);

            // User - Attendance (Faculty)
            modelBuilder.Entity<Attendance>()
                .HasOne(a => a.RecordedByUser)
                .WithMany(u => u.RecordedAttendances)
                .HasForeignKey(a => a.RecordedBy)
                .OnDelete(DeleteBehavior.Restrict);
        }

    }
}
