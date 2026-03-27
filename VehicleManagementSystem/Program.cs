// See https://aka.ms/new-console-template for more information
using VehicleManagementSystem;

class Program
{
    static void Main(string[] args)
    {
        Garage garage = new Garage();
        Console.WriteLine("Car melumatlarını daxil edin:");
        Console.Write("Brand: ");
        string carBrand = Console.ReadLine();

        Console.Write("Model: ");
        string carModel = Console.ReadLine();

        Console.Write("Year: ");
        int carYear = Convert.ToInt32(Console.ReadLine());

        Console.Write("Fuel Type: ");
        string carFuel = Console.ReadLine();

        Console.Write("Door Count: ");
        int carDoor = Convert.ToInt32(Console.ReadLine());

        Car car = new Car(carBrand, carModel, carYear, carFuel, carDoor);
        garage.AddVehicle(car);



        Console.WriteLine();

        
        Console.WriteLine("Motorcycle melumatlarını daxil edin:");
        Console.Write("Brand: ");
        string motoBrand = Console.ReadLine();

        Console.Write("Model: ");
        string motoModel = Console.ReadLine();

        Console.Write("Year: ");
        int motoYear = Convert.ToInt32(Console.ReadLine());

        Console.Write("Fuel Type: ");
        string motoFuel = Console.ReadLine();

        Console.Write("Engine Size: ");
        int motoEngine = Convert.ToInt32(Console.ReadLine());

        Motorcycle motorcycle = new Motorcycle(motoBrand, motoModel, motoYear, motoFuel, motoEngine);
        garage.AddVehicle(motorcycle);



        Console.WriteLine();

        
        Console.WriteLine("Truck melumatlarını daxil edin:");
        Console.Write("Brand: ");
        string truckBrand = Console.ReadLine();

        Console.Write("Model: ");
        string truckModel = Console.ReadLine();

        Console.Write("Year: ");
        int truckYear = Convert.ToInt32(Console.ReadLine());

        Console.Write("Load Capacity: ");
        int truckCapacity = Convert.ToInt32(Console.ReadLine());

        Truck truck = new Truck(truckBrand, truckModel, truckYear,truckCapacity);
        garage.AddVehicle(truck);

        
        garage.ShowAllVehicles();



















    }
}