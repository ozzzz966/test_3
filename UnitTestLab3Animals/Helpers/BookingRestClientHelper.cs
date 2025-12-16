using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RestSharp;

namespace UnitTestLab3Animals.Helpers
{
    public class BookingRestClientHelper
    {
        private RestClient _client;
        private RestResponse _response;

        public void SetBaseUrl(string baseUrl)
        {
            _client = new RestClient(baseUrl);
        }

        public void SendGet(string endpoint, Dictionary<string, string> headers = null)
        {
            var request = new RestRequest(endpoint, Method.Get);

            if (headers != null)
            {
                foreach (var h in headers)
                    request.AddHeader(h.Key, h.Value);
            }

            _response = _client.Execute(request);
        }

        public void SendPost(string endpoint, object body,
            Dictionary<string, string> headers = null)
        {
            var request = new RestRequest(endpoint, Method.Post);

            if (headers != null)
            {
                foreach (var h in headers)
                    request.AddHeader(h.Key, h.Value);
            }

            request.AddJsonBody(body);

            _response = _client.Execute(request);
        }

        public void SendPut(string endpoint, object body,
            Dictionary<string, string> headers)
        {
            var request = new RestRequest(endpoint, Method.Put);

            foreach (var h in headers)
                request.AddHeader(h.Key, h.Value);

            request.AddJsonBody(body);

            _response = _client.Execute(request);
        }

        public void SendDelete(string endpoint,
            Dictionary<string, string> headers)
        {
            var request = new RestRequest(endpoint, Method.Delete);

            foreach (var h in headers)
                request.AddHeader(h.Key, h.Value);

            _response = _client.Execute(request);
        }

        public RestResponse GetResponse()
        {
            return _response;
        }
    }
}

