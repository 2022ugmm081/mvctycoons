Feature: Bankaccount

A short summary of the feature

@tag1
  Scenario: Deposit money into an account
    Given I have a bank account with balance 100
    When I deposit 50
    Then the account balance should be 150

  Scenario: Withdraw money when sufficient balance exists
    Given I have a bank account with balance 100
    When I withdraw 40
    Then the withdrawal should be successful
    And the account balance should be 60

  Scenario: Withdraw money when insufficient balance exists
    Given I have a bank account with balance 100
    When I withdraw 150
    Then the withdrawal should be unsuccessful
    And the account balance should be 100