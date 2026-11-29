using System.Text.Json;
using IIS_API.Controllers;
using IIS_API.Domain.Events;
using IIS_API.DTOs.Prijava;
using IIS_API.Services.Interfaces;
using StackExchange.Redis;

namespace IIS_API.HostedServices
{
    public class PrijavaQueueConsumer : BackgroundService
    {
        public IServiceScopeFactory ServiceScopeFactory { get; }
        private readonly ILogger<PrijavaQueueConsumer> _logger;
        private ISubscriber Subscriber { get; }

        public PrijavaQueueConsumer(IConnectionMultiplexer connectionMultiplexer, IServiceScopeFactory serviceScopeFactory, ILogger<PrijavaQueueConsumer> logger)
        {
            ServiceScopeFactory = serviceScopeFactory;
            _logger = logger;

            Subscriber = connectionMultiplexer.GetSubscriber();
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            await Subscriber.SubscribeAsync(RedisChannel.Literal(PrijavaController.PrijavaCreateQueueName), async (channel, message) =>
            {
                if (message.HasValue)
                {
                    try
                    {
                        _logger.LogInformation("Primljena poruka sa kanala {Channel}: {Message}", PrijavaController.PrijavaCreateQueueName, message.ToString());

                        var requestMessage = JsonSerializer.Deserialize<CreatePrijavaRequestMessage>(message.ToString());

                        if (requestMessage == null) return;

                        var prijava = requestMessage.ToPrijava();

                        using var scope = ServiceScopeFactory.CreateScope();
                        var prijavaService = scope.ServiceProvider.GetRequiredService<IPrijavaService>();

                        var created = await prijavaService.Create(prijava, requestMessage.DanIDs, requestMessage.PromoKod);

                        _logger.LogInformation("Prijava {Sifra} upisana u bazu, ID = {PrijavaID}", created.Sifra, created.ID);

                        var createdEvent = new PrijavaEvent()
                        {
                            EventDate = DateTime.Now,
                            EventType = "PrijavaCreated",
                            Data = JsonSerializer.Serialize(new PrijavaCreatedEventData()
                            {
                                PrijavaID = created.ID,
                                Drzava = created.Drzava.Naziv,
                                CreatedAt = DateTime.Now
                            })
                        };
                        var receivers = await Subscriber.PublishAsync(RedisChannel.Literal("prijava_events"), JsonSerializer.Serialize(createdEvent));

                        _logger.LogInformation("Dogadjaj PrijavaCreated za prijavu {PrijavaID} poslat na prijava_events, primilo ga je {Receivers} pretplatnika", created.ID, receivers);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error processing prijava creation message: {Message}", message);
                    }
                }
            });

            _logger.LogInformation("PrijavaQueueConsumer pokrenut, slusa kanal {Channel}", PrijavaController.PrijavaCreateQueueName);

            await Task.Delay(Timeout.Infinite, stoppingToken);
        }
    }
}
