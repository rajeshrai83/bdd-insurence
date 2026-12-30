
@premium
Feature: Premium calculation for multiple customers

  Scenario: Calculate insurance premiums for multiple customer profiles

    Given the following customers have these insurance details
      | Age | Smoker | Diabetes | Heart disease | Term | Expected |
      | 25  | false  | false    | false         | 1    | 5000     |
      | 35  | true   | false    | false         | 1    | 8400     |
      | 35  | false  | true     | false         | 1    | 9100     |
      | 50  | false  | false    | true          | 1    | 13000    |
      | 50  | true   | true     | true          | 2    | 16200    |

    When the premiums are calculated for all customers

    Then the calculated premiums should match the expected values
