namespace Reservas.Abstracciones;

/// <summary>Una regla del negocio no se cumple (horario ocupado, fechas inválidas, etc.).</summary>
public class ReglaNegocioException : Exception
{
    public ReglaNegocioException(string mensaje) : base(mensaje) { }
}

public class NoEncontradoException : Exception
{
    public NoEncontradoException(string entidad, object id) : base($"{entidad} {id} no existe.") { }
}

/// <summary>El usuario está autenticado pero no puede operar sobre ese recurso.</summary>
public class AccesoDenegadoException : Exception
{
    public AccesoDenegadoException() : base("No tiene permiso para operar sobre este recurso.") { }
}
