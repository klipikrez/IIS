using System.Text.Json;
using IIS_API_Portal.DataAccess;
using IIS_API_Portal.Domain;
using Microsoft.EntityFrameworkCore;
using StackExchange.Redis;

namespace IIS_API_Portal.HostedServices
{
    public class BackgroundWorker : BackgroundService
    {
        public IServiceScopeFactory ServiceScopeFactory { get; }
        private readonly ILogger<BackgroundWorker> _logger;
        private ISubscriber Subscriber { get; }

        public BackgroundWorker(IConnectionMultiplexer connectionMultiplexer, IServiceScopeFactory serviceScopeFactory, ILogger<BackgroundWorker> logger)
        {
            ServiceScopeFactory = serviceScopeFactory;
            _logger = logger;

            Subscriber = connectionMultiplexer.GetSubscriber();
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            await Subscriber.SubscribeAsync(RedisChannel.Literal("prijava_events"), async (channel, message) =>
            {
                if (message.HasValue)
                {
                    try
                    {
                        var requestMessage = JsonSerializer.Deserialize<PrijavaEvent>(message.ToString());

                        if (requestMessage == null) return;

                        using var scope = ServiceScopeFactory.CreateScope();
                        var context = scope.ServiceProvider.GetRequiredService<Context>();

                        if (requestMessage.EventType == "PrijavaCreated")
                        {
                            var createdEventData = JsonSerializer.Deserialize<PrijavaCreatedEventData>(requestMessage.Data);

                            await HandleCreatePrijavaEvent(context, createdEventData!);

                            _logger.LogInformation("Processed CreatePrijava event");
                            return;
                        }

                        if (requestMessage.EventType == "PrijavaCancelled")
                        {
                            var cancelledEventData = JsonSerializer.Deserialize<PrijavaCancelledEventData>(requestMessage.Data);

                            await HandleCancelPrijavaEvent(context, cancelledEventData!);

                            _logger.LogInformation("Processed CancelPrijava event");
                            return;
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error processing prijava creation message: {Message}", message.ToString());
                    }
                }
            });

            await Task.Delay(Timeout.Infinite, stoppingToken);
        }

        private async Task HandleCreatePrijavaEvent(Context context, PrijavaCreatedEventData eventData)
        {
            var drzavaCount = await context.PrijavePoDrzavi.FirstOrDefaultAsync(x => x.Drzava == eventData.Drzava);

            if (drzavaCount != null)
            {
                drzavaCount.BrojPrijava += 1;
                context.PrijavePoDrzavi.Update(drzavaCount);
            }
            else
            {
                var newDrzavaCount = new PrijavePoDrzavi
                {
                    Drzava = eventData.Drzava,
                    BrojPrijava = 1
                };
                context.PrijavePoDrzavi.Add(newDrzavaCount);
            }

            var prijavePoDanu = await context.PrijavePoDanu.FirstOrDefaultAsync(x => x.Datum == eventData.CreatedAt.Date.ToShortDateString());

            if (prijavePoDanu != null)
            {
                prijavePoDanu.BrojPrijava += 1;
                context.PrijavePoDanu.Update(prijavePoDanu);
            }
            else
            {
                var newPrijavePoDanu = new PrijavePoDanu
                {
                    Datum = eventData.CreatedAt.Date.ToShortDateString(),
                    BrojPrijava = 1
                };
                context.PrijavePoDanu.Add(newPrijavePoDanu);
            }

            await context.SaveChangesAsync();
        }

        private async Task HandleCancelPrijavaEvent(Context context, PrijavaCancelledEventData eventData)
        {
            var prijavePoDrzavi = await context.PrijavePoDrzavi.FirstOrDefaultAsync(x => x.Drzava == eventData.Drzava);

            if (prijavePoDrzavi != null && prijavePoDrzavi.BrojPrijava > 0)
            {
                prijavePoDrzavi.BrojPrijava -= 1;
                context.PrijavePoDrzavi.Update(prijavePoDrzavi);
            }

            await context.SaveChangesAsync();
        }
    }

    public class PrijavaEvent
    {
        public string EventType { get; set; } = string.Empty;
        public DateTime EventDate { get; set; }
        public string Data { get; set; } = string.Empty;
    }

    public class PrijavaCreatedEventData
    {
        public long PrijavaID { get; set; }
        public string Drzava { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }

    public class PrijavaCancelledEventData
    {
        public long PrijavaID { get; set; }
        public string Drzava { get; set; } = string.Empty;
        public DateTime CancelledAt { get; set; }
    }
}
