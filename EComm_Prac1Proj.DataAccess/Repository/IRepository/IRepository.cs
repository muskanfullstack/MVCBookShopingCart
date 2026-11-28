using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace EComm_Prac1Proj.DataAccess.Repository.IRepository
{
    public interface IRepository<T> where T : class
    {
        void Add(T entity);
        void Update(T entity);

        T Get(int id);
        void Remove(int id);
        void Remove(T entity);
        void RemoveRange(IEnumerable<T> values);

        //return whole list of books
        IEnumerable<T> GetAll(Expression<Func<T,bool>>Filter=null,
            Func<IQueryable<T>,IOrderedQueryable<T>> orderBy=null,
            string IncludeProperties=null);

        //for getting specific book info on which user has clicked for ex id=3
        T FirstOrDefault(Expression<Func<T,bool>> filter=null,
            string IncludeProperties = null); /// will add Category,covettype 
    }
}
