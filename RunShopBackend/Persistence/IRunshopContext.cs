namespace RunShopBackend.Persistence
{
    public interface IRunshopContext
    {
        Task<int> SaveChangesAsync();
        Task<User?> GetUserById(long id);
        IAsyncEnumerable<User> GetUsers();
    }
}
