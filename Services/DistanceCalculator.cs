namespace StepsCounter.Services;

// Calcula una distancia aproximada a partir de una longitud de zancada configurable.
public class DistanceCalculator
{
    // Valor medio inicial de zancada; puede personalizarse según la persona usuaria.
    public double StrideLengthMeters { get; set; } = 0.60;

    public double StepsToKilometers(int steps) => (steps * StrideLengthMeters) / 1000.0;
}
