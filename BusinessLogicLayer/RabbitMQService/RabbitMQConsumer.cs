using BusinessLogicLayer.Interface;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ModelLayer.DTOs; // Ensure this matches your EmailModel namespace [web:226]
using ModelLayer.DTOs.Register;
using Newtonsoft.Json;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;

namespace BusinessLogicLayer.RabbitMQService
{
    using RabbitMQ.Client;
    using RabbitMQ.Client.Events;
    using System.Text;
    using Microsoft.Extensions.Hosting;
    using System.Text.Json;
    using Microsoft.Extensions.DependencyInjection; // For CreateScope [web:151]

    namespace BusinessLogicLayer.RabbitMQService
    {
        public class RabbitMQConsumer : BackgroundService
        {
            private readonly IServiceProvider _serviceProvider; // Required to use Scoped MailService [web:151]

            private readonly IMailService mailService;
            public RabbitMQConsumer(IServiceProvider serviceProvider)
            {
                _serviceProvider = serviceProvider;
            }

            protected override async Task ExecuteAsync(CancellationToken stoppingToken)
            {
                // Forces the method to become truly asynchronous immediately
                await Task.Yield();

                Console.WriteLine("ExecuteAsync is now running!");
                var factory = new ConnectionFactory { HostName = "localhost" };
                using var connection = factory.CreateConnection();
                using var channel = connection.CreateModel();

                channel.QueueDeclare("FunDooQueue", durable: true, exclusive: false, autoDelete: false, arguments: null);

                // 1. Create the consumer FIRST
                var consumer = new EventingBasicConsumer(channel);

                // 2. Define WHAT happens when a message is received
                consumer.Received += (sender, args) =>
                {
                    Console.WriteLine("[RabbitMQ] MESSAGE RECEIVED!"); 
                    var body = args.Body.ToArray();
                    var message = Encoding.UTF8.GetString(body);

                    using (var scope = _serviceProvider.CreateScope())
                    {
                        var mailService = scope.ServiceProvider.GetRequiredService<IMailService>();
                        try
                        {
                            var email = JsonSerializer.Deserialize<EmailEntity>(message);
                            if (email != null)
                            {
                                mailService.Send(email);
                                Console.WriteLine($"[RabbitMQ] Email sent to {email.To}");
                            }
                            channel.BasicAck(args.DeliveryTag, false);
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"[Error] Processing failed: {ex.Message}");
                            // Re-queue the message if it fails
                            channel.BasicNack(args.DeliveryTag, false, requeue: true);
                        }
                    }
                };

                // 3. START listening to the queue
                channel.BasicConsume("FunDooQueue", autoAck: false, consumer: consumer);

                // 4. NOW wait forever to keep the process alive [web:5]
                Console.WriteLine("[RabbitMQ] Consumer is now listening...");
                await Task.Delay(Timeout.Infinite, stoppingToken);
            }

        }
    }

}
