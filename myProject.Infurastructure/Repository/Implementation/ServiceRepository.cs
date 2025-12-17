using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using myProject.Infurastructure.Data;

namespace myProject.Infurastructure.Repository.Implementation
{
    public class ServiceRepository<T> : IServiceRepository<T> where T : class
    {
        private readonly SMS_ProjectAppDpContext _context;
        private readonly DbSet<T> _dbSet;
        public ServiceRepository(SMS_ProjectAppDpContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }
        public async Task AddAsync(T Entity)
        {
           await _dbSet.AddAsync(Entity);
        }
        public async Task AddRangeAsync(List<T> Entity)
        {
            await _dbSet.AddRangeAsync(Entity);
        }
        public void DeleteAlways(T Entites)
        {
            _dbSet.Remove(Entites);
        }

        public void DeleteRange(List<T> Entites)
        {
            _dbSet.RemoveRange(Entites);
        }

        public async Task<List<T>> GetAll(System.Linq.Expressions.Expression<Func<T, bool>>? predication = null, string? wordInclude = null)
        {
            IQueryable<T> query = _dbSet;

            if (predication != null)
            {
                query = query.Where(predication);
            }
            if (wordInclude != null)
            {
                foreach (var include in wordInclude.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    query = query.Include(include);
                }
            }
            return await query.ToListAsync();
        }

        public async Task<T> GetBy(System.Linq.Expressions.Expression<Func<T, bool>>? predication = null, string? wordInclude = null, bool asNoTracking = false)
        {
            IQueryable<T> query = _dbSet;
            if (asNoTracking)
                query = query.AsNoTracking();

            if (predication != null)
            {
                query = query.Where(predication);
            }
            if (wordInclude != null)
            {
                foreach (var include in wordInclude.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    query = query.Include(include);
                }
            }
            return await query.SingleOrDefaultAsync();
        }

        public void Update(T Entity)
        {
            _dbSet.Update(Entity);
        }
    }
}

