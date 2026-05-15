using AutoMapper;
using SmartClinic.Application.DTOs;
using SmartClinic.Application.DTOs.Appointment;
using SmartClinic.Application.DTOs.Doctor;
using SmartClinic.Application.DTOs.MedicalRecord;
using SmartClinic.Application.DTOs.Patient;
using SmartClinic.Application.DTOs.Prescription;
using SmartClinic.Application.DTOs.User;
using SmartClinic.Domain.Models;

namespace SmartClinic.Application.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // ==============================
        // Appointment
        // ==============================
        CreateMap<Appointment, AppointmentResponseDto>()
            .ForMember(dest => dest.PatientName,
                opt => opt.MapFrom(src => src.Patient != null ? src.Patient.Name : ""))

            .ForMember(dest => dest.DoctorName,
                opt => opt.MapFrom(src => src.Doctor != null ? src.Doctor.Name : ""))

            .ForMember(dest => dest.Notes,
                opt => opt.MapFrom(src => src.Notes));

        CreateMap<CreateAppointmentDto, Appointment>();
        CreateMap<UpdateAppointmentDto, Appointment>();


        // ==============================
        // Doctor
        // ==============================
        CreateMap<Doctor, DoctorResponseDto>();
        CreateMap<CreateDoctorDto, Doctor>();
        CreateMap<UpdateDoctorDto, Doctor>();


        // ==============================
        // Medical Record
        // ==============================
        CreateMap<MedicalRecord, MedicalRecordResponseDto>();


        // ==============================
        // Patient
        // ==============================
        CreateMap<Patient, PatientResponseDto>();
        CreateMap<CreatePatientDto, Patient>()
            .ForMember(dest => dest.UserId,
                opt => opt.MapFrom(src => src.UserId));
        CreateMap<UpdatePatientDto, Patient>();


        // ==============================
        // Prescription
        // ==============================
        CreateMap<Prescriptions, PrescriptionResponseDto>();
        CreateMap<PrescriptionItem, PrescriptionItemDto>();


        // ==============================
        // User
        // ==============================
        CreateMap<User, UserResponseDto>()
            .ForMember(dest => dest.Role,
                opt => opt.MapFrom(src => src.Role.ToString()));
    }
}