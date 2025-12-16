using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Newtonsoft.Json.Linq;
using TechTalk.SpecFlow;
using UnitTestLab3Animals.Helpers;

namespace UnitTestLab3Animals.Steps
{
    [Binding]
    public class DogApiSteps
    {
        private readonly RestClientHelper _client = new RestClientHelper();

        [Given(@"the Dog API base URL is ""(.*)""")]
        public void GivenTheDogApiBaseUrlIs(string baseUrl)
        {
            _client.SetBaseUrl(baseUrl);
        }

        [When(@"I send GET request to ""(.*)""")]
        public void WhenISendGETRequestTo(string endpoint)
        {
            _client.SendGet(endpoint);
        }

        [Then(@"the response status code should be (.*)")]
        public void ThenTheResponseStatusCodeShouldBe(int expectedStatusCode)
        {
            var response = _client.GetResponse();
            Assert.AreEqual(expectedStatusCode, (int)response.StatusCode);
        }

        [Then(@"the response should contain ""(.*)""")]
        public void ThenTheResponseShouldContain(string fieldName)
        {
            var response = _client.GetResponse();
            var json = JObject.Parse(response.Content);

            Assert.IsNotNull(json[fieldName]);
        }
    }
}
