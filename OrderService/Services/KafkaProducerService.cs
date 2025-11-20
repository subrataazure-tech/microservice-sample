using Confluent.Kafka;
using Microsoft.Extensions.Options;
using System.Text.Json;

namespace OrderService.Services
{
    public class KafkaSettings
    {
        public string BootstrapServers { get; set; } = "";
        public string Topic { get; set; } = "order-created";
    }
    public class KafkaProducerService
    {
        private readonly IProducer<Null, string> _producer;
        private readonly KafkaSettings _settings;
        public KafkaProducerService(IOptions<KafkaSettings> options)
        {
            _settings = options.Value;
            var cfg = new ProducerConfig { BootstrapServers = _settings.BootstrapServers };
            _producer = new ProducerBuilder<Null, string>(cfg).Build();
        }
        public async Task ProduceOrderCreatedAsync(object payload)
        {
            var json = JsonSerializer.Serialize(payload);
            await _producer.ProduceAsync(_settings.Topic, new Message<Null, string> { Value = json });
        }
    }
}
