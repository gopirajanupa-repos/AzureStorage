using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using Microsoft.Azure.Functions.Worker.Http;
using Azure.Storage.Queues;  // For interacting with Azure Queue Storage
using Newtonsoft.Json;  // For serializing objects

namespace Company.Function
{
    public class HttpTrigger1
    {
        private readonly ILogger<HttpTrigger1> _logger;

        public HttpTrigger1(ILogger<HttpTrigger1> logger)
        {
            _logger = logger;
        }

        [Function("HttpTrigger1")]
        public async Task<HttpResponseData> Run(
            [HttpTrigger(AuthorizationLevel.Function, "get", "post")] HttpRequestData req)
        {
            _logger.LogInformation("C# HTTP trigger function processed a request.");

            // Create a new Book object (this can come from the HTTP request body)
            var book = new Book
            {
                Title = "The Great Gatsby",
                Author = "F. Scott Fitzgerald",
                Year = 1925
            };

            // Serialize the Book object to JSON
            string message = JsonConvert.SerializeObject(book);

            // Connect to the local Azurite queue storage (use actual Azure Storage connection in production)
            var connectionString = "UseDevelopmentStorage=true";  // For local Azurite storage
            var queueClient = new QueueClient(connectionString, "booksqueue");

            // Ensure the queue exists (for local testing purposes, Azurite will automatically create it)
            await queueClient.CreateIfNotExistsAsync();

            // Add the serialized message to the queue
            await queueClient.SendMessageAsync(message);

            // Create HTTP response
            var response = req.CreateResponse(System.Net.HttpStatusCode.OK);
            await response.WriteStringAsync("Welcome to Azure Functions! Message added to queue.");

            return response;
        }
    }

    // Book class to structure data
    public class Book
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public int Year { get; set; }
    }
}
