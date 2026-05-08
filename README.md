# Sistema de Gestión Médica

Sistema de gestión médica desarrollado con .NET y Angular

---

## Tecnologías Utilizadas

- **Backend**: C# / .NET 10 / Dapper / SQL Server(stored procedures)
- **Frontend**: Angular 21/ HttpClient / Angular Material / CSS Moderno / Flexbox / Grid
- **Arquitectura**: Clean Architecture (Domain, Application, Infrastructure, API)

---

## Requisitos de instalacion
- .NET SDK 10
- SQL server
- SQL Server Management Studio (SSMS)
- Node.js
- Angular CLI
- IDE Visual Studio Code

---

## Funcionalidades Principales

### 1. Gestión de Pacientes
- **CRUD Completo:** 
  * Creación
  * Lectura
  * Actualización
  * Eliminación
- **Campos:** ID, Nombres, apellidos, fecha nacimiento, género, dirección, teléfono y email.
- **Validaciones:** Control de datos obligatorios.

### 2. Gestión de Citas
- **CRUD Completo:** Gestión de citas vinculadas a pacientes.
- **Estados:** Manejo de estados (Confirmada, Cancelada, completada, Pendiente, No asistio) mediante Enums.
- **Validación de Horarios:** Evita elegir una fecha y hora pasada.
- **Filtros:** Búsqueda y filtrado de citas por paciente o fecha.

---

## 📋 Estructura del Proyecto

```
/
├── backend/
│   ├── SistemaMedico.API             # Punto de entrada de la API
│   ├── SistemaMedico.Application     # Lógica de aplicación e interfaces
│   ├── SistemaMedico.Domain          # Entidades y objetos de valor
│   └── SistemaMedico.Infrastructure  # Repositorios y persistencia (Dapper)
├── frontend/
│   └── sistema-medico-web            # Aplicación Angular 17+
└── database/
    └── script.sql                    # Script de creación de DB y Stored Procedures
```

---

## Ejecución
- Clonar el repositorio

### Backend
1. Ir  a `cd backend/SistemaMedico.API`.
3. Ejecutar `dotnet run --project SistemaMedico.API`.

### Frontend
1. Ir a `cd frontend/sistema-medico-web`.
3. Ejecutar `ng serve` para iniciar el servidor.

### Base de Datos
1. Ejecutar el archivo `database/script.sql` en su instancia de SQL Server para crear las tablas y procedimientos almacenados.

---

## Endpoints
### Pacientes
| Método | Endpoint | Descripción |
|---|---|---|
| GET | `/api/Patients` | Obtiene el listado de todos los pacientes registrados. |
| GET | `/api/Patients/{id}` | Obtiene los detalles de un paciente específico mediante su ID. |
| POST | `/api/Patients` | Registra un nuevo paciente en el sistema. |
| PUT | `/api/Patients/{id}` | Actualiza la información de un paciente existente. |
| DELETE | `/api/Patients/{id}` | Elimina un paciente (valida que no tenga citas asociadas antes de borrar). |

### Citas
| Método | Endpoint | Descripción |
|---|---|---|
| GET | `/api/Appointments` | Obtiene el listado de todas las citas médicas programadas. |
| GET | `/api/Appointments/{id}` | Obtiene la información detallada de una cita específica. |
| POST | `/api/Appointments` | Crea una nueva cita médica. |
| PUT | `/api/Appointments/{id}` | Modifica los datos de una cita médica ya existente. |
| DELETE | `/api/Appointments/{id}` | Elimina una cita médica del sistema. |
---

## Capturas
### Pacientes
![Listado de pacientes](assets/pacientes.png)
![Buscar Paciente](assets/buscarPaciente.png)
![Crear Paciente](assets/crearPaciente.png)
![Editar datos del Paciente](assets/editarPaciente.png)
![Eliminar Paciente](assets/eliminaPaciente.png)
![No se elimina si el paciente tiene citas](assets/noEliminarPaciente.png)
### Citas
![Listado de citas](assets/citas.png)
![Buscar Cita](assets/buscarCita.png)
![Crear Cita](assets/crearCita.png)
![Editar datos de la Cita](assets/editarCita.png)
![Eliminar Cita](assets/eliminarCita.png)

## Swagger
![Endpoints de citas](assets/swagger1.png)
![Endpoint de Pacientes](assets/swagger2.png)