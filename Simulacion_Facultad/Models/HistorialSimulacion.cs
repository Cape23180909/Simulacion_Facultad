namespace Simulacion_Facultad.Models;

public class HistorialSimulacion
{
    public List<int> Year { get; set; } = new List<int>();
    public List<double> Year1 { get; set; } = new List<double>();
    public List<double> Year2 { get; set; } = new List<double>();
    public List<double> Year3 { get; set; } = new List<double>();
    public List<double> Year4 { get; set; } = new List<double>();
    public List<double> Year5 { get; set; } = new List<double>();
    public List<double> Graduados { get; set; } = new List<double>();
    public List<double> Abandonos { get; set; } = new List<double>();
    public List<double> Total { get; set; } = new List<double>();

    public List<double> Repetidores1 { get; set; } = new List<double>();
    public List<double> Repetidores2 { get; set; } = new List<double>();
    public List<double> Repetidores3 { get; set; } = new List<double>();
    public List<double> Repetidores4 { get; set; } = new List<double>();
    public List<double> Repetidores5 { get; set; } = new List<double>();

    public List<double> Nuevos1 { get; set; } = new List<double>();
    public List<double> Nuevos2 { get; set; } = new List<double>();
    public List<double> Nuevos3 { get; set; } = new List<double>();
    public List<double> Nuevos4 { get; set; } = new List<double>();
    public List<double> Nuevos5 { get; set; } = new List<double>();
}