using ContosoUniversity.Models;
using Microsoft.EntityFrameworkCore;
namespace ContosoUniversity.Data
{
	public class UniversityContext:DbContext
	{
		public UniversityContext(DbContextOptions<UniversityContext>options):base(options) { }
		public DbSet<Course>Courses { get; set; }
		public DbSet<Student>Students { get; set; }
		public DbSet<Enrollment> Enrollments { get; set; }
		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			base.OnModelCreating(modelBuilder);
			modelBuilder.Entity<Student>().ToTable("Students");
			modelBuilder.Entity<Enrollment>().ToTable("Enrollments");
			modelBuilder.Entity<Course>().ToTable("Courses");

			//modelBuilder.Entity<Enrollment>().HasKey(d => new {d.StudentID,d.CourseID});
		}
	}
}
