using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CBAInterviewPrep.DesignPatterns.Behavioural
{
    internal class ObserverPattern
    {
    }

    public class Subscriber(string name)
    {
       public string Name { get { return name; } }

        public void ReceiveNews(string news)
        {
            Console.WriteLine($"{Name} Received News: {news}");
        }
    }

    public class Publisher
    {  
        public List<Subscriber> _subscribers = new();
        public delegate void PublishNewsHandler(string news);
        public event PublishNewsHandler? OnNewsPublished;

        public void AttachSubscriber(Subscriber subscriber)
        {
            _subscribers.Add(subscriber);
            OnNewsPublished += subscriber.ReceiveNews;
            Console.WriteLine($"{subscriber.Name} has Subscribed");
        }

        public void DetachObserver(Subscriber subscriber)
        {
            _subscribers.Remove(subscriber);
            OnNewsPublished -= subscriber.ReceiveNews;
            Console.WriteLine($"{subscriber.Name} has Un-Subscribed");
        }

        public void PublishNews(string news)
        {
            Console.WriteLine($"NewsAgency: Breaking News -> {news}");
            OnNewsPublished?.Invoke(news);
        }
    }
}
