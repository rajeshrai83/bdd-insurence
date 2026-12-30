
@premium @validation
Feature: Insurance Premium Eligibility

    Rule: Customers must be between 18 and 60 years old to be eligible for insurance

        Scenario Outline: Accept customers within the eligible age range
            Given an applicant whose age is <Age>
            When the premium eligibility is checked
            Then the applicant should be accepted

            Examples:
                | Age |
                | 18  |
                | 25  |
                | 35  |
                | 45  |
                | 60  |

        Scenario Outline: Reject customers outside the eligible age range
            Given an applicant whose age is <Age>
            When the premium eligibility is checked
            Then the applicant should be rejected
            And the premium rejection reason should be "Customer is not eligible for insurance."

            Examples:
                | Age |
                | 17  |
                | 61  |
