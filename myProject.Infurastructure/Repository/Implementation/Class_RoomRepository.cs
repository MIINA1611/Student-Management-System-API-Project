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
    public class Class_RoomRepository : ServiceRepository<Class_Room>, IClass_RoomRepository
    {
        private readonly SMS_ProjectAppDpContext _context;
        public Class_RoomRepository(SMS_ProjectAppDpContext context) : base(context)
        {
            _context = context;
        }

        public void Update(Class_Room class_Room)
        {
            _context.Class_Rooms.Update(class_Room);
        }
    }
}
