Feature: LoginFun

A short summary of the feature

@tag1
Scenario: Verify login with different credentials
    Given the user enters username "<username>"
    And the user enters password "<password>"
    When the user attempts to login
    Then the login should be "<result>"

   Examples:
    | username 	     | password  	 | result  |
    | user1    		 | pass123  	 | success |
    | user2   		 | wrongpass	 | failure |
    | invalid   	 | pass123   	 | failure |
    | user1 		 |          	 | failure |
