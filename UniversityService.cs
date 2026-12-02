using Microsoft.EntityFrameworkCore;
using UniversityHub.Data;
using UniversityHub.Models;
namespace UniversityHub.Services;
public class UniversityService(IDbContextFactory<UniversityDbContext> factory)
{
 public async Task<(int students,int programs,int departments,int admissions)> Stats(){await using var db=await factory.CreateDbContextAsync(); return(await db.Students.CountAsync(),await db.Programs.CountAsync(),await db.Departments.CountAsync(),await db.Admissions.CountAsync());}
 public async Task<List<Student>> SearchStudents(string q=""){await using var db=await factory.CreateDbContextAsync(); return await db.Students.Include(x=>x.Program).Where(x=>string.IsNullOrWhiteSpace(q)||x.StudentNumber.Contains(q)||x.FirstName.Contains(q)||x.LastName.Contains(q)||x.Email.Contains(q)).OrderBy(x=>x.StudentNumber).Take(200).ToListAsync();}
 public async Task<List<ProgramEntity>> Programs(){await using var db=await factory.CreateDbContextAsync();return await db.Programs.OrderBy(x=>x.Name).ToListAsync();}
 public async Task AddStudent(Student s){await using var db=await factory.CreateDbContextAsync();db.Students.Add(s);await db.SaveChangesAsync();}
}
