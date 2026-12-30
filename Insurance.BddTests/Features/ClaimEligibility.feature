@claim @validation @regression @acceptance
Feature: Insurance claim eligibility

    Rule: A claim amount must not exceed remaining policy coverage

        Scenario Outline: Reject a claim exceeding remaining coverage
            Given a customer has an active policy with remaining coverage of <RemainingCoverage>
            When the customer submits a claim for <ClaimAmount>
            Then the claim should be rejected
            And the rejection reason should be "Claim exceeds remaining available coverage"

        Examples:
            | RemainingCoverage | ClaimAmount |
            | 500000            | 600000      |
            | 100000            | 150000      |
            | 0                 | 10000       |

        Scenario Outline: Accept a claim within remaining coverage
            Given a customer has an active policy with remaining coverage of <RemainingCoverage>
            When the customer submits a claim for <ClaimAmount>
            Then the claim should be accepted

        Examples:
            | RemainingCoverage | ClaimAmount |
            | 500000            | 200000      |
            | 500000            | 500000      |
            | 5000000           | 4000000     |
            | 500000            | 300000      |

        Scenario: Reduce remaining coverage after claim approval
            Given a customer has an active policy with remaining coverage of 500000
            When the customer submits a claim for 300000
            And the claim is approved
            Then the claim status should be "Approved"
            And remaining policy coverage should be 200000