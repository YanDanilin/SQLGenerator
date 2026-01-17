using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;

namespace vsad3
{
    public static class SqlGenerator
    {

        public static List<string> GenerateCommands(List<object> entities, string option)
        {
            var commands = new List<string>();

            var models = entities.OfType<Model>().ToList();
            var locations = entities.OfType<Location>().ToList();
            var cars = entities.OfType<Car>().ToList();

            if (option == "INSERT")
            {
                if (models.Any())
                {
                    commands.AddRange(models.Select(GenerateModelInsert));
                }
                if (locations.Any())
                {
                    commands.AddRange(locations.Select(GenerateLocationInsert));
                }
                if (cars.Any())
                {
                    commands.AddRange(cars.Select(GenerateCarInsert));
                }
            }
            else if (option == "UPDATE")
            {
                if (models.Any())
                {
                    commands.AddRange(models.Select(GenerateModelUpdate));
                }
                if (locations.Any())
                {
                    commands.AddRange(locations.Select(GenerateLocationUpdate));
                }
                if (cars.Any())
                {
                    commands.AddRange(cars.Select(GenerateCarUpdate));
                }
            } 
            else if (option == "DELETE")
            {
                if (cars.Any())
                {
                    commands.AddRange(cars.Select(GenerateCarDelete));
                }
                if (models.Any())
                {
                    commands.AddRange(models.Select(GenerateModelDelete));
                }
                if (locations.Any())
                {
                    commands.AddRange(locations.Select(GenerateLocationDelete));
                }
            }
            return commands;
        }
        
        private static string GenerateModelInsert(Model model)
        {
            return $@"
                INSERT INTO Models (Producer, BodyType, TransType) 
                VALUES ('{Escape(model.Producer)}', '{Escape(model.BodyType)}', {(int)model.TransType})";
        }

        private static string GenerateLocationInsert(Location location)
        {
            return $@"
                INSERT INTO Locations (City, Address) 
                VALUES ('{Escape(location.City)}', '{Escape(location.Address)}')";
        }

        private static string GenerateCarInsert(Car car)
        {
            return $@"
                INSERT INTO Cars (VIN, Class, RentalPrice, ModelId, LocationId) 
                VALUES ('{Escape(car.VIN)}', {(int)car.Class}, {car.RentalPrice}, 
                        {car.ModelId}, {car.LocationId})";
        }

        private static string GenerateModelUpdate(Model model)
        {
            return $@"
                UPDATE Models 
                SET Producer = '{Escape(model.Producer)}', 
                    BodyType = '{Escape(model.BodyType)}', 
                    TransType = {(int)model.TransType}
                WHERE Id = {model.Id}";
        }

        private static string GenerateLocationUpdate(Location location)
        {
            return $@"
                UPDATE Locations 
                SET City = '{Escape(location.City)}', 
                    Address = '{Escape(location.Address)}'
                WHERE Id = {location.Id}";
        }

        private static string GenerateCarUpdate(Car car)
        {
            return $@"
                UPDATE Cars 
                SET Class = {(int)car.Class}, 
                    RentalPrice = {car.RentalPrice},
                    ModelId = {car.ModelId},
                    LocationId = {car.LocationId}
                WHERE VIN = '{Escape(car.VIN)}'";
        }

        private static string GenerateModelDelete(Model model)
        {
            return $"DELETE FROM Models WHERE Id = {model.Id}";
        }

        private static string GenerateLocationDelete(Location location)
        {
            return $"DELETE FROM Locations WHERE Id = {location.Id}";
        }

        private static string GenerateCarDelete(Car car)
        {
            return $"DELETE FROM Cars WHERE VIN = '{Escape(car.VIN)}'";
        }

        private static string Escape(string value)
        {
            return value?.Replace("'", "''") ?? "";
        }
    }
}