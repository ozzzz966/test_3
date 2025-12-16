using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RestSharp;

namespace UnitTestLab3Animals.Helpers
{
    public class RestClientHelper
    {
        private RestClient _client;
        private RestResponse _response;

        public void SetBaseUrl(string baseUrl)
        {
            _client = new RestClient(baseUrl);
        }

        public void SendGet(string endpoint)
        {
            var request = new RestRequest(endpoint, Method.Get);
            _response = _client.Execute(request);
        }

        public RestResponse GetResponse()
        {
            return _response;
        }
    }
}
