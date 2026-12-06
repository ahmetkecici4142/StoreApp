using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Data.Abstract
{
    public interface IRepositoryBase<T>
    {
        List<T> GetAll();
        IQueryable<T> FindAll(bool trackChanges);
        T? FindBy(Expression<Func<T, bool>> expression, bool trackChanges);

        int Count();
        void Create(T entity);
        void Update(T entity);
    }
}