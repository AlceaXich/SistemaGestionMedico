using SistemaMedico.Application.DTOs;

namespace SistemaMedico.Application.Interfaces;

public interface IAppointmentRepository
{
    Task<IEnumerable<AppointmentDto>> GetAllAsync();

    Task<AppointmentDto?> GetByIdAsync(int id);

    Task CreateAsync(AppointmentDto appointment);

    Task UpdateAsync(AppointmentDto appointment);

    Task DeleteAsync(int id);

    Task<bool> AnyByPatientIdAsync(int patientId);
}