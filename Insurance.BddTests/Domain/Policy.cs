namespace Insurance.BddTests.Domain;

public enum PolicyStatus
{
    PendingPayment,
    Active
}

public class Policy
{
    public string PolicyNumber { get; private set; }

    public PolicyStatus Status { get; private set; }

    public bool HasDiabetes { get; private set; }

    public bool HasHeartDisease { get; private set; }

    public decimal InitialCoverage { get; private set; }

    public decimal RemainingCoverage { get; private set; }

    private readonly List<Claim> _claims = [];

    public IReadOnlyCollection<Claim> Claims => _claims.AsReadOnly();

    public Policy(
        string policyNumber,
        bool hasDiabetes = false,
        bool hasHeartDisease = false,
        decimal initialCoverage = 500000m)
    {
        if (string.IsNullOrWhiteSpace(policyNumber))
        {
            throw new ArgumentException(
                "Policy number is required.",
                nameof(policyNumber));
        }

       if (initialCoverage < 0)
        {
            throw new ArgumentException(
                "Initial coverage cannot be negative.",
                nameof(initialCoverage));
        }

        PolicyNumber = policyNumber;
        Status = PolicyStatus.PendingPayment;

        HasDiabetes = hasDiabetes;
        HasHeartDisease = hasHeartDisease;

        InitialCoverage = initialCoverage;
        RemainingCoverage = initialCoverage;
    }

    public void ConfirmPayment()
    {
        Status = PolicyStatus.Active;
    }

    public Claim SubmitClaim(decimal claimAmount)
    {
        if (Status != PolicyStatus.Active)
        {
            throw new InvalidOperationException(
                "Claims can only be submitted against active policies.");
        }

        var claim = new Claim(
            PolicyNumber,
            claimAmount);

        if (claimAmount > RemainingCoverage)
        {
            claim.Reject(
                "Claim exceeds remaining available coverage");
        }

        _claims.Add(claim);

        return claim;
    }

    public void ApproveClaim(Claim claim)
    {
        ArgumentNullException.ThrowIfNull(claim);

        if (claim.PolicyNumber != PolicyNumber)
        {
            throw new InvalidOperationException(
                "Claim does not belong to this policy.");
        }

        if (claim.Status != ClaimStatus.Pending)
        {
            throw new InvalidOperationException(
                "Only pending claims can be approved.");
        }

        if (claim.ClaimAmount > RemainingCoverage)
        {
            claim.Reject(
                "Claim exceeds remaining available coverage");

            return;
        }

        RemainingCoverage -= claim.ClaimAmount;

        claim.Approve();
    }
}