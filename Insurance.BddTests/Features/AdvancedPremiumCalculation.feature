
@premium @advanced
Feature: Advanced insurance premium calculation

    Rule: Premium depends on customer age, medical conditions, smoking status and policy term

        Scenario Outline: Calculate premium for different customer profiles

            Given a customer with age <Age>, smoker status <Smoker>, diabetes status <Diabetes>, heart disease status <HeartDisease>, and policy term <Term> years
            When the advanced insurance premium is calculated
            Then the calculated premium should be <ExpectedPremium>

            Examples: Basic premium calculation
                | Age | Smoker | Diabetes | HeartDisease | Term | ExpectedPremium |
                | 25  | false  | false    | false        | 1    | 5000            |
                | 35  | false  | false    | false        | 1    | 7000            |
                | 50  | false  | false    | false        | 1    | 10000           |

            Examples: Medical and smoking surcharges
                | Age | Smoker | Diabetes | HeartDisease | Term | ExpectedPremium |
                | 35  | true   | false    | false        | 1    | 8400            |
                | 35  | false  | true     | false        | 1    | 9100            |
                | 50  | false  | false    | true         | 1    | 13000           |
                | 50  | true   | true     | true         | 2    | 16200           |

            Examples: Long-term policy discount
                | Age | Smoker | Diabetes | HeartDisease | Term | ExpectedPremium |
                | 35  | false  | false    | false        | 2    | 6300            |
