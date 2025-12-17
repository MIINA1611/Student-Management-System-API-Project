using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using myProject.Infurastructure.Repository.IServicesRepository;

namespace myProject.Infurastructure.Repository
{
    public interface IUnitOfWork : IDisposable
    {
        IApplicationUserRepository ApplicationUser { get; }
        IAttendanceRepository Attendance { get; }
        IClass_RoomRepository Class_Room { get; }
        ICourseRepository Course { get; }
        IDepartmentRepository Department { get; }
        IInstructorRepository Instructor { get; }
        IEnrollmentRepository Enrollment { get; }
        IStudentRepository Student { get; }
        IMajorRepository Major { get; }
        INotificationRepository Notification { get; }
        ICourse_OfferingRepository Course_Offering { get; }
        public Task<int> CompleteAsync();
    }
}
