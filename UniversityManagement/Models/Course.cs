using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace UniversityManagement.Models;

[Table("courses")]
[Index("Departmentid", Name = "departmentid")]
public partial class Course
{
    [Key]
    [Column("courseid")]
    public int Courseid { get; set; }

    [Column("coursename")]
    [StringLength(100)]
    public string? Coursename { get; set; }

    [Column("credits")]
    public int? Credits { get; set; }

    [Column("departmentid")]
    public int? Departmentid { get; set; }

    [ForeignKey("Departmentid")]
    [InverseProperty("Courses")]
    public virtual Department? Department { get; set; }

    [InverseProperty("Course")]
    public virtual ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}
