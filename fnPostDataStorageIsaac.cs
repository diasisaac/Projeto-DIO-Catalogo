using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace Company.Function;

public class fnPostDataStorageIsaac
{
    private readonly ILogger<fnPostDataStorageIsaac> _logger;

    public fnPostDataStorageIsaac(ILogger<fnPostDataStorageIsaac> logger)
    {
        _logger = logger;
    }

    [Function("fnPostDataStorageIsaac")]
    public IActionResult Run([HttpTrigger(AuthorizationLevel.Function, "get", "post")] HttpRequest req)
    {
        _logger.LogInformation("C# HTTP trigger function processed a request.");
        return new OkObjectResult("Welcome to Azure Functions!");
    }
}