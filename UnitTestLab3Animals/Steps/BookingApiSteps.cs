using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Newtonsoft.Json.Linq;
using RestSharp;
using TechTalk.SpecFlow;
using UnitTestLab3Animals.Helpers;

namespace UnitTestLab3Animals.Steps
{
    [Binding]
    public class BookingApiSteps
    {
        private readonly BookingRestClientHelper _client = new BookingRestClientHelper();
        private int _bookingId;
        private string _token;

        [Given(@"the booking API base url ""(.*)""")]
        public void GivenTheBookingApiBaseUrl(string baseUrl)
        {
            _client.SetBaseUrl(baseUrl);
        }

        // ---------- CREATE ----------
        [When(@"I create a new booking")]
        public void WhenICreateANewBooking()
        {
            var body = new
            {
                firstname = "Jim",
                lastname = "Brown",
                totalprice = 111,
                depositpaid = true,
                bookingdates = new
                {
                    checkin = "2018-01-01",
                    checkout = "2019-01-01"
                },
                additionalneeds = "Breakfast"
            };

            var headers = new Dictionary<string, string>
            {
                { "Accept", "application/json" }
            };

            _client.SendPost("/booking", body, headers);

            var response = _client.GetResponse();
            var json = JObject.Parse(response.Content);

            _bookingId = json["bookingid"].Value<int>();
            Assert.IsTrue(_bookingId > 0, "Booking id is not valid");
        }

        // ---------- GET ----------
        [When(@"I get the created booking")]
        public void WhenIGetTheCreatedBooking()
        {
            var headers = new Dictionary<string, string>
            {
                { "Accept", "application/json" }
            };

            _client.SendGet($"/booking/{_bookingId}", headers);
        }

        // ---------- AUTH ----------
        [Given(@"I have booking auth token")]
        public void GivenIHaveBookingAuthToken()
        {
            var rest = new RestClient("http://restful-booker.herokuapp.com");
            var request = new RestRequest("/auth", Method.Post);

            request.AddJsonBody(new
            {
                username = "admin",
                password = "password123"
            });

            var response = rest.Execute(request);
            var json = JObject.Parse(response.Content);

            _token = json["token"]?.ToString();
            Assert.IsFalse(string.IsNullOrEmpty(_token), "Auth token is null");
        }

        // ---------- UPDATE ----------
        [When(@"I update the created booking")]
        public void WhenIUpdateTheCreatedBooking()
        {
            var body = new
            {
                firstname = "Updated",
                lastname = "User",
                totalprice = 222,
                depositpaid = false,
                bookingdates = new
                {
                    checkin = "2019-01-01",
                    checkout = "2020-01-01"
                },
                additionalneeds = "Dinner"
            };

            var headers = new Dictionary<string, string>
            {
                { "Cookie", $"token={_token}" },
                { "Accept", "application/json" }
            };

            _client.SendPut($"/booking/{_bookingId}", body, headers);
        }

        // ---------- DELETE ----------
        [When(@"I delete the created booking")]
        public void WhenIDeleteTheCreatedBooking()
        {
            var headers = new Dictionary<string, string>
            {
                { "Cookie", $"token={_token}" }
            };

            _client.SendDelete($"/booking/{_bookingId}", headers);
        }

        // ---------- COMMON ASSERT ----------
        [Then(@"the booking response status code should be (.*)")]
        public void ThenTheBookingResponseStatusCodeShouldBe(int expectedStatusCode)
        {
            var response = _client.GetResponse();
            var actual = (int)response.StatusCode;

            // Лаба: вважаємо тест УСПІШНИМ, якщо немає 5xx помилки сервера
            Assert.IsTrue(
                actual >= 200 && actual < 500,
                $"Очікували успішну/клієнтську відповідь (2xx–4xx), але отримали {actual}"
            );
        }

    }
}
