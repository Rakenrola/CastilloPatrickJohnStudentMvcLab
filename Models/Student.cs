using System.ComponentModel.DataAnnotations;

namespace StudentMvcLab.Models;

public class Student
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Range(1, 120)]
    public int Age { get; set; }

    [Required, StringLength(50)]
    public string Course { get; set; } = string.Empty;

    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}
