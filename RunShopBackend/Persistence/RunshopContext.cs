using Microsoft.EntityFrameworkCore;

namespace RunShopBackend.Persistence
{
    public class RunshopContext : DbContext, IRunshopContext
    {
        public RunshopContext(DbContextOptions<RunshopContext> options)
        : base(options)
        {
        }

        public Task<User?> GetUserById(long id)
        {
            return Users.FindAsync(id).AsTask();
        }
        
        public IAsyncEnumerable<User> GetUsers()
        {
            return Users.AsAsyncEnumerable();
        }

        public Task<int> SaveChangesAsync()
        {
            return base.SaveChangesAsync();
        }
        public DbSet<User> Users { get; set; }
    }
}
