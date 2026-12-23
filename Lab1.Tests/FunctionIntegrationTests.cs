using Lab1;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lab1.Tests;

[TestClass]
public class FunctionIntegrationTests
{
    private const double Tolerance = 1e-9;

    [TestMethod]
    public void Calculate_AtZero_UsesFirstBranch()
    {
        // |sin(0)^2 - cos(0)| = |0 - 1| = 1.
        Assert.AreEqual(1.0, Function.Calculate(0.0), Tolerance);
    }

    [TestMethod]
    public void Calculate_PositiveArgument_UsesFirstBranch()
    {
        Assert.AreEqual(1.0, Function.Calculate(BasicMath.Pi / 2.0), Tolerance);
        Assert.AreEqual(1.0, Function.Calculate(BasicMath.Pi), Tolerance);
    }

    [TestMethod]
    public void Calculate_NegativeArgumentInDomain_UsesSecondBranch()
    {
        // x = -3Pi/2: sin(x) = 1, cos(x) = 0,
        // ln(1) + sqrt(0) = 0.
        Assert.AreEqual(0.0, Function.Calculate(-3.0 * BasicMath.Pi / 2.0), Tolerance);

        // x = -7Pi/4: результат ln(sqrt(2)/2) + sqrt(sqrt(2)/2).
        Assert.AreEqual(0.494322824973742, Function.Calculate(-7.0 * BasicMath.Pi / 4.0), Tolerance);
    }

    [TestMethod]
    public void Calculate_NegativeArgumentOutsideDomain_Throws()
    {
        Assert.ThrowsException<ArgumentOutOfRangeException>(() => Function.Calculate(-1.0));
        Assert.ThrowsException<ArgumentOutOfRangeException>(() =>
            Function.Calculate(-2.0 * BasicMath.Pi));
    }

    [TestMethod]
    public void Calculate_NonFiniteArgument_Throws()
    {
        Assert.ThrowsException<ArgumentOutOfRangeException>(() => Function.Calculate(double.NaN));
        Assert.ThrowsException<ArgumentOutOfRangeException>(() => Function.Calculate(double.PositiveInfinity));
    }

    [TestMethod]
    public void Calculate_FirstBranch_CombinesSinCosAndAbs()
    {
        // x = Pi / 3
        // sin(Pi/3)^2 = 3/4
        // cos(Pi/3) = 1/2
        // |3/4 - 1/2| = 0.25

        Assert.AreEqual(
            0.25,
            Function.Calculate(BasicMath.Pi / 3.0),
            Tolerance
        );
    }

    [TestMethod]
    public void Calculate_FirstBranch_HandlesNegativeCosine()
    {
        // x = 2Pi / 3
        // sin(x)^2 = 3/4
        // cos(x) = -1/2
        // |3/4 - (-1/2)| = 1.25

        Assert.AreEqual(
            1.25,
            Function.Calculate(2.0 * BasicMath.Pi / 3.0),
            Tolerance
        );
    }

    [TestMethod]
    public void Calculate_SecondBranch_CombinesLnAndSqrt()
    {
        // x = -5Pi / 3
        // sin(x) = sqrt(3)/2
        // cos(x) = 1/2
        // ln(sqrt(3)/2) + sqrt(1/2)

        Assert.AreEqual(
            0.563265744960658,
            Function.Calculate(-5.0 * BasicMath.Pi / 3.0),
            Tolerance
        );
    }

    [TestMethod]
    public void Calculate_SecondBranch_HandlesZeroCosine()
    {
        // x = -3Pi / 2
        // ln(1) + sqrt(0) = 0

        Assert.AreEqual(
            0.0,
            Function.Calculate(-3.0 * BasicMath.Pi / 2.0),
            Tolerance
        );
    }

    [TestMethod]
    public void Calculate_SecondBranch_NegativeCosineThrows()
    {
        // x = -5Pi / 4
        // sin(x) > 0, но cos(x) < 0.
        // Корень из отрицательного числа не определён.

        Assert.ThrowsException<ArgumentOutOfRangeException>(
            () => Function.Calculate(-5.0 * BasicMath.Pi / 4.0)
        );
    }

    [TestMethod]
    public void Calculate_FirstBranch_IsPeriodic()
    {
        // Первая ветвь состоит из периодических функций.
        // f(x) = f(x + 2Pi).

        double x = BasicMath.Pi / 3.0;

        Assert.AreEqual(
            Function.Calculate(x),
            Function.Calculate(x + 2.0 * BasicMath.Pi),
            Tolerance
        );
    }
}