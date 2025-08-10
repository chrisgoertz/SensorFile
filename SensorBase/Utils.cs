/**
 * 2025-08-10
 * Christian Goertz
 * Helper Functions.
 *
 * **/

namespace de.ncdf.SensorBase;

public static class Utils
{
    ///
    public static bool IsPowerOfTwo(int x)
    {
        return (x > 0) && ((x & (x - 1)) == 0);
    }

    public static double[] ScaleSignal(double[] input, int newLength)
    {
        double[] output = new double[newLength];
        double scale = (double)input.Length / newLength;

        for (int i = 0; i < newLength; i++)
        {
            double start = i * scale;
            double end = (i + 1) * scale;

            int startIndex = (int)Math.Floor(start);
            int endIndex = (int)Math.Min(Math.Ceiling(end), input.Length);

            double sum = 0;
            int count = 0;
            for (int j = startIndex; j < endIndex; j++)
            {
                sum += input[j];
                count++;
            }
            output[i] = sum / count;
        }
        return output;

    }
}

