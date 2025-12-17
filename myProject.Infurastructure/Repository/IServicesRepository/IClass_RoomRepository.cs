using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using myProject.Domain.Model;

namespace myProject.Infurastructure.Repository.IServicesRepository
{
    public interface IClass_RoomRepository : IServiceRepository<Class_Room>
    {
        public void Update(Class_Room class_Room);
    }
}
