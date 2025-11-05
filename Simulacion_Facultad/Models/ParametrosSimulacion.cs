namespace Simulacion_Facultad.Models;

public class ParametrosSimulacion
{
    public int X { get; set; } = 100;  // Estudiantes que entran por year
    public double A1 { get; set; } = 60;  // % pasan a segundo del primer year
    public double B1 { get; set; } = 20;  // % abandonan del primer year
    public double C1 { get; set; } = 20;  // % repiten del primer year
    public double Ai { get; set; } = 70;  // % pasan al siguiente del i-esimo year
    public double Bi { get; set; } = 15;  // % abandonan del i-esimo year
    public double Ci { get; set; } = 15;  // % repiten del i-esimo year
    public int TotalYears { get; set; } = 5;  // Duracion de la carrera
}