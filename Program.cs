using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CsharpVS
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            GenericsPRO<int> genericsPRO = new GenericsPRO<int>();
            genericsPRO.AddItem(10, "first");
            genericsPRO.AddItem(20, "second");

            genericsPRO.GetItem(genericsPRO.GetAllItems()[0].ToString());
            genericsPRO.GetAllItems();
            genericsPRO.DisplayItems();
            genericsPRO.MainRun();
        }
    }
}
