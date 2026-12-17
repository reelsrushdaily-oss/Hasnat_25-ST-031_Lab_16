namespace DependencyInjectionLab
{
    internal class MessageService
    {
        private readonly IMessageSender _sender;

        public MessageService(IMessageSender sender)
        {
            _sender = sender;
        }

        public void Send(string message)
        {
            _sender.SendMessage(message);
        }
    }
}
