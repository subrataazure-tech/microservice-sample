using Confluent.Kafka;
using Microsoft.Extensions.Options;
using PurchaseService.Data;
using PurchaseService.Models;
using System.Text.Json;

namespace PurchaseService.Services
{
    public class KafkaSettings
    {
        public string BootstrapServers { get; set; } = "";
        public string Topic { get; set; } = "";
        public string GroupId { get; set; } = "purchase-service-group";
    }

    public class KafkaConsumerService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly KafkaSettings _settings;

        public KafkaConsumerService(IServiceScopeFactory scopeFactory, IOptions<KafkaSettings> options)
        {
            _scopeFactory = scopeFactory;
            _settings = options.Value;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var config = new ConsumerConfig
            {
                BootstrapServers = _settings.BootstrapServers,
                GroupId = _settings.GroupId,
                AutoOffsetReset = AutoOffsetReset.Earliest,
                EnableAutoCommit = false
            };

            using var consumer = new ConsumerBuilder<Ignore, string>(config).Build();

            try
            {
                consumer.Subscribe(_settings.Topic);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Kafka subscribe failed: {ex.Message}");
                return;
            }

            Console.WriteLine("🚀 Kafka Consumer started.");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var cr = consumer.Consume(stoppingToken);
                    if (cr == null || cr.Message == null)
                        continue;

                    Console.WriteLine($"📥 Received Order Event: {cr.Message.Value}");

                    var order = JsonSerializer.Deserialize<IncomingOrder>(cr.Message.Value);
                    if (order != null)
                    {
                        await SavePurchaseAsync(order);
                        consumer.Commit(cr);
                    }
                }
                catch (ConsumeException ex)
                {
                    Console.WriteLine($"⚠️ Consume error: {ex.Error.Reason}");
                    await Task.Delay(2000, stoppingToken);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌ Error: {ex.Message}");
                    await Task.Delay(2000, stoppingToken);
                }
            }
        }

        private async Task SavePurchaseAsync(IncomingOrder order)
        {
            using var scope = _scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<PurchaseDbContext>();

            var purchase = new Purchase
            {
                Id = Guid.NewGuid(),
                OrderId = order.Id,
                CustomerName = order.CustomerName,
                OrderDate = order.OrderDate,
                TotalAmount = order.TotalAmount
            };

            db.Purchases.Add(purchase);
            await db.SaveChangesAsync();

            Console.WriteLine($"💾 Saved Purchase for Order {order.Id}");
        }

        public class IncomingOrder
        {
            public Guid Id { get; set; }
            public string CustomerName { get; set; }
            public DateTime OrderDate { get; set; }
            public decimal TotalAmount { get; set; }
        }
    }
}
