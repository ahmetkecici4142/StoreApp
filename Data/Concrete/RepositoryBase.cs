using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Data.Abstract;
using Microsoft.EntityFrameworkCore;

namespace Data.Concrete
{
    public class RepositoryBase<T>(StoreAppContext context) : IRepositoryBase<T>
    where T : class
    {
        public IQueryable<T> FindAll(bool trackChanges = true)
        {
            return trackChanges ?
            context.Set<T>() :
            context.Set<T>().AsNoTracking();
        }



        public List<T> GetAll()
        {
            return context.Set<T>().ToList();
        }
        public T? FindBy(Expression<Func<T, bool>> expression, bool trackChanges)
        {
            return trackChanges ? context.Set<T>().FirstOrDefault(expression)
            : context.Set<T>().Where(expression).AsNoTracking().SingleOrDefault();
        }

        public int Count()
        {
            return context.Set<T>().Count();
        }

        public void Create(T entity)
        {
            context.Set<T>().Add(entity);
        }

        public void Update(T entity)
        {
            throw new NotImplementedException();
        }
    }
}