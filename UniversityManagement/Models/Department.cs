using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace UniversityManagement.Models;

[Table("departments")]
public partial class Department
{
    [Key]
    [Column("departmentid")]
    public int Departmentid { get; set; }

    [Column("departmentname")]
    [StringLength(100)]
    public string Departmentname { get; set; } = null!;

    [InverseProperty("Department")]
    public virtual ICollection<Course> Courses { get; set; } = new List<Course>();

    [InverseProperty("Department")]
    public virtual ICollection<Student> Students { get; set; } = new List<Student>();

    [InverseProperty("Department")]
    public virtual ICollection<Teacher> Teachers { get; set; } = new List<Teacher>();
}
