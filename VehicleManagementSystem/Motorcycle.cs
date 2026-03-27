using System;
using System.Collections.Generic;
using System.Text;

namespace VehicleManagementSystem
{
    public class Motorcycle : Vehicle
    {
        private string fueltype;
        public string FuelType { get; set; }
        private int enginesize;
        public int EngineSize { get; set; }
        public Motorcycle(string brand, string model, int year, string fueltype, int enginesize) : base(brand, model, year)
        {
            FuelType = fueltype;
            EngineSize = enginesize;            
        }
        public override void GetInfo()
        {
            Console.WriteLine($"Brand={Brand},Model={Model},Year={Year},FuelType={FuelType},EngineSize={EngineSize}");
        }
    }
}
