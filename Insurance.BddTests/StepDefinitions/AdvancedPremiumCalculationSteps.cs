
using Insurance.BddTests.Domain;
using Reqnroll;
using Xunit;

namespace Insurance.BddTests.StepDefinitions;

[Binding]
public class AdvancedPremiumCalculationSteps
{
    private readonly PremiumCalculator _calculator;

    private decimal _actualPremium;

    public AdvancedPremiumCalculationSteps()
    {
        _calculator = new PremiumCalculator();
    }

   
[Given("a customer with age {int}, smoker status {word}, diabetes status {word}, heart disease status {word}, and policy term {int} years")]
public void GivenCustomerWithInsuranceDetails(
    int age,
    string smoker,
    string diabetes,
    string heartDisease,
    int term)
{
    _age = age;
    _smoker = bool.Parse(smoker);
    _diabetes = bool.Parse(diabetes);
    _heartDisease = bool.Parse(heartDisease);
    _term = term;
}


    private int _age;
    private bool _smoker;
    private bool _diabetes;
    private bool _heartDisease;
    private int _term;

    [When("the advanced insurance premium is calculated")]
    public void WhenAdvancedInsurancePremiumIsCalculated()
    {
        _actualPremium = _calculator.CalculateAnnualPremium(
            _age,
            _smoker,
            _term,
            _diabetes,
            _heartDisease);
    }

    [Then("the calculated premium should be {decimal}")]
    public void ThenCalculatedPremiumShouldBe(decimal expectedPremium)
    {
        Assert.Equal(expectedPremium, _actualPremium);
    }
}
