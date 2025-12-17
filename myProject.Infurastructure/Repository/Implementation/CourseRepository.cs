using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using myProject.Domain.Model;
using myProject.Infurastructure.Data;
using myProject.Infurastructure.Repository.IServicesRepository;

namespace myProject.Infurastructure.Repository.Implementation
{
    public class CourseRepository : ServiceRepository<Course>, ICourseRepository
    {
        private readonly SMS_ProjectAppDpContext _context;
        public CourseRepository(SMS_ProjectAppDpContext context) : base(context)
        {
            _context = context;
        }
    }
}
