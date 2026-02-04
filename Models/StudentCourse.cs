using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplicationTask1.Models;

public class StudentCourse
{
    public Guid StudentId { get; set; }

    [ForeignKey("StudentId")]
    public Student Student { get; set; }

    public Guid CourseId { get; set; }
    [ForeignKey("CourseId")]

    public Course Course { get; set; }
}
