using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace UniversityManagement.Models;

[Table("students")]
[Index("Departmentid", Name = "departmentid")]
public partial class Student
{
    [Key]
    [Column("studentid")]
    public int Studentid { get; set; }

    [Column("firstname")]
    [StringLength(100)]
    public string? Firstname { get; set; }

    [Column("lastname")]
    [StringLength(100)]
    public string? Lastname { get; set; }

    [Column("email")]
    [StringLength(100)]
    public string? Email { get; set; }

    [Column("departmentid")]
    public int? Departmentid { get; set; }

    [ForeignKey("Departmentid")]
    [InverseProperty("Students")]
    public virtual Department? Department { get; set; }

    [InverseProperty("Student")]
    public virtual ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}
