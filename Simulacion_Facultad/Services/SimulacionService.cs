using Simulacion_Facultad.Models;

namespace Simulacion_Facultad.Services;

public class SimulacionService
{
    private readonly ParametrosSimulacion _parametros;
    private EstadoSimulacion _estado;

    public SimulacionService()
    {
        _parametros = new ParametrosSimulacion();
        _estado = new EstadoSimulacion(_parametros.TotalYears);
    }

    public ParametrosSimulacion ObtenerParametros() => _parametros;
    public EstadoSimulacion ObtenerEstado() => _estado;

    public void ActualizarParametros(ParametrosSimulacion nuevos)
    {
        _parametros.X = nuevos.X;
        _parametros.A1 = nuevos.A1;
        _parametros.B1 = nuevos.B1;
        _parametros.C1 = nuevos.C1;
        _parametros.Ai = nuevos.Ai;
        _parametros.Bi = nuevos.Bi;
        _parametros.Ci = nuevos.Ci;
        _parametros.TotalYears = nuevos.TotalYears;

        if (_estado.EstudiantesPorYear.Length != _parametros.TotalYears + 1)
        {
            _estado = new EstadoSimulacion(_parametros.TotalYears);
        }
    }

    public void SimularYear()
    {
        _estado.Historial.Year.Add(_estado.Year);
        for (int i = 0; i < 5; i++)
        {
            var listaYears = new[] { _estado.Historial.Year1, _estado.Historial.Year2, _estado.Historial.Year3, _estado.Historial.Year4, _estado.Historial.Year5 };
            var listaRepetidores = new[] { _estado.Historial.Repetidores1, _estado.Historial.Repetidores2, _estado.Historial.Repetidores3, _estado.Historial.Repetidores4, _estado.Historial.Repetidores5 };
            var listaNuevos = new[] { _estado.Historial.Nuevos1, _estado.Historial.Nuevos2, _estado.Historial.Nuevos3, _estado.Historial.Nuevos4, _estado.Historial.Nuevos5 };

            if (i < _parametros.TotalYears)
            {
                listaYears[i].Add(_estado.EstudiantesPorYear[i]);
                listaRepetidores[i].Add(_estado.RepetidoresPorYear[i]);
                listaNuevos[i].Add(_estado.NuevosPorYear[i]);
            }
        }

        _estado.Historial.Graduados.Add(_estado.TotalGraduados);
        _estado.Historial.Abandonos.Add(_estado.TotalAbandonos);
        _estado.Historial.Total.Add(_estado.TotalMatriculados);

        var nuevos = new double[_parametros.TotalYears];
        var repetidores = new double[_parametros.TotalYears];
        var nuevosYear = new double[_parametros.TotalYears];

        for (int i = 0; i < _parametros.TotalYears; i++)
        {
            double actual = _estado.EstudiantesPorYear[i];

            if (i == 0)
            {
                nuevos[0] += _parametros.X;
                nuevosYear[0] += _parametros.X;

                double pasa = _parametros.A1 / 100;
                double repite = _parametros.C1 / 100;
                double abandona = _parametros.B1 / 100;

                if (i + 1 < _parametros.TotalYears)
                    nuevos[i + 1] += actual * pasa;
                else
                    _estado.TotalGraduados += actual * pasa;

                nuevos[i] += actual * repite;
                repetidores[i] += actual * repite;
                _estado.TotalAbandonos += actual * abandona;
            }
            else
            {
                double pasa = _parametros.Ai / 100;
                double repite = _parametros.Ci / 100;
                double abandona = _parametros.Bi / 100;

                if (i + 1 < _parametros.TotalYears)
                    nuevos[i + 1] += actual * pasa;
                else
                    _estado.TotalGraduados += actual * pasa;

                nuevos[i] += actual * repite;
                repetidores[i] += actual * repite;
                _estado.TotalAbandonos += actual * abandona;
            }
        }

        _estado.EstudiantesPorYear = nuevos;
        _estado.RepetidoresPorYear = repetidores;
        _estado.NuevosPorYear = nuevosYear;
        _estado.TotalMatriculados = nuevos.Sum();
        _estado.Year++;

        RevisarAlertas();
        ActualizarAnalisis();
    }

    private void RevisarAlertas()
    {
        _estado.Alertas.Clear();

        for (int i = 0; i < _parametros.TotalYears; i++)
        {
            if (_estado.EstudiantesPorYear[i] > _parametros.X * 2)
                _estado.Alertas.Add($"SOBRECAPACIDAD en {i + 1}° year: {(int)_estado.EstudiantesPorYear[i]} estudiantes");

            if (_estado.RepetidoresPorYear[i] > _estado.EstudiantesPorYear[i] * 0.4)
            {
                double porcentaje = (_estado.RepetidoresPorYear[i] / _estado.EstudiantesPorYear[i]) * 100;
                _estado.Alertas.Add($" ALTO NUMERO DE REPETIDORES en {i + 1}° year: {(int)_estado.RepetidoresPorYear[i]} ({porcentaje:.1f}%)");
            }
        }

        if (_estado.Year > 0 && _estado.TotalMatriculados > 0)
        {
            double tasaAbandono = (_estado.TotalAbandonos / (_estado.TotalAbandonos + _estado.TotalMatriculados)) * 100;
            if (tasaAbandono > 30)
                _estado.Alertas.Add($"ALTA DESERCION: {tasaAbandono:.1f}% de estudiantes han abandonado");
        }

        if (_estado.Year >= _parametros.TotalYears)
        {
            double esperados = _parametros.X * _estado.Year / _parametros.TotalYears;
            if (_estado.TotalGraduados < esperados * 0.5)
                _estado.Alertas.Add($"BAJA GRADUACION: Solo {(int)_estado.TotalGraduados} graduados vs {(int)esperados} esperados");
        }
    }

    private void ActualizarAnalisis()
    {
        _estado.Recomendaciones.Clear();

        if (_estado.Year == 0)
        {
            _estado.Recomendaciones.Add("Presiona 'Iniciar Simulacion' para comenzar la proyeccion.");
            _estado.Recomendaciones.Add("Esta herramienta ayuda a planificar recursos y analizar retencion.");
            return;
        }

        double maximo = _estado.EstudiantesPorYear.Take(_parametros.TotalYears).Max();
        _estado.Recomendaciones.Add($"CAPACIDAD MAXIMA: El year con mas estudiantes tiene {(int)maximo} alumnos.");

        int totalSalas = _estado.EstudiantesPorYear.Take(_parametros.TotalYears)
            .Sum(s => (int)Math.Ceiling(s / 30));
        _estado.Recomendaciones.Add($"SALAS NECESARIAS: Se requieren {totalSalas} salas (30 estudiantes/sala).");

        double totalRepetidores = _estado.RepetidoresPorYear.Sum();
        if (totalRepetidores > 0)
        {
            double tasaRepeticion = (totalRepetidores / _estado.TotalMatriculados) * 100;
            _estado.Recomendaciones.Add($"TASA DE REPETICION: {tasaRepeticion:.1f}% ({(int)totalRepetidores} repitiendo)");
        }
    }

    public void AlternarSimulacion() => _estado.EnEjecucion = !_estado.EnEjecucion;

    public void ReiniciarSimulacion()
    {
        _estado.EnEjecucion = false;
        _estado.Reiniciar();
    }
}