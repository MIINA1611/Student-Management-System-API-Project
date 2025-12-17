using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using myProject.Domain.Model;

namespace myProject.Infurastructure.Repository.IServicesRepository
{
    public interface IMajorRepository : IServiceRepository<Major>
    {
        public void Update(Major major);
    }
}
