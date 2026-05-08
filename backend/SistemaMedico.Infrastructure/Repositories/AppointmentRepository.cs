using Dapper;
using System.Data;
using SistemaMedico.Application.DTOs;
using SistemaMedico.Application.Interfaces;

namespace SistemaMedico.Infrastructure.Repositories;

public class AppointmentRepository : IAppointmentRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public AppointmentRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<AppointmentDto>> GetAllAsync()
    {
        using var connection = _connectionFactory.CreateConnection();
        var sql = @"
            SELECT a.*, (p.FirstName + ' ' + p.LastName) as PatientName 
            FROM Appointments a 
            INNER JOIN Patients p ON a.PatientId = p.Id";

        return await connection.QueryAsync<AppointmentDto>(sql);
    }

    public async Task<AppointmentDto?> GetByIdAsync(int id)
    {
        using var connection = _connectionFactory.CreateConnection();
        var sql = @"
            SELECT a.*, (p.FirstName + ' ' + p.LastName) as PatientName 
            FROM Appointments a 
            INNER JOIN Patients p ON a.PatientId = p.Id
            WHERE a.Id = @Id";

        return await connection.QueryFirstOrDefaultAsync<AppointmentDto>(sql, new { Id = id });
    }

    public async Task CreateAsync(AppointmentDto appointment)
    {
        using var connection = _connectionFactory.CreateConnection();

        await connection.ExecuteAsync(
            "sp_CreateAppointment",
            new
            {
                appointment.PatientId,
                appointment.DoctorName,
                appointment.AppointmentDate,
                appointment.Status,
                appointment.Reason,
                appointment.Diagnosis,
                appointment.Treatment
            },
            commandType: CommandType.StoredProcedure
        );
    }

    public async Task UpdateAsync(AppointmentDto appointment)
    {
        using var connection = _connectionFactory.CreateConnection();

        await connection.ExecuteAsync(
            "sp_UpdateAppointment",
            new
            {
                appointment.Id,
                appointment.PatientId,
                appointment.DoctorName,
                appointment.AppointmentDate,
                appointment.Status,
                appointment.Reason,
                appointment.Diagnosis,
                appointment.Treatment
            },
            commandType: CommandType.StoredProcedure
        );
    }

    public async Task DeleteAsync(int id)
    {
        using var connection = _connectionFactory.CreateConnection();

        await connection.ExecuteAsync(
            "sp_DeleteAppointment",
            new { Id = id },
            commandType: CommandType.StoredProcedure
        );
    }

    public async Task<bool> AnyByPatientIdAsync(int patientId)
    {
        using var connection = _connectionFactory.CreateConnection();
        var sql = "SELECT COUNT(1) FROM Appointments WHERE PatientId = @PatientId";
        var count = await connection.ExecuteScalarAsync<int>(sql, new { PatientId = patientId });
        return count > 0;
    }
}