using System.ComponentModel.DataAnnotations;

namespace StudentMvcLab.Models;

public class Course
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Title { get; set; } = string.Empty;

    [Display(Name = "Department")]
    public int DepartmentId { get; set; }
    public Department? Department { get; set; }
    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}
