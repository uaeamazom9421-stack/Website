using System.ComponentModel.DataAnnotations;

namespace UniversityHub.Models;
public class Department { public int Id { get; set; } [Required,MaxLength(120)] public string Name { get; set; } = ""; [MaxLength(20)] public string Code { get; set; } = ""; public List<ProgramEntity> Programs { get; set; } = []; }
public class ProgramEntity { public int Id { get; set; } [Required,MaxLength(160)] public string Name { get; set; } = ""; [MaxLength(20)] public string Code { get; set; } = ""; public int DepartmentId { get; set; } public Department? Department { get; set; } public List<Student> Students { get; set; } = []; }
public class Student { public int Id { get; set; } [Required,MaxLength(30)] public string StudentNumber { get; set; } = ""; [Required,MaxLength(80)] public string FirstName { get; set; } = ""; [Required,MaxLength(80)] public string LastName { get; set; } = ""; [Required,EmailAddress,MaxLength(160)] public string Email { get; set; } = ""; [MaxLength(30)] public string Phone { get; set; } = ""; public DateTime DateOfBirth { get; set; } public DateTime AdmissionDate { get; set; } public StudentStatus Status { get; set; } public int ProgramId { get; set; } public ProgramEntity? Program { get; set; } }
public enum StudentStatus { Active, OnLeave, Graduated, Suspended }
public class Admission { public int Id { get; set; } [Required] public string ApplicantName { get; set; } = ""; [Required,EmailAddress] public string Email { get; set; } = ""; public int ProgramId { get; set; } public AdmissionStatus Status { get; set; } = AdmissionStatus.Pending; public DateTime AppliedOn { get; set; } = DateTime.UtcNow; public ProgramEntity? Program { get; set; } }
public enum AdmissionStatus { Pending, Accepted, Rejected }
