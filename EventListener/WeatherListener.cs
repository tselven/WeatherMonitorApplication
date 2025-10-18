using System;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace EventListener
{
    public class WeatherListener
    {
        private readonly ILogger _logger;

        public WeatherListener(ILoggerFactory loggerFactory)
        {
            _logger = loggerFactory.CreateLogger<WeatherListener>();
        }

        [Function("WeatherListener")]
        public void Run([RabbitMQTrigger("weather_data", ConnectionStringSetting = "")] string myQueueItem)
        {
            _logger.LogInformation($"C# Queue trigger function processed: {myQueueItem}");
        }
    }
}
