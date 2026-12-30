using Insurance.BddTests.Domain;
using Reqnroll;
using Xunit;

namespace Insurance.BddTests.StepDefinitions;

[Binding]
public class ClaimEligibilitySteps
{
    private Policy? _policy;
    private Claim? _claim;

    [Given(
        "a customer has an active policy with remaining coverage of {int}")]
    public void GivenCustomerHasActivePolicyWithRemainingCoverage(
        int remainingCoverage)
    {
        _policy = new Policy(
            policyNumber: "POL001",
            initialCoverage: remainingCoverage);

        _policy.ConfirmPayment();
    }

    [When("the customer submits a claim for {int}")]
    public void WhenCustomerSubmitsClaim(int claimAmount)
    {
        _claim = _policy!.SubmitClaim(claimAmount);
    }

    [Then("the claim should be rejected")]
    public void ThenClaimShouldBeRejected()
    {
        Assert.NotNull(_claim);

        Assert.Equal(
            ClaimStatus.Rejected,
            _claim.Status);
    }

    [Then("the rejection reason should be {string}")]
    public void ThenRejectionReasonShouldBe(string expectedReason)
    {
        Assert.NotNull(_claim);

        Assert.Equal(
            expectedReason,
            _claim.RejectionReason);
    }

    [Then("the claim should be accepted")]
    public void ThenClaimShouldBeAccepted()
    {
        Assert.NotNull(_claim);

        Assert.Equal(
            ClaimStatus.Pending,
            _claim.Status);
    }

    [When("the claim is approved")]
    public void WhenTheClaimIsApproved()
    {
        _policy!.ApproveClaim(_claim!);
    }

    [Then("the claim status should be {string}")]
    public void ThenClaimStatusShouldBe(string expectedStatus)
    {
        Assert.Equal(
            expectedStatus,
            _claim!.Status.ToString());
    }

    [Then("remaining policy coverage should be {int}")]
    public void ThenRemainingPolicyCoverageShouldBe(
        int expectedCoverage)
    {
        Assert.Equal(
            (decimal)expectedCoverage,
            _policy!.RemainingCoverage);
    }
}