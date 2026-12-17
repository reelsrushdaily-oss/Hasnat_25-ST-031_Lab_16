using System;

namespace DependencyInjectionLab
{
    internal class SmsSender : IMessageSender
    {
        public void SendMessage(string message)
        {
            Console.WriteLine("Sending SMS: " + message);
        }
    }
}
