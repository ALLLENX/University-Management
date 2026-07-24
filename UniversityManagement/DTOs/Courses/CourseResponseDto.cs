namespace UniversityManagement.DTOs.Courses
{
    public class CourseResponseDto
    {
        public int CourseId { get; set; }
        public string ? CourseName { get; set; }
        public int? Credit { get; set; }
        public int DepartmentId { get; set; }

    }
}
