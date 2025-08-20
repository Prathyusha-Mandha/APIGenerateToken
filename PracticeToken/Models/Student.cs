using System.ComponentModel.DataAnnotations;

namespace PracticeToken.Models
{
    public class Student
    {
        [Key]
        public int StuId { get; set; }
        public string StuName { get; set; }
        public string StuEmail { get; set; }
        public string StuPassword { get; set; }
    }
}
