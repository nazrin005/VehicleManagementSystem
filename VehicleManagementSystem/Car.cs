using System;
using System.Collections.Generic;
using System.Text;

namespace VehicleManagementSystem
{
    public class Car:Vehicle
    {
        private string fueltype;
        public string FuelType { get; set; }
        private int dourcount;
        public int DourCount { get; set; }
        public Car(string brand, string model, int year, string fueltype, int dourcount) : base( brand, model, year)
        {
           FuelType = fueltype;
            DourCount = dourcount;

        }
        public override void GetInfo()
        {
            Console.WriteLine($"Brand={Brand},Model={Model},Year={Year},FuelType={FuelType},DourCount={DourCount}");
        }

    }
}
