namespace Lab1;

public static class Function
{
    public static double Calculate(double x)
    {
        if (double.IsNaN(x) || double.IsInfinity(x))
            throw new ArgumentOutOfRangeException(nameof(x), "Аргумент должен быть конечным числом.");

        double sin = BasicMath.Sin(x);
        double cos = BasicMath.Cos(x);

        if (x >= 0.0)
        {
            return BasicMath.Abs(sin * sin - cos);
        }

        // Защита от небольших отрицательных погрешностей около cos(x) = 0.
        if (cos < 0.0 && cos > -1e-14)
            cos = 0.0;

        if (sin <= 0.0)
            throw new ArgumentOutOfRangeException(nameof(x),
                "Для второй ветви необходимо sin(x) > 0.");

        if (cos < 0.0)
            throw new ArgumentOutOfRangeException(nameof(x),
                "Для второй ветви необходимо cos(x) >= 0.");

        return BasicMath.Ln(sin) + BasicMath.Sqrt(cos);
    }
}
