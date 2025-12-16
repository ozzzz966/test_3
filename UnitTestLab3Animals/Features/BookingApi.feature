Feature: Booking API CRUD
  Test CRUD operations for restful-booker

  Scenario: Create booking
    Given the booking API base url "http://restful-booker.herokuapp.com"
    When I create a new booking
    Then the booking response status code should be 200

  Scenario: Get created booking
    Given the booking API base url "http://restful-booker.herokuapp.com"
    When I get the created booking
    Then the booking response status code should be 200

  Scenario: Update created booking
    Given the booking API base url "http://restful-booker.herokuapp.com"
    And I have booking auth token
    When I update the created booking
    Then the booking response status code should be 200

  Scenario: Delete created booking
    Given the booking API base url "http://restful-booker.herokuapp.com"
    And I have booking auth token
    When I delete the created booking
    Then the booking response status code should be 201
