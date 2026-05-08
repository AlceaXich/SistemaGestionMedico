using Dapper;
using System.Data;
using SistemaMedico.Application.DTOs;
using SistemaMedico.Application.Interfaces;

namespace SistemaMedico.Infrastructure.Repositories;

public class PatientRepository : IPatientRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public PatientRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<PatientDto>> GetAllAsync()
    {
        using var connection = _connectionFactory.CreateConnection();

        return await connection.QueryAsync<PatientDto>(
            "sp_GetPatients",
            commandType: CommandType.StoredProcedure
        );
    }

    public async Task<PatientDto?> GetByIdAsync(int id)
    {
        using var connection = _connectionFactory.CreateConnection();

        return await connection.QueryFirstOrDefaultAsync<PatientDto>(
            "sp_GetPatientById",
            new { Id = id },
            commandType: CommandType.StoredProcedure
        );
    }

    public async Task CreateAsync(PatientDto patient)
    {
        using var connection = _connectionFactory.CreateConnection();

        await connection.ExecuteAsync(
            "sp_CreatePatient",
            new
            {
                patient.FirstName,
                patient.LastName,
                patient.BirthDate,
                patient.Gender,
                patient.Address,
                patient.Phone,
                patient.Email
            },
            commandType: CommandType.StoredProcedure
        );
    }

    public async Task UpdateAsync(PatientDto patient)
    {
        using var connection = _connectionFactory.CreateConnection();

        await connection.ExecuteAsync(
            "sp_UpdatePatient",
            new
            {
                patient.Id,
                patient.FirstName,
                patient.LastName,
                patient.BirthDate,
                patient.Gender,
                patient.Address,
                patient.Phone,
                patient.Email
            },
            commandType: CommandType.StoredProcedure
        );
    }

    public async Task DeleteAsync(int id)
    {
        using var connection = _connectionFactory.CreateConnection();

        await connection.ExecuteAsync(
            "sp_DeletePatient",
            new { Id = id },
            commandType: CommandType.StoredProcedure
        );
    }
}