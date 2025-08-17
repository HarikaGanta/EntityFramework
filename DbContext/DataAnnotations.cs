using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace DataAnnotations
{

    //  [Table] - Map entity to a custom table name
    [Table("StudentsInfo")]
    [Index(nameof(Email), IsUnique = true, AllDescending = true)] //  [Index] - Unique index on Email
    public class Student
    {
        [Key] //  [Key] - Marks primary key
        public int StudentId { get; set; }

        [Required] // Required field
        [MaxLength(50)] //  Max length
        [MinLength(3)]  //  Min length
        public string Name { get; set; }

        [Column("StudentEmail", TypeName = "varchar(100)")] //  [Column] custom name + type
        public string Email { get; set; }

        // [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int RollNumber { get; set; } //  [DatabaseGenerated] Identity

        [Timestamp] //  For concurrency control
        public byte[] RowVersion { get; set; }

        // Navigation properties
        [InverseProperty("Student")]
        public ICollection<Enrollment> Enrollments { get; set; }

        [NotMapped] //  Ignored by EF Core
        public string TemporaryCalculation { get; set; }
    }

    [Table("CoursesCatalog")]
    public class Course
    {
        [Key]
        public int CourseId { get; set; }

        [Required]
        public string CourseName { get; set; }

        [ConcurrencyCheck] // Concurrency token
        public string Code { get; set; }

        [InverseProperty("Course")]
        public ICollection<Enrollment> Enrollments { get; set; }
    }

    public class Enrollment
    {
        [Key]
        public int EnrollmentId { get; set; }

        // [ForeignKey] attribute explicitly defines FK
        public int StudentId { get; set; }
        [ForeignKey(nameof(StudentId))]
        public Student Student { get; set; }

        public int CourseId { get; set; }
        [ForeignKey(nameof(CourseId))]
        public Course Course { get; set; }
    }


}