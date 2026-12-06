using System;
using CarInsurance.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CarInsurance.QuoteTests;

[TestClass]
public class QuoteCalculatorTests
{
    private static readonly DateTime Today = new(2026, 12, 6);

    [DataTestMethod]
    [DataRow("2008-12-06", 150.00)] // 18 years old
    [DataRow("2007-12-06", 100.00)] // 19 years old
    [DataRow("2001-12-06", 100.00)] // 25 years old
    [DataRow("2000-12-06", 75.00)]  // 26 years old
    public void AgeBoundariesUseTheCorrectPremium(string birthDate, double expected)
    {
        var insuree = NewInsuree();
        insuree.DateOfBirth = DateTime.Parse(birthDate);

        var quote = QuoteCalculator.Calculate(insuree, Today);

        Assert.AreEqual((decimal)expected, quote);
    }

    [TestMethod]
    public void AgeDoesNotIncreaseBeforeTheBirthday()
    {
        var insuree = NewInsuree();
        insuree.DateOfBirth = new DateTime(2007, 12, 7);

        Assert.AreEqual(150m, QuoteCalculator.Calculate(insuree, Today));
    }

    [DataTestMethod]
    [DataRow(1999, 100.00)]
    [DataRow(2000, 75.00)]
    [DataRow(2015, 75.00)]
    [DataRow(2016, 100.00)]
    public void VehicleYearSurchargeUsesStrictBoundaries(int carYear, double expected)
    {
        var insuree = NewInsuree();
        insuree.CarYear = carYear;

        Assert.AreEqual((decimal)expected, QuoteCalculator.Calculate(insuree, Today));
    }

    [TestMethod]
    public void PorscheAnd911CarreraSurchargesAreAppliedIndependently()
    {
        var porsche = NewInsuree();
        porsche.CarMake = "pOrScHe";
        porsche.CarModel = "911 carrera";
        var otherMake = NewInsuree();
        otherMake.CarMake = "Toyota";
        otherMake.CarModel = "911 Carrera";

        Assert.AreEqual(125m, QuoteCalculator.Calculate(porsche, Today));
        Assert.AreEqual(75m, QuoteCalculator.Calculate(otherMake, Today));
    }

    [TestMethod]
    public void TicketsDuiAndCoverageCombineInDocumentedOrder()
    {
        var insuree = NewInsuree();
        insuree.CarYear = 1999;
        insuree.CarMake = "Porsche";
        insuree.CarModel = "911 Carrera";
        insuree.SpeedingTickets = 2;
        insuree.DUI = true;
        insuree.CoverageType = true;

        Assert.AreEqual(318.75m, QuoteCalculator.Calculate(insuree, Today));
    }

    [TestMethod]
    public void FutureBirthDateIsRejected()
    {
        var insuree = NewInsuree();
        insuree.DateOfBirth = Today.AddDays(1);

        Assert.ThrowsException<ArgumentOutOfRangeException>(
            () => QuoteCalculator.Calculate(insuree, Today));
    }

    private static Insuree NewInsuree()
    {
        return new Insuree
        {
            DateOfBirth = new DateTime(2000, 12, 6),
            CarYear = 2015,
            CarMake = "Toyota",
            CarModel = "Corolla"
        };
    }
}
