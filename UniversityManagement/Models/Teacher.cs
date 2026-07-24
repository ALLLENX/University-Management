using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace UniversityManagement.Models;

[Table("teachers")]
[Index("Departmentid", Name = "departmentid")]
public partial class Teacher
{
    [Key]
    [Column("teacherid")]
    public int Teacherid { get; set; }

    [Column("teachername")]
    [StringLength(100)]
    public string Teachername { get; set; } = null!;

    [Column("departmentid")]
    public int? Departmentid { get; set; }

    [ForeignKey("Departmentid")]
    [InverseProperty("Teachers")]
    public virtual Department? Department { get; set; }
}
