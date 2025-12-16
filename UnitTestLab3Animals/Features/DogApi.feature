Feature: Dog API testing
  Simple tests for public dog API

  Scenario: Get random dog image
    Given the Dog API base URL is "https://dog.ceo/api"
    When I send GET request to "/breeds/image/random"
    Then the response status code should be 200
    And the response should contain "message"

  Scenario: List all breeds
    Given the Dog API base URL is "https://dog.ceo/api"
    When I send GET request to "/breeds/list/all"
    Then the response status code should be 200
    And the response should contain "message"
