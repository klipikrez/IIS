using IIS_API.Domain.Events;
using IIS_Backend;
using StackExchange.Redis;
using System.Security.Cryptography;
using System.Text.Json;
using ZeleznicaAPI.Controllers;
using ZeleznicaAPI.DTOs;
using ZeleznicaAPI.Models;

namespace IIS_API.HostedServices
{
    public class RezervacijaQueueConsumer : BackgroundService
    {
        private readonly IServiceScopeFactory _serviceScopeFactory;
        private readonly ILogger<RezervacijaQueueConsumer> _logger;
        private readonly ISubscriber _subscriber;

        public RezervacijaQueueConsumer(
            IConnectionMultiplexer connectionMultiplexer,
            IServiceScopeFactory serviceScopeFactory,
            ILogger<RezervacijaQueueConsumer> logger)
        {
            _serviceScopeFactory = serviceScopeFactory;
            _logger = logger;
            _subscriber = connectionMultiplexer.GetSubscriber();
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            await _subscriber.SubscribeAsync(RedisChannel.Literal(RezervacijaController.RezervacijaCreateQueueName), async (channel, message) =>
            {
                if (message.HasValue)
                {
                    try
                    {
                        Console.WriteLine("|||||||Primljena poruka sa kanala " + RezervacijaController.RezervacijaCreateQueueName + ": " + message.ToString());

                        var prijava = JsonSerializer.Deserialize<KreirajRezervacijuDTO>(message.ToString());

                        if (prijava == null) return;


                        await using var scope = _serviceScopeFactory.CreateAsyncScope();
                        var context = scope.ServiceProvider.GetRequiredService<Context>();

                        var ids = prijava.MestoIds.Distinct().ToList();

                        await using var tx = await context.Database.BeginTransactionAsync();
                        var reservation = new Rezervacija
                        {
                            KodRezervacije = Convert.ToHexString(RandomNumberGenerator.GetBytes(12)),
                            DatumKreiranja = DateTime.Now,
                            //RokVazenja = now.Add(RokRezervacije),
                            Status = "U obradi",
                            ImePutnika = prijava.ImePutnika.Trim(),
                            PrezimePutnika = prijava.PrezimePutnika.Trim(),
                            Email = prijava.Email.Trim().ToLowerInvariant(),
                            BrojPutnika = ids.Count,
                            UkupnaCena = prijava.UkupnaCena,
                            CenaPoOsobi = prijava.CenaPoOsobi,
                            ProcenatPopusta = prijava.ProcenatPopusta,
                            PolazakId = prijava.PolazakId,
                            CenovnikId = prijava.CenovnikId,
                            PromocijaId = prijava.PromocijaId,
                            RezervisanaMesta = string.Join(", ", ids)
                        };
                        context.Rezervacije.Add(reservation);
                        await context.SaveChangesAsync();
                        await tx.CommitAsync();

                        Console.WriteLine("Prijava " + reservation.KodRezervacije + " upisana u bazu, ID = " + reservation.Id);

                        var createdEvent = new RezervacijaEvent()
                        {
                            EventDate = DateTime.Now,
                            EventType = "RezervacijaCreated",
                            Data = JsonSerializer.Serialize(new RezervacijaCreatedEventData()
                            {
                                RezervacijaID = reservation.Id,
                                ImePutnika = reservation.ImePutnika,
                                CreatedAt = DateTime.Now
                            })
                        };
                        var receivers = await _subscriber.PublishAsync(RedisChannel.Literal("rezervacija_events"), JsonSerializer.Serialize(createdEvent));

                        Console.WriteLine("Dogadjaj RezervacijaCreated za rezervaciju " + reservation.Id + " poslat na rezervacija_events, primilo ga je " + receivers + " pretplatnika");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Error processing rezervacija creation message: " + ex.Message);
                    }
                }
            });

            Console.WriteLine("RezervacijaQueueConsumer pokrenut, slusa kanal " + RezervacijaController.RezervacijaCreateQueueName);

            await Task.Delay(Timeout.Infinite, stoppingToken);
        }
    }
}
