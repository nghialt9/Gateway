using System;
using System.Collections.Generic;

namespace ServiceGateway.Library.Extension
{
    public class EventPublisher<T> where T : class
    {
        private readonly List<Action<T>> EventHandlers = new List<Action<T>>();


        public EventPublisher()
        {
        }

        public EventPublisher(Action<T> handler)
        {
            Inject(handler);
        }


        public void Inject(Action<T> handler)
        {
            if (handler == null)
            {
                return;
            }

            EventHandlers.Add(handler);
        }

        public void Invoke(T data)
        {
            foreach (Action<T> handler in EventHandlers)
            {
                try
                {
                    handler(data);
                }
                catch
                {
                    // ignored
                }
            }
        }
    }
}