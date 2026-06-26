using Hotel.Data;
using Microsoft.EntityFrameworkCore;

namespace Hotel.Repo
{
    public class Generic<T> : IGeneric<T> where T : class
    {
        protected AppDbContext _Connection;

        public Generic(AppDbContext appDbContext)
        {
            _Connection = appDbContext;
        }

        //post
        public virtual async Task Add(T entity)
        {
            await _Connection.Set<T>().AddAsync(entity);
            await _Connection.SaveChangesAsync();
        }

        //Delete
        public async Task<bool> Delete(int id)
        {
            var result = await _Connection.Set<T>().FindAsync(id);

            if (result == null)
                return false;

            _Connection.Set<T>().Remove(result);
            await _Connection.SaveChangesAsync();
            return true;

        }


        //Get
        public virtual async Task<IEnumerable<T>> GetAll()
        {
            return await _Connection.Set<T>().ToListAsync();
        }

        //Get By ID
        public virtual async Task<T?> GEtById(int id)
        {
            return await _Connection.Set<T>().FindAsync(id);
        }

        //Put

        public async Task update(T entity)
        {
            _Connection.Set<T>().Update(entity);
            await _Connection.SaveChangesAsync();
        }
    }
}
