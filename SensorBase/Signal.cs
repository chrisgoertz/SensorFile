/**
 * 2025-08-10
 * Christian Goertz
 * Implementation of the signal class.
 * This class contains a measurement series.
 *
 * */


namespace de.ncdf.SensorBase;

public class Signal
{

    public List<(double angle, double value)> Series { get; private set; } = new();

    public double Turns
    {
        get => double.Floor(Series.Max(a => a.angle) / Series.Min(a => a.angle));
    }

    public void Put(double angle, double value) =>
      Series.Add((angle, value));

    public void Sort() =>
      Series.Sort((a, b) => a.angle.CompareTo(b.angle));

    public (double, double)[] AsArray()
    {
        Series.Sort();
        return Series.ToArray();
    }

    public double[] Export(int turn, int count)
    {
        if (!Utils.IsPowerOfTwo(count))
            throw new ArgumentException("Count muss eine Zweierpotenz sein!");

        var data = Series
          .Where(x => (int)(x.angle) / 360.0 == turn)
          .Select(x => x.value)
          .ToList();

        if (data.Count == 0)
            throw new ArgumentException($"Keine Daten für Runde {turn} gefunden");

        return Utils.ScaleSignal(data.ToArray(), count);
    }




}
