using System;
using System.Collections.Generic;
using System.IO;

namespace homework17
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Car> cars = new List<Car>();
            string filePath = Path.Combine("data", "CarsData.txt");

            
            if (File.Exists(filePath))
            {
                string[] lines = File.ReadAllLines(filePath);
                foreach (var line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;

                    string[] parts = line.Split(',');
                    if (parts.Length == 5)
                    {
                        string brand = parts[0].Trim();
                        string model = parts[1].Trim();
                        int year = int.Parse(parts[2].Trim());
                        decimal price = decimal.Parse(parts[3].Trim());
                        string color = parts[4].Trim();

                        cars.Add(new Car(brand, model, year, price, color));
                    }
                }
            }
            else
            {
                Console.WriteLine("ფაილი ვერ მოიძებნა Data ფოლდერში!");
            }

           
            Console.WriteLine("=== ყველა მანქანა სიაში ===");
            ShowAllCars(cars);

            
            Console.WriteLine("\n=== ახალი მანქანის დამატება ===");
            AddCar(cars);

            
            Console.WriteLine("\n=== მანქანის ძებნა სახელით ===");
            Console.Write("შეიყვანეთ მოსაძებნი მანქანის ბრენდი (მაგ: Toyota): ");
            string searchBrand = Console.ReadLine();
            FindCarByName(cars, searchBrand);
        }

       
        public static void ShowAllCars(List<Car> cars)
        {
            foreach (var car in cars)
            {
                car.DisplayInfo();
            }
        }

        
        public static void AddCar(List<Car> cars)
        {
            Console.Write("შეიყვანეთ ბრენდი: ");
            string brand = Console.ReadLine();

            Console.Write("შეიყვანეთ მოდელი: ");
            string model = Console.ReadLine();

            Console.Write("შეიყვანეთ წელი: ");
            int year = int.Parse(Console.ReadLine());

            Console.Write("შეიყვანეთ ფასი: ");
            decimal price = decimal.Parse(Console.ReadLine());

            Console.Write("შეიყვანეთ ფერი: ");
            string color = Console.ReadLine();

            Car newCar = new Car(brand, model, year, price, color);
            cars.Add(newCar);
            Console.WriteLine("მანქანა წარმატებით დაემატა!");
        }

        
        public static void FindCarByName(List<Car> cars, string brandName)
        {
            bool found = false;
            foreach (var car in cars)
            {
                if (car.Brand.Equals(brandName, StringComparison.OrdinalIgnoreCase))
                {
                    car.DisplayInfo();
                    found = true;
                }
            }

            if (!found)
            {
                Console.WriteLine($"მანქანა სახელით '{brandName}' ვერ მოიძებნა.");
            }
        }
    }
}
```[cite: 5]