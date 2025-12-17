using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using myProject.Infurastructure.Data;
using myProject.Infurastructure.Repository.Implementation;
using myProject.Infurastructure.Repository.IServicesRepository;

namespace myProject.Infurastructure.Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        public IApplicationUserRepository ApplicationUser { get; private set; }

        public IAttendanceRepository Attendance { get; private set; }

        public IClass_RoomRepository Class_Room { get; private set; }

        public ICourseRepository Course { get; private set; }

        public IDepartmentRepository Department { get; private set; }

        public IInstructorRepository Instructor { get; private set; }

        public IEnrollmentRepository Enrollment { get; private set; }

        public IStudentRepository Student { get; private set; }

        public IMajorRepository Major { get; private set; }

        public INotificationRepository Notification { get; private set; }

        public ICourse_OfferingRepository Course_Offering { get; private set; }

        private readonly SMS_ProjectAppDpContext _context;
        public UnitOfWork(SMS_ProjectAppDpContext context)
        {
            _context = context;
            ApplicationUser = new ApplicationUserRepository(_context);
            Attendance = new AttendanceRepository(_context);
            Class_Room = new Class_RoomRepository(_context);
            Course = new CourseRepository(_context);
            Department = new DepartmentRepository(_context);
            Instructor = new InstructorRepository(_context);
            Enrollment = new EnrollmentRepository(_context);
            Student = new StudentRepository(_context);
            Major = new MajorRepository(_context);
            Notification = new NotificationRepository(_context);
            Course_Offering = new Course_OfferingRepository(_context);

        }

        public async Task<int> CompleteAsync()
        {
            return await _context.SaveChangesAsync();
        }
        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
