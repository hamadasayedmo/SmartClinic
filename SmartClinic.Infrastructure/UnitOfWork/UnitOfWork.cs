using SmartClinic.Application.Interfaces;
using SmartClinic.Application.Interfaces.Repositories;
using SmartClinic.Domain.Models;
using SmartClinic.Infrastructure.Data;
using SmartClinic.Infrastructure.Repositories.Base;

namespace SmartClinic.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _db;

    public IGenericRepository<User, int> Users { get; }
    public IGenericRepository<Doctor, int> Doctors { get; }
    public IGenericRepository<Patient, int> Patients { get; }
    public IGenericRepository<Appointment, int> Appointments { get; }
    public IGenericRepository<MedicalRecord, int> MedicalRecords { get; }
    public IGenericRepository<Prescriptions, int> Prescriptions { get; }

    public UnitOfWork(AppDbContext db)
    {
        _db = db;
        Users = new BaseRepository<User, int>(db);
        Doctors = new BaseRepository<Doctor, int>(db);
        Patients = new BaseRepository<Patient, int>(db);
        Appointments = new BaseRepository<Appointment, int>(db);
        MedicalRecords = new BaseRepository<MedicalRecord, int>(db);
        Prescriptions = new BaseRepository<Prescriptions, int>(db);
    }

    public async Task<int> SaveChangesAsync()
        => await _db.SaveChangesAsync();

    public void Dispose()
        => _db.Dispose();
}