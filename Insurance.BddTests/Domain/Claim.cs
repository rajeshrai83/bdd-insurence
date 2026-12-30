namespace Insurance.BddTests.Domain;

public class Claim
{
    public Guid ClaimId { get; private set; }

    public string PolicyNumber { get; private set; }

    public decimal ClaimAmount { get; private set; }

    public ClaimStatus Status { get; private set; }

    public string? RejectionReason { get; private set; }

    public Claim(
        string policyNumber,
        decimal claimAmount)
    {
        if (string.IsNullOrWhiteSpace(policyNumber))
        {
            throw new ArgumentException(
                "Policy number is required.");
        }

        if (claimAmount <= 0)
        {
            throw new ArgumentException(
                "Claim amount must be greater than zero.");
        }

        ClaimId = Guid.NewGuid();
        PolicyNumber = policyNumber;
        ClaimAmount = claimAmount;
        Status = ClaimStatus.Pending;
    }

    internal void Reject(string reason)
    {
        Status = ClaimStatus.Rejected;
        RejectionReason = reason;
    }

    internal void Approve()
    {
        Status = ClaimStatus.Approved;
        RejectionReason = null;
    }
}