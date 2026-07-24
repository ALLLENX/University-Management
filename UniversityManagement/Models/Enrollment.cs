using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace UniversityManagement.Models;

[Table("enrollments")]
[Index("Courseid", Name = "courseid")]
[Index("Studentid", Name = "studentid")]
public partial class Enrollment
{
    [Key]
    [Column("enrollmentid")]
    public int Enrollmentid { get; set; }

    [Column("studentid")]
    public int? Studentid { get; set; }

    [Column("courseid")]
    public int? Courseid { get; set; }

    [Column("enrollmentdate")]
    public DateOnly? Enrollmentdate { get; set; }

    [ForeignKey("Courseid")]
    [InverseProperty("Enrollments")]
    public virtual Course? Course { get; set; }

    [ForeignKey("Studentid")]
    [InverseProperty("Enrollments")]
    public virtual Student? Student { get; set; }
}
