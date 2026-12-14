using AuditoriumHub.ServiceAbstractions.Repositories;
using AuditoriumHub.DataModel.Entities;
using AuditoriumHub.DataModel.Entities.Users;
using AuditoriumHub.DataAccess.Memory.Context;
using AuditoriumHub.DataAccess.Memory.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace AuditoriumHub.DataAccess.Memory.UnitOfWork
{
    public class UnitOfWorkDbContext : IUnitOfWork
    {
        public IRepository<Sala> Sale { get; }
        public IRepository<Budynek> Budynki { get; }
        public IRepository<Rezerwacja> Rezerwacje { get; }
        public IRepository<HistoriaRezerwacji> HistoriaRezerwacji { get; }
        public IRepository<Uzytkownik> Uzytkownicy { get; }
        public IRepository<Wyposazenie> Wyposazenia { get; }
        public IRepository<WyposazenieSali> WyposazenieSali { get; }

        private readonly AppDbContext _context;
        private readonly ILogger<UnitOfWorkDbContext> _logger;

        public UnitOfWorkDbContext(AppDbContext context, ILogger<UnitOfWorkDbContext>? logger = null)
        {
            ArgumentNullException.ThrowIfNull(context);

            _context = context;
            _logger = logger ?? NullLogger<UnitOfWorkDbContext>.Instance;

            Sale = new RepositoryDb<Sala>(context);
            Budynki = new RepositoryDb<Budynek>(context);
            Rezerwacje = new RepositoryDb<Rezerwacja>(context);
            HistoriaRezerwacji = new RepositoryDb<HistoriaRezerwacji>(context);
            Uzytkownicy = new RepositoryDb<Uzytkownik>(context);
            Wyposazenia = new RepositoryDb<Wyposazenie>(context);
            WyposazenieSali = new RepositoryDb<WyposazenieSali>(context);
        }

        public void SaveChanges()
        {
            var changeCount = _context.ChangeTracker.Entries()
                .Count(entry => entry.State is EntityState.Added or EntityState.Modified or EntityState.Deleted);

            try
            {
                _context.SaveChanges();
                _logger.LogDebug("Persisted {EntityChangeCount} entity changes", changeCount);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "Failed to persist {EntityChangeCount} entity changes", changeCount);
                throw;
            }
        }
    }
}
