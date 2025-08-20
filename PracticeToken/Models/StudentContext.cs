using Microsoft.EntityFrameworkCore;
using PracticeToken.Models;

namespace PracticeToken.Models
{
    public class StudentContext : DbContext
    {
        

        public StudentContext(DbContextOptions<StudentContext> options) : base(options)
        {
          
        }
        public DbSet<PracticeToken.Models.Student> Student { get; set; } = default!;
        public DbSet<PracticeToken.Models.User> User { get; set; } = default!;
    }
}
