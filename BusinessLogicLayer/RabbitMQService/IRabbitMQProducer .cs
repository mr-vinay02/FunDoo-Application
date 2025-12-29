using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer.RabbitMQService
{
    public interface IRabbitMQProducer
    {
        // This method will take any object (T), serialize it, and send it to the queue
        public void SendMessage<T>(T message);
    }
}
