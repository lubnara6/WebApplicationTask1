using System.ComponentModel.DataAnnotations;

namespace WebApplicationTask1.Models;

public class Student
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    [MaxLength(30)]
    public string Name { get; set; }

    // navigation
    public List<StudentCourse> StudentCourses { get; set; }
}
