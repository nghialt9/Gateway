using System;
using System.Collections;
using System.Collections.Generic;

namespace ServiceGateway.Library.Extension
{
    using System.Linq;

    public class InsensitiveList : IEnumerable<string>
    {
        private static readonly StringComparer Comparer = StringComparer.OrdinalIgnoreCase;
        public HashSet<string> List { get; set; } = new HashSet<string>(Comparer);


        public InsensitiveList()
        {
        }


        public InsensitiveList(IEnumerable<string> list)
        {
            List = new HashSet<string>(list, Comparer);
        }


        public bool Contains(string item)
        {
            return List.Contains(item);
        }


        public bool Add(string item)
        {
            return string.IsNullOrWhiteSpace(item) == false && List.Add(item);
        }


        public void AddRange(List<string> list)
        {
            foreach (string item in list)
            {
                Add(item);
            }
        }


        public bool Remove(string item)
        {
            return List.Remove(item);
        }


        IEnumerator<string> IEnumerable<string>.GetEnumerator()
        {
            return List.GetEnumerator();
        }


        IEnumerator IEnumerable.GetEnumerator()
        {
            return List.GetEnumerator();
        }


        public string[] ToArray()
        {
            return List.ToArray();
        }


        public int Count => List.Count;


        public bool IsEmpty => List.Count == 0;
    }
}