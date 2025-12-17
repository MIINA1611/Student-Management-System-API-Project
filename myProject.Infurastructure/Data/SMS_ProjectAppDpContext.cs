using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using myProject.Domain.Model;

namespace myProject.Infurastructure.Data
{
    public class SMS_ProjectAppDpContext : IdentityDbContext<ApplicationUser>
    {
        public SMS_ProjectAppDpContext(DbContextOptions<SMS_ProjectAppDpContext> options) : base(options)
        {

        }
        public DbSet<Instructor> Instructors { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<Course_Offering> Course_Offerings { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Major> Majors { get; set; }
        public DbSet<Class_Room> Class_Rooms { get; set; }
        public DbSet<Attendance> Attendances { get; set; }
    }
}
