using SistemaMedico.Application.DTOs;

namespace SistemaMedico.Application.Interfaces;

public interface IPatientRepository
{
    Task<IEnumerable<PatientDto>> GetAllAsync();

    Task<PatientDto?> GetByIdAsync(int id);

    Task CreateAsync(PatientDto patient);

    Task UpdateAsync(PatientDto patient);

    Task DeleteAsync(int id);
}