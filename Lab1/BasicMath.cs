namespace Lab1;

/// <summary>
/// Базовые математические функции без использования System.Math.
/// </summary>
public static class BasicMath
{
    public const double Pi = 3.14159265358979323846;
    private const double Epsilon = 1e-15;
    private const int MaxIterations = 10000;

    public static double Abs(double x)
    {
        return x < 0 ? -x : x;
    }

    public static double Power(double x, int exponent)
    {
        if (exponent == 0)
            return 1.0;

        long n = exponent;
        bool negativeExponent = n < 0;
        if (negativeExponent)
            n = -n;

        double result = 1.0;
        double factor = x;

        // Быстрое возведение в целую степень.
        while (n > 0)
        {
            if ((n & 1) == 1)
                result *= factor;

            factor *= factor;
            n >>= 1;
        }

        if (negativeExponent)
        {
            if (result == 0.0)
                throw new DivideByZeroException("Нельзя возвести ноль в отрицательную степень.");

            result = 1.0 / result;
        }

        return result;
    }

    private static double NormalizeAngle(double x)
    {
        // Сводим аргумент к промежутку [-Pi; Pi], чтобы ряд быстрее сходился.
        while (x > Pi)
            x -= 2.0 * Pi;

        while (x < -Pi)
            x += 2.0 * Pi;

        return x;
    }

    public static double Sin(double x)
    {
        x = NormalizeAngle(x);

        double sum = x;
        double term = x;

        for (int n = 1; n < MaxIterations; n++)
        {
            term *= -(x * x) / ((2.0 * n) * (2.0 * n + 1.0));
            sum += term;

            if (Abs(term) < Epsilon)
                break;
        }

        // Убираем малую погрешность вычислений около математического нуля.
        return Abs(sum) < Epsilon ? 0.0 : sum;
    }

    public static double Cos(double x)
    {
        x = NormalizeAngle(x);

        double sum = 1.0;
        double term = 1.0;

        for (int n = 1; n < MaxIterations; n++)
        {
            term *= -(x * x) / ((2.0 * n - 1.0) * (2.0 * n));
            sum += term;

            if (Abs(term) < Epsilon)
                break;
        }

        return Abs(sum) < Epsilon ? 0.0 : sum;
    }

    private static double LnUnitInterval(double x)
    {
        // ln(x) = 2 * (z + z^3/3 + z^5/5 + ...),
        // где z = (x - 1) / (x + 1).
        double z = (x - 1.0) / (x + 1.0);
        double zSquared = z * z;
        double term = z;
        double sum = 0.0;

        for (int n = 0; n < MaxIterations; n++)
        {
            double add = term / (2.0 * n + 1.0);
            sum += add;

            if (Abs(add) < Epsilon)
                break;

            term *= zSquared;
        }

        return 2.0 * sum;
    }

    public static double Ln(double x)
    {
        if (x <= 0.0)
            throw new ArgumentOutOfRangeException(nameof(x), "Аргумент логарифма должен быть положительным.");

        if (double.IsNaN(x) || double.IsInfinity(x))
            throw new ArgumentOutOfRangeException(nameof(x), "Аргумент должен быть конечным числом.");

        if (x == 1.0)
            return 0.0;

        // Приводим аргумент к диапазону [1; 2).
        // ln(x) = ln(m) + k * ln(2).
        int k = 0;
        double m = x;

        while (m < 1.0)
        {
            m *= 2.0;
            k--;
        }

        while (m >= 2.0)
        {
            m /= 2.0;
            k++;
        }

        double ln2 = LnUnitInterval(2.0);
        return LnUnitInterval(m) + k * ln2;
    }

    public static double Sqrt(double x)
    {
        if (x < 0.0 || double.IsNaN(x))
            throw new ArgumentOutOfRangeException(nameof(x), "Подкоренное выражение не может быть отрицательным.");

        if (double.IsPositiveInfinity(x))
            throw new ArgumentOutOfRangeException(nameof(x), "Аргумент должен быть конечным числом.");

        if (x == 0.0)
            return 0.0;

        // Метод Ньютона: y(n+1) = (y(n) + x / y(n)) / 2.
        double current = x >= 1.0 ? x : 1.0;

        for (int i = 0; i < MaxIterations; i++)
        {
            double next = 0.5 * (current + x / current);

            if (Abs(next - current) <= Epsilon * next)
                return next;

            current = next;
        }

        return current;
    }
}
