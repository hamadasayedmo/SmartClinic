using SmartClinic.Domain.Models;
using System;

namespace SmartClinic.Application.Interfaces.Repositories;

public interface IUnitOfWork : IDisposable
{
    IGenericRepository<User, int> Users { get; }
    IGenericRepository<Doctor, int> Doctors { get; }
    IGenericRepository<Patient, int> Patients { get; }
    IGenericRepository<Appointment, int> Appointments { get; }
    IGenericRepository<MedicalRecord, int> MedicalRecords { get; }
    IGenericRepository<Prescriptions, int> Prescriptions { get; }

    Task<int> SaveChangesAsync();
}