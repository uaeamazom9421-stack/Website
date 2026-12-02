using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using UniversityHub.Models;
namespace UniversityHub.Data;
public static class SeedData
{
 public static async Task InitializeAsync(IServiceProvider sp)
 {
  var db=sp.GetRequiredService<UniversityDbContext>(); var user=sp.GetRequiredService<UserManager<IdentityUser>>();
  if(!await user.Users.AnyAsync()){var admin=new IdentityUser("admin@universityhub.edu"){Email="admin@universityhub.edu",EmailConfirmed=true}; await user.CreateAsync(admin,"Admin@123");}
  if(await db.Departments.AnyAsync()) return;
  var names=new[]{("Computer Science","CS"),("Business Administration","BBA"),("Engineering","ENG"),("Social Sciences","SOC"),("Health Sciences","HS")};
  foreach(var n in names) db.Departments.Add(new Department{Name=n.Item1,Code=n.Item2}); await db.SaveChangesAsync();
  var deps=await db.Departments.ToListAsync(); foreach(var d in deps) { db.Programs.Add(new ProgramEntity{Name=$"{d.Name} - Undergraduate",Code=$"{d.Code}01",DepartmentId=d.Id}); db.Programs.Add(new ProgramEntity{Name=$"{d.Name} - Graduate",Code=$"{d.Code}02",DepartmentId=d.Id}); } await db.SaveChangesAsync();
  var programs=await db.Programs.ToListAsync(); var first=new[]{"Aarav","Maya","Noah","Sara","Omar","Hana","Ethan","Ayesha","Liam","Zara"}; var last=new[]{"Khan","Malik","Shah","Ahmed","Patel","Hussain","Rao","Iqbal","Siddiqui","Ali"};
  var rnd=new Random(42); var students=new List<Student>(10000);
  for(int i=1;i<=10000;i++){var f=first[i%first.Length]; var l=last[(i/first.Length)%last.Length]; students.Add(new Student{StudentNumber=$"UH-{DateTime.UtcNow.Year}-{i:00000}",FirstName=f,LastName=l,Email=$"{f.ToLower()}.{i}@student.universityhub.edu",Phone=$"0300-{rnd.Next(1000000,9999999)}",DateOfBirth=new DateTime(1998+rnd.Next(0,9),rnd.Next(1,13),rnd.Next(1,28)),AdmissionDate=DateTime.UtcNow.AddDays(-rnd.Next(30,1800)),Status=StudentStatus.Active,ProgramId=programs[i%programs.Count].Id});}
  await db.Students.AddRangeAsync(students); await db.SaveChangesAsync();
 }
}
