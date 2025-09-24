using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace FunctionApp6;

public class Function1(ILogger<Function1> logger)
{
    private readonly ILogger<Function1> _logger = logger;

    [Function("Function1")]
    public IActionResult Run([HttpTrigger(AuthorizationLevel.Function,  "post")] HttpRequest req)    {
        _logger.LogInformation("C# HTTP trigger function processed a request.");
        _logger.LogInformation("This is feature2 changes");
        return new OkObjectResult("Welcome to Azure Functions! This is feature1");
}