using AuditoriumHub.DataModel.Interfaces;
using AuditoriumHub.ServiceAbstractions.Repositories;
using AuditoriumHub.DataAccess.Memory.Context;
using Microsoft.EntityFrameworkCore;

namespace AuditoriumHub.DataAccess.Memory.Repositories
{
    public class RepositoryDb<T> : IRepository<T>
        where T : class, IEntity
    {
        private readonly DbSet<T> _items;

        public RepositoryDb(AppDbContext context)
        {
            ArgumentNullException.ThrowIfNull(context);

            _items = context.Set<T>();
        }

        public T? GetById(int id)
        {
            return _items.FirstOrDefault(x => x.Id == id);
        }

        public List<T> GetAll()
        {
            return _items.ToList();
        }

        public void Add(T entity)
        {
            if (_items.Any(x => x.Id == entity.Id))
                throw new InvalidOperationException(
                    $"Entity with Id {entity.Id} already exists.");

            _items.Add(entity);
        }

        public void Update(T entity)
        {
            ArgumentNullException.ThrowIfNull(entity);
            var existing = GetById(entity.Id);

            if (existing == null)
                throw new InvalidOperationException(
                    $"Entity with Id {entity.Id} does not exist.");

            if (!ReferenceEquals(existing, entity))
            {
                _items.Entry(existing).State = EntityState.Detached;
                _items.Attach(entity);
            }

            _items.Entry(entity).State = EntityState.Modified;
        }

        public void Delete(int id)
        {
            var existing = GetById(id);

            if (existing == null)
                throw new InvalidOperationException(
                    $"Entity with Id {id} does not exist.");

            _items.Remove(existing);
        }
    }
}
