using System.Data;

namespace SistemaMedico.Application.Interfaces;

public interface IDbConnectionFactory
{
    IDbConnection CreateConnection();
}