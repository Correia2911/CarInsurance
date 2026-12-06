using System;

namespace CarInsurance.Models
{
    public static class QuoteCalculator
    {
        public static decimal Calculate(Insuree insuree, DateTime today)
        {
            if (insuree == null)
            {
                throw new ArgumentNullException(nameof(insuree));
            }

            if (!insuree.DateOfBirth.HasValue)
            {
                throw new ArgumentException("A date of birth is required to calculate a quote.", nameof(insuree));
            }

            var dateOfBirth = insuree.DateOfBirth.Value.Date;
            today = today.Date;

            if (dateOfBirth > today)
            {
                throw new ArgumentOutOfRangeException(nameof(insuree), "Date of birth cannot be in the future.");
            }

            // Every quote starts with the same base amount.
            decimal quote = 50m;

            // Calculate age using the birthday, so each age range has no gaps or birthday-year shortcuts.
            var age = today.Year - dateOfBirth.Year;
            if (dateOfBirth > today.AddYears(-age))
            {
                age--;
            }

            if (age <= 18)
            {
                quote += 100m;
            }
            else if (age <= 25)
            {
                quote += 50m;
            }
            else
            {
                quote += 25m;
            }

            // Older and newer vehicles each receive the vehicle-year surcharge.
            if (insuree.CarYear < 2000)
            {
                quote += 25m;
            }

            if (insuree.CarYear > 2015)
            {
                quote += 25m;
            }

            var isPorsche = string.Equals(insuree.CarMake == null ? null : insuree.CarMake.Trim(),
                "Porsche", StringComparison.OrdinalIgnoreCase);
            if (isPorsche)
            {
                quote += 25m;

                if (string.Equals(insuree.CarModel == null ? null : insuree.CarModel.Trim(),
                    "911 Carrera", StringComparison.OrdinalIgnoreCase))
                {
                    quote += 25m;
                }
            }

            quote += insuree.SpeedingTickets * 10m;

            // DUI adds 25 percent to the subtotal calculated so far.
            if (insuree.DUI)
            {
                quote *= 1.25m;
            }

            // Full coverage adds 50 percent after any DUI adjustment.
            if (insuree.CoverageType)
            {
                quote *= 1.50m;
            }

            return decimal.Round(quote, 2, MidpointRounding.AwayFromZero);
        }
    }
}
