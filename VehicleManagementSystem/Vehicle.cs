using System;
using System.Collections.Generic;
using System.Text;

namespace VehicleManagementSystem
{
    public class Vehicle
    {
        private string brand;
        public string Brand { get; set; }
        private string model;
        public string Model { get; set; }
        private int year;
        public int Year
        {
            get { return year; }
            set
            {
                if (1900 <= value)
                    year = value;
                else
                    Console.WriteLine("Il 1900den kicikdir.");
            }
        }
        public Vehicle(string brand,string model,int year)
        {
            Brand = brand;
            Model = model;
            Year = year;
        }

        public virtual void GetInfo()
        {
            Console.WriteLine($"Brand={Brand},Model={Model},Year={Year}");
        }
    }
}
