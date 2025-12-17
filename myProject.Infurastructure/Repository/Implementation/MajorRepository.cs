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
    public class MajorRepository : ServiceRepository<Major>, IMajorRepository
    {
        private readonly SMS_ProjectAppDpContext _context;
        public MajorRepository(SMS_ProjectAppDpContext context) : base(context)
        {
            _context = context;
        }

        public void Update(Major major)
        {
            _context.Update(major);
        }
    }
}
