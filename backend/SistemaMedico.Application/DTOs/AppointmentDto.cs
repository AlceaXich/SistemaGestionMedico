using SistemaMedico.Domain.Enums;

namespace SistemaMedico.Application.DTOs;

public class AppointmentDto
{
    public int Id { get; set; }

    public int PatientId { get; set; }
    
    public string PatientName { get; set; } = string.Empty;

    public string DoctorName { get; set; } = string.Empty;

    public DateTime AppointmentDate { get; set; }

    public AppointmentStatus Status { get; set; }

    public string Reason { get; set; } = string.Empty;

    public string Diagnosis { get; set; } = string.Empty;

    public string Treatment { get; set; } = string.Empty;
}