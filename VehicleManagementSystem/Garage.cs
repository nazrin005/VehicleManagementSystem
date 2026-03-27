using System;
using System.Collections.Generic;
using System.Text;

namespace VehicleManagementSystem
{
    internal class Garage
    {
        private List<Vehicle> vehicles = new List<Vehicle>();

        public void AddVehicle(Vehicle v)
        {
            vehicles.Add(v);
        }

        public void ShowAllVehicles()
        {
            Console.WriteLine("\n--- Garage-da olan bütün neqliyyat vasiteleri ---");
            foreach (Vehicle v in vehicles)
            {
               v.GetInfo();
            }
        }
    
    }
}
