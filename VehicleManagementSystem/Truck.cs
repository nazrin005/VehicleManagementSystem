using System;
using System.Collections.Generic;
using System.Text;

namespace VehicleManagementSystem
{
    public class Truck: Vehicle 
    {
        private int loadcapacity;
        public int LoadCapacity { get; set; }
        public Truck(string brand, string model, int year, int loadcapacity) : base(brand, model, year)
        {
            LoadCapacity = loadcapacity;
        }
        public override void GetInfo()
        {
            Console.WriteLine($"Brand={Brand},Model={Model},Year={Year},LoadCapasity={LoadCapacity}");
        }
    }
}
