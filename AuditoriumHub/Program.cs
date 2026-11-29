using AuditoriumHub.DataAccess.Memory.Context;
using AuditoriumHub.DataAccess.Memory.UnitOfWork;
using AuditoriumHub.DataModel.Entities;
using AuditoriumHub.DataModel.Entities.Users;
using AuditoriumHub.DataModel.Enums;
using AuditoriumHub.Services.Memory.Services;

var context = new MemoryDbContext();
var unitOfWork = new UnitOfWorkMemory(context);

var budynekService = new BudynekService(unitOfWork);
var salaService = new SalaService(unitOfWork);
var uzytkownikService = new UzytkownikService(unitOfWork);
var rezerwacjaService = new RezerwacjaService(unitOfWork);
var harmonogramService = new HarmonogramService(unitOfWork);
var wyposazenieService = new WyposazenieService(unitOfWork);

Console.WriteLine("AuditoriumHub - aplikacja uruchomiona.");
