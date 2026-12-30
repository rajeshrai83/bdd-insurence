
@premium @regression @acceptance
Feature: Insurance Premium Calculation

  Rule: Premium depends on customer age

    Scenario Outline: Calculate base premium based on age

      Given a customer aged <age> years
      When the insurance premium is calculated
      Then the base premium should be <premium>

      Examples:
        | age | premium |
        | 25  | 5000    |
        | 35  | 7000    |
        | 50  | 10000   |

  Rule: Smoking increases the premium

    Scenario Outline: Calculate premium based on smoking status

      Given a customer aged 35 years
      And the customer smoking status is "<smokingStatus>"
      When the insurance premium is calculated
      Then the final premium should be <premium>

      Examples:
        | smokingStatus | premium |
        | smoker        | 8400    |
        | non-smoker    | 7000    |

  Rule: Longer policy terms receive a discount

    Scenario: Apply discount for a two-year policy

      Given a customer aged 35 years
      And the customer smoking status is "non-smoker"
      And the policy term is 2 years
      When the insurance premium is calculated
      Then the final premium should be 6300


Rule: Existing medical conditions affect insurance premiums

  Scenario: Increase premium by 30 percent for a customer with diabetes
    Given a customer aged 35 years
    And the customer has diabetes
    When the insurance premium is calculated
    Then the final premium should be 9100

  Scenario: Increase premium by 30 percent for a customer with heart disease
    Given a customer aged 35 years
    And the customer has a heart related disease
    When the insurance premium is calculated
    Then the final premium should be 9100

  Scenario: Apply both medical condition surcharges
    Given a customer aged 35 years
    And the customer has diabetes
    And the customer has a heart related disease
    When the insurance premium is calculated
    Then the final premium should be 11200

