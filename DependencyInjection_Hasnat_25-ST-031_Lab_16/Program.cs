namespace DependencyInjectionLab
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            IMessageSender emailSender = new EmailSender();
            MessageService emailService = new MessageService(emailSender);
            emailService.Send("Welcome to DI Pattern!");

            IMessageSender smsSender = new SmsSender();
            MessageService smsService = new MessageService(smsSender);
            smsService.Send("Welcome to DI Pattern!");
        }
    }
}
