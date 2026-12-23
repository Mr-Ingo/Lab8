using Lab1;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lab1.Tests;

[TestClass]
public class BasicMathTests
{
    private const double Tolerance = 1e-10;

    [TestMethod]
    public void Abs_ReturnsAbsoluteValue()
    {
        Assert.AreEqual(5.0, BasicMath.Abs(-5.0), Tolerance);
        Assert.AreEqual(5.0, BasicMath.Abs(5.0), Tolerance);
        Assert.AreEqual(0.0, BasicMath.Abs(0.0), Tolerance);
    }

    [TestMethod]
    public void Power_ReturnsIntegerPower()
    {
        Assert.AreEqual(1.0, BasicMath.Power(7.0, 0), Tolerance);
        Assert.AreEqual(8.0, BasicMath.Power(2.0, 3), Tolerance);
        Assert.AreEqual(0.25, BasicMath.Power(2.0, -2), Tolerance);
        Assert.AreEqual(-8.0, BasicMath.Power(-2.0, 3), Tolerance);
    }

    [TestMethod]
    public void Power_ZeroToNegativePower_Throws()
    {
        Assert.ThrowsException<DivideByZeroException>(() => BasicMath.Power(0.0, -1));
    }

    [TestMethod]
    public void Sin_ReturnsExpectedValues()
    {
        Assert.AreEqual(0.0, BasicMath.Sin(0.0), Tolerance);
        Assert.AreEqual(1.0, BasicMath.Sin(BasicMath.Pi / 2.0), Tolerance);
        Assert.AreEqual(0.0, BasicMath.Sin(BasicMath.Pi), Tolerance);
        Assert.AreEqual(-1.0, BasicMath.Sin(-BasicMath.Pi / 2.0), Tolerance);
    }

    [TestMethod]
    public void Cos_ReturnsExpectedValues()
    {
        Assert.AreEqual(1.0, BasicMath.Cos(0.0), Tolerance);
        Assert.AreEqual(0.0, BasicMath.Cos(BasicMath.Pi / 2.0), Tolerance);
        Assert.AreEqual(-1.0, BasicMath.Cos(BasicMath.Pi), Tolerance);
    }

    [TestMethod]
    public void Ln_ReturnsExpectedValues()
    {
        Assert.AreEqual(0.0, BasicMath.Ln(1.0), Tolerance);
        Assert.AreEqual(0.6931471805599453, BasicMath.Ln(2.0), Tolerance);
        Assert.AreEqual(-0.6931471805599453, BasicMath.Ln(0.5), Tolerance);
        Assert.AreEqual(1.0986122886681098, BasicMath.Ln(3.0), Tolerance);
    }

    [TestMethod]
    public void Ln_NonPositiveArgument_Throws()
    {
        Assert.ThrowsException<ArgumentOutOfRangeException>(() => BasicMath.Ln(0.0));
        Assert.ThrowsException<ArgumentOutOfRangeException>(() => BasicMath.Ln(-1.0));
    }

    [TestMethod]
    public void Sqrt_ReturnsExpectedValues()
    {
        Assert.AreEqual(0.0, BasicMath.Sqrt(0.0), Tolerance);
        Assert.AreEqual(1.0, BasicMath.Sqrt(1.0), Tolerance);
        Assert.AreEqual(2.0, BasicMath.Sqrt(4.0), Tolerance);
        Assert.AreEqual(3.0, BasicMath.Sqrt(9.0), Tolerance);
        Assert.AreEqual(0.5, BasicMath.Sqrt(0.25), Tolerance);
    }

    [TestMethod]
    public void Sqrt_NegativeArgument_Throws()
    {
        Assert.ThrowsException<ArgumentOutOfRangeException>(() => BasicMath.Sqrt(-1.0));
    }
}
