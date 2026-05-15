using SmartClinic.Application.DTOs.Appointment;
using SmartClinic.Application.Interfaces.Services.Base;

namespace SmartClinic.Application.Interfaces.Services.Appointment;

public interface IAppointmentService
    : IBaseService<
        AppointmentResponseDto,
        CreateAppointmentDto,
        UpdateAppointmentDto,
        int>
{
    Task<IEnumerable<AppointmentResponseDto>> SearchAsync(AppointmentSearchDto dto);

    Task CancelAsync(int id);

    Task RescheduleAsync(int id, RescheduleAppointmentDto dto);

    Task UpdateStatusAsync(int id, UpdateAppointmentStatusDto dto);

    Task<IEnumerable<AppointmentResponseDto>> GetDoctorScheduleAsync(int doctorId);

    Task<IEnumerable<AppointmentResponseDto>> GetPatientAppointmentsAsync(int patientId);
}