namespace Reservas.Abstracciones;

/// <summary>Datos para crear una reserva.</summary>
public record NuevaReservaDto(int SalaId, DateTime Inicio, DateTime Fin, string Motivo);
