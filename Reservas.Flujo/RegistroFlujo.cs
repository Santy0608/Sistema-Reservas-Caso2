using Microsoft.Extensions.DependencyInjection;
using Reservas.Abstracciones;

namespace Reservas.Flujo;

public static class RegistroFlujo
{
    public static IServiceCollection AddFlujo(this IServiceCollection servicios)
    {
        servicios.AddSingleton(TimeProvider.System);
        servicios.AddScoped<IServicioReservas, ServicioReservas>();
        servicios.AddScoped<IServicioCuentas, ServicioCuentas>();
        return servicios;
    }
}
