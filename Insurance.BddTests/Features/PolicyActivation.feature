@policy @smoke @acceptance
Feature: Insurance Policy Activation

  Rule: A policy can only be activated after successful payment

    Scenario: Activate policy after successful payment

      Given a policy is awaiting payment
      When payment is successfully confirmed
      Then the policy status should be "Active"