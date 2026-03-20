using RestSharp;
using System;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Threading.Tasks;

namespace EmployeeTimeManagementSystem
{
    public class ApiClient
    {
        public async Task<List<RequestData>> GetAllRecordsAsync(string baseUrl, string endpoint)
        {
            var client = new RestClient(baseUrl);
            var request = new RestRequest(endpoint, Method.Get);

            try
            {
                var response = await client.ExecuteAsync(request);

                if (response.StatusCode == HttpStatusCode.OK && !string.IsNullOrEmpty(response.Content))
                {
                    var options = new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    };

                    var rootObject = JsonSerializer.Deserialize<RootObject>(response.Content, options);

                    if (rootObject == null)
                    {
                        Console.WriteLine("Failed to deserialize response.");
                        return null;
                    }

                    if (rootObject.Data == null || rootObject.Data.Count == 0)
                    {
                        Console.WriteLine("API returned zero records.");
                        return new List<RequestData>();
                    }

                    return rootObject.Data;
                }
                else
                {
                    Console.WriteLine($"Request failed: {(int)response.StatusCode} - {response.StatusDescription}");
                    Console.WriteLine($"Error Message: {response.ErrorMessage}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception while calling API: " + ex.Message);
            }

            return null;
        }
    }
}
