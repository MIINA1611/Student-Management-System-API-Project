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
    public class Course_OfferingRepository : ServiceRepository<Course_Offering>, ICourse_OfferingRepository
    {
        private readonly SMS_ProjectAppDpContext _context;
        public Course_OfferingRepository(SMS_ProjectAppDpContext context) : base(context)
        {
            _context = context;
        }
    }
}
