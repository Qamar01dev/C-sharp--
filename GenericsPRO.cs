using System;
using System.Collections.Generic;
using System.Text;

namespace CsharpVS
{
    internal class GenericsPRO<T>
    {
        List<T> items = new List<T>();
        Dictionary<string , T> Dictionary = new Dictionary<string, T>();
        internal List<T> AddItem(T item , string key)
        {
            items.Add(item);
            Dictionary.Add(key, item);   
            return new List<T> { item };
        }
        internal List<T> GetItem(string key)
        {
            if(Dictionary.ContainsKey(key))
            {
                Console.WriteLine($"Item with key '{key}': {Dictionary[key]}");
                Console.WriteLine($"Item with key is found.");
                return new List<T> { Dictionary[key] };
            }
            else
            {
                Console.WriteLine($"Item with key '{key}' not found.");
                return new List<T>();
            }
        }
        internal List<T> GetAllItems()
        {
            return new List<T>(items);
        }
        internal void DisplayItems()
        {
            Console.WriteLine("Items in the list:");
            foreach (T item in items)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine("Items in the dictionary:");
            foreach (var kvp in Dictionary)
            {
                Console.WriteLine($"Key: {kvp.Key}, Value: {kvp.Value}");
            }
        }

        public void MainRun()
        {
            //List<int> numbers = new List<int>();
            //numbers.
            //    Add(10);
            //numbers.Add(20);    
            //numbers.Add(30);
            //Console.WriteLine("Numbers in the list:");
            //foreach(int number in numbers)
            //{
            //    Console.WriteLine(number);
            //}
            //List<string> names = new List<string>();
            //names.Add("ali");
            //names.Add("ahmed");
            //Console.WriteLine("Names in the list:");
            //foreach(string name in names)
            //{
            //    Console.WriteLine(name);
            //}

        }
        
    }
}
