using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Text;

namespace IfenLauncher.Services
{
    internal class ApiClient
    {
        private string _baseUrl;
        private string _secret;

        public ApiClient(string baseUrl)
        {
            _baseUrl = baseUrl;
        }

        public ApiClient(string baseUrl, string secret)
        {
            _baseUrl = baseUrl;
            _secret = secret;
        }

        async public void get<Response>(string path, Action<Response> onSuccess, Action<Exception> onFailed)
        {

            try
            {
                using (var request = new HttpRequestMessage())
                {
                    request.RequestUri = new Uri(_baseUrl + path);
                    request.Method = HttpMethod.Get;
                    if (!string.IsNullOrEmpty(_secret)) request.Headers.Add("secret", _secret);
                    var httpClient = new HttpClient();
                    using (var response = await httpClient.SendAsync(request))
                    {
                        string data = await response.Content.ReadAsStringAsync();

                        Response result = JsonConvert.DeserializeObject<Response>(data);

                        onSuccess(result);
                    }
                }
            }
            catch (Exception e)
            {
                if (onFailed != null) onFailed(e);
            }
        }

        public async void post<Body, Response>(string path, Body body, Action<Response> onSuccess, Action<Exception> onFailed)
        {

            try
            {
                using (var request = new HttpRequestMessage())
                {
                    request.RequestUri = new Uri(_baseUrl + path);
                    request.Method = HttpMethod.Post;
                    if (!string.IsNullOrEmpty(_secret)) request.Headers.Add("secret", _secret);
                    var content = new StringContent(JsonConvert.SerializeObject(body), Encoding.UTF8, "application/json");
                    request.Content = content;
                    var httpClient = new HttpClient();
                    using (var response = await httpClient.SendAsync(request))
                    {
                        string data = await response.Content.ReadAsStringAsync();

                        if (onSuccess != null)
                        {
                            Response result = JsonConvert.DeserializeObject<Response>(data);
                            onSuccess(result);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                if (onFailed != null) onFailed(e);
            }
        }

        async public void put<Body, Response>(string path, Body body, Action<Response> onSuccess, Action<Exception> onFailed)
        {
            try
            {
                using (var request = new HttpRequestMessage())
                {
                    request.RequestUri = new Uri(_baseUrl + path);
                    request.Method = HttpMethod.Put;
                    if (!string.IsNullOrEmpty(_secret)) request.Headers.Add("secret", _secret);
                    var content = new StringContent(JsonConvert.SerializeObject(body), Encoding.UTF8, "application/json");
                    request.Content = content;
                    var httpClient = new HttpClient();
                    using (var response = await httpClient.SendAsync(request))
                    {
                        string data = await response.Content.ReadAsStringAsync();

                        if (onSuccess != null)
                        {
                            Response result = JsonConvert.DeserializeObject<Response>(data);
                            onSuccess(result);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                if (onFailed != null) onFailed(e);
            }
        }
    }
}
