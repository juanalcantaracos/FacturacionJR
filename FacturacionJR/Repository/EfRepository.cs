using FacturacionJR.Model;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace FacturacionJR.Repository
{
    public class EfRepository<T, TKey> where T : class
    {
        protected readonly ApplicationContext context;

        public EfRepository(ApplicationContext context)
        {
            this.context = context;
        }

        public T Get(TKey id)
        {
            return context.Set<T>().Find(id);
        }

        public IQueryable<T> Query(Expression<Func<T, bool>>? predicate = null)
        {
            IQueryable<T> query;

            if (predicate == null)
            {
                query = context.Set<T>();
            }
            else
            {
                query = context.Set<T>().Where(predicate);
            }

            return query;
        }

        public void Add(T entity)
        {
            context.Set<T>().Add(entity);
        }

        public void AddMany(IEnumerable<T>? entities)
        {
            if (entities != null)
            {
                context.Set<T>().AddRange(entities);
            }
        }

        public void Update(T entity)
        {
            context.Set<T>().Attach(entity);
            context.Entry(entity).State = EntityState.Modified;
        }

        public void Delete(T entity)
        {
            context.Set<T>().Remove(entity);
        }

        public int SaveChanges()
        {
            return context.SaveChanges();
        }
    }
}