
namespace Insurance.BddTests.Domain;

public class PremiumCalculator
{
    public decimal CalculateBasePremium(int age)
    {
        return age switch
        {
            >= 18 and <= 30 => 5000m,
            >= 31 and <= 45 => 7000m,
            >= 46 and <= 60 => 10000m,
            _ => throw new ArgumentException(
                "Customer is not eligible for insurance.")
        };
    }

    public decimal CalculateAnnualPremium(
        int age,
        bool isSmoker,
        int policyTermYears,
        bool hasDiabetes = false,
        bool hasHeartDisease = false)
    {
        decimal premium = CalculateBasePremium(age);

        // Smoking surcharge: 20%
        if (isSmoker)
        {
            premium += CalculateBasePremium(age) * 0.20m;
        }

        // Diabetes surcharge: 30%
        if (hasDiabetes)
        {
            premium += CalculateBasePremium(age) * 0.30m;
        }

        // Heart disease surcharge: 30%
        if (hasHeartDisease)
        {
            premium += CalculateBasePremium(age) * 0.30m;
        }

        // Policy term discount: 10%
        if (policyTermYears >= 2)
        {
            premium -= premium * 0.10m;
        }

        return premium;
    }
}
