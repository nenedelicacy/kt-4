using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kt4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<INotifier> notifiers = new List<INotifier>
            {
                new EmailNotifier(),
                new SmsNotifier(),
                new TelegramNotifier()
             };

            foreach (var notifier in notifiers)
            {
                notifier.Send("Интерфейсы — это круто!");
            }
        }

        public interface INotifier
        {
            void Send(string message);
        }

        class EmailNotifier : INotifier
        {
            public void Send(string message)
            {
                Console.WriteLine("Отправка Email: " + message);
            }
        }

        class SmsNotifier : INotifier
        {
            public void Send(string message)
            {
                Console.WriteLine("Отправка SMS: " + message);
            }
        }

        class TelegramNotifier : INotifier
        {
            public void Send(string message)
            {
                Console.WriteLine("Отправка Telegram: " + message);
            }
        }
    }
}
