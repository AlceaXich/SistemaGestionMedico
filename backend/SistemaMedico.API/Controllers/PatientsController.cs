using Microsoft.AspNetCore.Mvc;
using SistemaMedico.Application.DTOs;
using SistemaMedico.Application.Interfaces;

namespace SistemaMedico.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PatientsController : ControllerBase
{
    private readonly IPatientRepository _patientRepository;
    private readonly IAppointmentRepository _appointmentRepository;

    public PatientsController(IPatientRepository patientRepository, IAppointmentRepository appointmentRepository)
    {
        _patientRepository = patientRepository;
        _appointmentRepository = appointmentRepository;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var patients = await _patientRepository.GetAllAsync();

        return Ok(patients);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var patient = await _patientRepository.GetByIdAsync(id);

        if (patient == null)
            return NotFound();

        return Ok(patient);
    }

    [HttpPost]
    public async Task<IActionResult> Create(PatientDto patient)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(patient.FirstName))
            {
                return BadRequest("Nombre requerido");
            }

            await _patientRepository.CreateAsync(patient);

            return Ok(new
            {
                message = "Paciente creado satisfactoriamente"
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                message = ex.Message
            });
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, PatientDto patient)
    {
        patient.Id = id;

        await _patientRepository.UpdateAsync(patient);

        return Ok(new
        {
            message = "Paciente actualizado satisfactoriamente"
        });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var patient = await _patientRepository.GetByIdAsync(id);

            if (patient == null)
            {
                return NotFound(new
                {
                    message = "Paciente no encontrado"
                });
            }

            var hasAppointments = await _appointmentRepository.AnyByPatientIdAsync(id);

            if (hasAppointments)
            {
                return BadRequest(new
                {
                    message = "No se puede eliminar el paciente porque tiene citas registradas"
                });
            }

            await _patientRepository.DeleteAsync(id);

            return Ok(new
            {
                message = "Paciente eliminado satisfactoriamente"
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                message = "Error interno: " + ex.Message
            });
        }
    }
}