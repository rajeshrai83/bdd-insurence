
using Insurance.BddTests.Domain;
using Reqnroll;
using Xunit;
using System.Globalization;

namespace Insurance.BddTests.StepDefinitions;

[Binding]
public class PremiumCalculationSteps
{
    private readonly ScenarioContext _scenarioContext;
    private readonly PremiumCalculator _calculator;

    public PremiumCalculationSteps(
        ScenarioContext scenarioContext)
    {
        _scenarioContext = scenarioContext;
        _calculator = new PremiumCalculator();
    }

[Given("a customer aged {int} years")]
public void GivenACustomerAgedYears(int age)
{
    _scenarioContext["Age"] = age;
}

    [Given("the customer smoking status is {string}")]
    public void GivenTheCustomerSmokingStatusIs(string status)
    {
        _scenarioContext["SmokingStatus"] = status;
    }

    [Given("the policy term is {int} years")]
    public void GivenThePolicyTermIsYears(int years)
    {
        _scenarioContext["PolicyTerm"] = years;
    }

    [When("the insurance premium is calculated")]
public void WhenTheInsurancePremiumIsCalculated()
{
    int age = _scenarioContext.Get<int>("Age");
    int policyTerm = _scenarioContext.Get<int>("PolicyTerm");

    string smokingStatus =
        _scenarioContext.Get<string>("SmokingStatus");

    bool isSmoker = smokingStatus.Equals(
        "smoker",
        StringComparison.OrdinalIgnoreCase);

    bool hasDiabetes =
        _scenarioContext.Get<bool>("HasDiabetes");

    bool hasHeartDisease =
        _scenarioContext.Get<bool>("HasHeartDisease");

    decimal premium = _calculator.CalculateAnnualPremium(
        age,
        isSmoker,
        policyTerm,
        hasDiabetes,
        hasHeartDisease);

    _scenarioContext["CalculatedPremium"] = premium;
}

    [Then("the base premium should be {decimal}")]
    public void ThenTheBasePremiumShouldBe(decimal expected)
    {
        int age = _scenarioContext.Get<int>("Age");

        decimal actual =
            _calculator.CalculateBasePremium(age);

        Assert.Equal(expected, actual);
    }

    [Then("the final premium should be {decimal}")]
    public void ThenTheFinalPremiumShouldBe(decimal expected)
    {
        decimal actual =
            _scenarioContext.Get<decimal>("CalculatedPremium");

        Assert.Equal(expected, actual);
    }
    [Given("the customer has diabetes")]
public void GivenTheCustomerHasDiabetes()
{
    _scenarioContext["HasDiabetes"] = true;
}

[Given("the customer has a heart related disease")]
public void GivenTheCustomerHasAHeartRelatedDisease()
{
    _scenarioContext["HasHeartDisease"] = true;
}


private List<CustomerPremiumTestCase> _customerTestCases = [];
private List<CustomerPremiumTestResult> _premiumResults = [];

private record CustomerPremiumTestCase(
    int Age,
    bool IsSmoker,
    bool HasDiabetes,
    bool HasHeartDisease,
    int PolicyTerm,
    decimal ExpectedPremium);

private record CustomerPremiumTestResult(
    int CustomerNumber,
    decimal ExpectedPremium,
    decimal ActualPremium);

// GIVEN: Read all customer records from the Data Table
[Given("the following customers have these insurance details")]
public void GivenTheFollowingCustomersHaveTheseInsuranceDetails(Table table)
{
    _customerTestCases = table.Rows.Select(row =>
        new CustomerPremiumTestCase(
            Age: int.Parse(row["Age"]),
            IsSmoker: bool.Parse(row["Smoker"]),
            HasDiabetes: bool.Parse(row["Diabetes"]),
            HasHeartDisease: bool.Parse(row["Heart disease"]),
            PolicyTerm: int.Parse(row["Term"]),
            ExpectedPremium: decimal.Parse(
                row["Expected"],
                CultureInfo.InvariantCulture)
        )
    ).ToList();
}

// WHEN: Calculate premiums for every customer
[When("the premiums are calculated for all customers")]
public void WhenThePremiumsAreCalculatedForAllCustomers()
{
    _premiumResults = _customerTestCases
        .Select((customer, index) =>
        {
            decimal actualPremium =
                _calculator.CalculateAnnualPremium(
                    customer.Age,
                    customer.IsSmoker,
                    customer.PolicyTerm,
                    customer.HasDiabetes,
                    customer.HasHeartDisease);

            return new CustomerPremiumTestResult(
                CustomerNumber: index + 1,
                ExpectedPremium: customer.ExpectedPremium,
                ActualPremium: actualPremium);
        })
        .ToList();
}

// THEN: Verify all calculated premiums
[Then("the calculated premiums should match the expected values")]
public void ThenTheCalculatedPremiumsShouldMatchTheExpectedValues()
{
    Assert.Equal(_customerTestCases.Count, _premiumResults.Count);

    foreach (var result in _premiumResults)
    {
        Assert.True(
            result.ExpectedPremium == result.ActualPremium,
            $"Customer {result.CustomerNumber}: " +
            $"Expected ₹{result.ExpectedPremium:N2}, " +
            $"but actual premium was ₹{result.ActualPremium:N2}.");
    }
}

    
}
