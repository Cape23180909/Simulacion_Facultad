namespace Simulacion_Facultad.Models;

public class EstadoSimulacion
{
    public int Year { get; set; } = 0;
    public double[] EstudiantesPorYear { get; set; }
    public double[] RepetidoresPorYear { get; set; }
    public double[] NuevosPorYear { get; set; }
    public double TotalMatriculados { get; set; } = 0;
    public double TotalGraduados { get; set; } = 0;
    public double TotalAbandonos { get; set; } = 0;

    public HistorialSimulacion Historial { get; set; } = new HistorialSimulacion();
    public bool EnEjecucion { get; set; } = false;
    public int VelocidadAnimacion { get; set; } = 500;
    public bool MostrarConfig { get; set; } = false;

    public List<string> Alertas { get; set; } = new List<string>();
    public List<string> Recomendaciones { get; set; } = new List<string>();

    public EstadoSimulacion(int totalYears)
    {
        EstudiantesPorYear = new double[totalYears + 1];
        RepetidoresPorYear = new double[totalYears];
        NuevosPorYear = new double[totalYears];
    }

    public void Reiniciar()
    {
        Year = 0;
        Array.Fill(EstudiantesPorYear, 0);
        Array.Fill(RepetidoresPorYear, 0);
        Array.Fill(NuevosPorYear, 0);
        TotalMatriculados = 0;
        TotalGraduados = 0;
        TotalAbandonos = 0;
        Historial = new HistorialSimulacion();
        Alertas.Clear();
        Recomendaciones.Clear();
    }
}