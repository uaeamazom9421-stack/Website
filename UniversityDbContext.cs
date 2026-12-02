using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using UniversityHub.Models;
namespace UniversityHub.Data;
public class UniversityDbContext(DbContextOptions<UniversityDbContext> options) : IdentityDbContext<IdentityUser>(options)
{
 public DbSet<Student> Students => Set<Student>(); public DbSet<Department> Departments => Set<Department>(); public DbSet<ProgramEntity> Programs => Set<ProgramEntity>(); public DbSet<Admission> Admissions => Set<Admission>();
 protected override void OnModelCreating(ModelBuilder b) { base.OnModelCreating(b); b.Entity<Student>().HasIndex(x=>x.StudentNumber).IsUnique(); b.Entity<Department>().HasIndex(x=>x.Code).IsUnique(); b.Entity<ProgramEntity>().HasIndex(x=>x.Code).IsUnique(); b.Entity<ProgramEntity>().HasOne(x=>x.Department).WithMany(x=>x.Programs).HasForeignKey(x=>x.DepartmentId).OnDelete(DeleteBehavior.Restrict); b.Entity<Student>().HasOne(x=>x.Program).WithMany(x=>x.Students).HasForeignKey(x=>x.ProgramId).OnDelete(DeleteBehavior.Restrict); }
}
