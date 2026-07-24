namespace UniversityManagement.DTOs.Students
{
    public class StudentResponseDto
    {
        public int StudentId { get; set; }

        public string? FirstName { get; set; }

        public string? LastName { get; set; }

        public string? Email { get; set; }

        public int? DepartmentId { get; set; }
    }
}
