using System;
using System.Collections.Generic;
using System.Linq;

namespace vsad3
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("Подключение к PostgreSQL");
                var dbManager = new DatabaseManager();

                Console.WriteLine("\nЧтение данных");
                var (locations, cars, models) = dbManager.LoadAllData();

                ShowData(locations, cars, models);
                Console.ReadKey();

                Console.WriteLine("\n Новые объекты и инсерты");
                var newModels = CreateNewModels();
                var insertCommands = SqlGenerator.GenerateCommands(newModels.Cast<object>().ToList(), "INSERT");
                dbManager.ExecuteCommands(insertCommands);
                Console.ReadKey();

                var newLocations = CreateNewLocations();
                insertCommands = SqlGenerator.GenerateCommands(newLocations.Cast<object>().ToList(), "INSERT");
                dbManager.ExecuteCommands(insertCommands);
                Console.ReadKey();

                var newCars = CreateNewCars();
                insertCommands = SqlGenerator.GenerateCommands(newCars.Cast<object>().ToList(), "INSERT");
                dbManager.ExecuteCommands(insertCommands);
                Console.ReadKey();

                Console.WriteLine("\nАпдейты");
                var updatedCars = UpdateCars(cars);
                var updateCommands = SqlGenerator.GenerateCommands(updatedCars.Cast<object>().ToList(), "UPDATE");
                dbManager.ExecuteCommands(updateCommands);
                Console.ReadKey();


                var updatedModels = UpdateModels(models);
                updateCommands = SqlGenerator.GenerateCommands(updatedModels.Cast<object>().ToList(), "UPDATE");
                dbManager.ExecuteCommands(updateCommands);
                Console.ReadKey();

                Console.WriteLine("\nУдаление объектов");
                var entitiesToDelete = SelectEntityToDelete(cars, models, locations);
                var deleteCommands = SqlGenerator.GenerateCommands(entitiesToDelete, "DELETE");
                dbManager.ExecuteCommands(deleteCommands);
                Console.ReadKey();

                Console.WriteLine("\nВыводим все");
                var (finalLocations, finalCars, finalModels) = dbManager.LoadAllData();

                ShowData(finalLocations, finalCars, finalModels);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nОШИБКА: {ex.Message}");
                Console.WriteLine(ex.StackTrace);
            }

            Console.WriteLine("\nЛюбая клавиша для выхода");
            Console.ReadKey();
        }

        static void ShowData(List<Location> locations, List<Car> cars, List<Model> models)
        {
            Console.WriteLine("\nАвтомобили в БД:");
            Console.WriteLine(new string('-', 50));

            foreach (var car in cars)
            {
                var model = models.FirstOrDefault(m => m.Id == car.ModelId);
                var location = locations.FirstOrDefault(l => l.Id == car.LocationId);

                Console.WriteLine($"VIN: {car.VIN}");
                Console.WriteLine($"  Модель: {model?.Producer ?? "N/A"} ({model?.BodyType})");
                Console.WriteLine($"  Трансмиссия: {model?.TransType}, Класс: {car.Class}");
                Console.WriteLine($"  Цена: {car.RentalPrice} руб., Локация: {location?.City ?? "N/A"}");
                Console.WriteLine();
            }
        }

        static List<Model> CreateNewModels()
        {
            return new List<Model>
            {
                new Model
                {
                    Producer = "Volkswagen",
                    BodyType = "Хэтчбек",
                    TransType = TransmissionType.Automatic,
                },
                new Model
                {
                    Producer = "BMW",
                    BodyType = "Внедорожник",
                    TransType = TransmissionType.Robotic,
                }
            };
        }

        static List<Location> CreateNewLocations()
        {
            return new List<Location>
            {
                new Location
                {
                    City = "Казань",
                    Address = "ул. Баумана, 10"
                },
                new Location
                {
                    City = "Екатеринбург",
                    Address = "ул. Ленина, 25"
                }
            };
        }

        static List<Car> CreateNewCars()
        {
            return new List<Car>
            {
                new Car
                {
                    VIN = "Volk123",
                    Class = CarClass.Comfort,
                    RentalPrice = 2200.00,
                    ModelId = 3,
                    LocationId = 3
                },
                new Car
                {
                    VIN = "BMW456",
                    Class = CarClass.Premium,
                    RentalPrice = 5500.00,
                    ModelId = 4,
                    LocationId = 4
                }
            };
        }

        static List<Car> UpdateCars(List<Car> cars)
        {
            var updated = new List<Car>();
            if (cars.Count > 0)
            {
                var firstCar = cars[0];
                firstCar.RentalPrice *= 500.00;
                firstCar.Class = CarClass.Business;
                firstCar.LocationId = 3;
                updated.Add(firstCar);
                Console.WriteLine($"  Автомобиль VIN={firstCar.VIN}: цена +500, класс изменен на Business");
            }

            return updated;
        }

        static List<Model> UpdateModels(List<Model> models)
        {
            var updated = new List<Model>();

            if (models.Count > 0)
            {
                var firstModel = models[0];
                firstModel.TransType = TransmissionType.Robotic;
                firstModel.BodyType = "Седан";
                updated.Add(firstModel);
                Console.WriteLine($"  Модель {firstModel.Producer}: трансмиссия изменена на Robotic");
            }

            return updated;
        }

        static List<object> SelectEntityToDelete(List<Car> cars, List<Model> models, List<Location> locations)
        {
            var toDelete = new List<object>();
            if (cars.Count > 0)
            {
                var car = cars.Where(c => c.VIN == "DEF").ToList()[0];
                toDelete.Add((object)car);
                Console.WriteLine($"  Удаляем автомобиль VIN={car.VIN}");
            }

            if (locations.Count > 0)
            {
                var firstLoc = locations.Where(l => l.Id == 1).ToList()[0];
                toDelete.Add((object)firstLoc);
                Console.WriteLine($"  Удаляем локацию {firstLoc.Id}, ");
            }
            return toDelete;
        }
    }
}