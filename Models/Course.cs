using System.ComponentModel.DataAnnotations;

namespace WebApplicationTask1.Models;

public class Course
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    [MaxLength(30)]
    public string Title { get; set; }

    // navigation
    public List<StudentCourse> StudentCourses { get; set; }
}
