using Microsoft.Extensions.DependencyInjection;
using Reservas.Abstracciones;

namespace Reservas.Datos;

/// <summary>La capa Datos registra sus propias dependencias. El proyecto Web solo llama a AddDatos().</summary>
public static class RegistroDatos
{
    public static IServiceCollection AddDatos(this IServiceCollection servicios)
    {
        servicios.AddSingleton<IRepositorioSalas, RepositorioSalas>();
        servicios.AddSingleton<IRepositorioReservas, RepositorioReservas>();
        servicios.AddSingleton<IRepositorioUsuarios, RepositorioUsuarios>();
        return servicios;
    }
}
