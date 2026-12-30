using Insurance.BddTests.Domain;
using Reqnroll;
using Xunit;

namespace Insurance.BddTests.StepDefinitions;

[Binding]
public class PolicyActivationSteps
{
    private Policy? _policy;

    [Given("a policy is awaiting payment")]
    public void GivenAPolicyIsAwaitingPayment()
    {
        _policy = new Policy("POL001");
    }

    [When("payment is successfully confirmed")]
    public void WhenPaymentIsSuccessfullyConfirmed()
    {
        _policy!.ConfirmPayment();
    }

    [Then("the policy status should be {string}")]
    public void ThenThePolicyStatusShouldBe(string expectedStatus)
    {
        Assert.Equal(
            expectedStatus,
            _policy!.Status.ToString()
        );
    }
}