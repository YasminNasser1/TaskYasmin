using Task.Data;

namespace Task.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;
        private readonly Dictionary<Type, object> _repositories = new();

        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
        }

        public IGenericRepository<TEntity> GetRepository<TEntity>() where TEntity : class
        {
            var entityType = typeof(TEntity);
            if (!_repositories.TryGetValue(entityType, out var repository))
            {

                repository = new GenericRepository<TEntity>(_context);
                _repositories[entityType] = repository;
            }

            return (IGenericRepository<TEntity>)repository;
        }

        public int SaveChanges()
        {
            return _context.SaveChanges();
        }
    }
}
