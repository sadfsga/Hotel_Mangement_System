namespace Hotel.Repo
{
    public interface IGeneric<T> where T : class
    {
        //Get
        Task<IEnumerable<T>> GetAll();

        //Get By ID
        Task<T?> GEtById(int id);

        //Delete 
        Task<bool> Delete(int id);

        //Post
        Task Add(T entity);

        //update 
        Task update(T entity);

    }
}
