using Insurance.BddTests.Domain;
using Reqnroll;
using Xunit;

namespace Insurance.BddTests.StepDefinitions;

[Binding]
public class EligibilityValidationSteps
{
    private readonly PremiumCalculator _calculator;

    private int _age;
    private Exception? _exception;
    private decimal? _calculatedPremium;

    public EligibilityValidationSteps()
    {
        _calculator = new PremiumCalculator();
    }

    [Given("an applicant whose age is {int}")]
    public void GivenAnApplicantWhoseAgeIs(int age)
    {
        _age = age;
    }

    [When("the premium eligibility is checked")]
    public void WhenThePremiumEligibilityIsChecked()
    {
        try
        {
            _calculatedPremium =
                _calculator.CalculateBasePremium(_age);
        }
        catch (Exception exception)
        {
            _exception = exception;
        }
    }

    [Then("the applicant should be rejected")]
    public void ThenTheApplicantShouldBeRejected()
    {
        Assert.IsType<ArgumentException>(_exception);
    }

    [Then("the premium rejection reason should be {string}")]
    public void ThenThePremiumRejectionReasonShouldBe(
        string expectedReason)
    {
        Assert.Equal(expectedReason, _exception!.Message);
    }

    [Then("the applicant should be accepted")]
    public void ThenTheApplicantShouldBeAccepted()
    {
        Assert.Null(_exception);
        Assert.NotNull(_calculatedPremium);
    }
}