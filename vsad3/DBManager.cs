using System;
using System.Collections.Generic;
using System.Linq;
using Npgsql;

namespace vsad3
{
    public class DatabaseManager
    {
        private string _connectionString;

        public DatabaseManager()
        {
            _connectionString = GetConnectionString();
            InitializeDatabase();
        }

        private string GetConnectionString()
        {
            return "Host=localhost;Port=5432;Username=postgres;Password=1111;Database=vsad3";
        }

        private void InitializeDatabase()
        {
            try
            {
                using (var connection = new NpgsqlConnection(_connectionString))
                {
                    connection.Open();
                    Console.WriteLine("Подключение к PostgreS");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Не удалось подключиться: {ex.Message}");
            }
        }

        public (List<Location> locations, List<Car> cars, List<Model> models) LoadAllData()
        {
            var locations = new List<Location>();
            var cars = new List<Car>();
            var models = new List<Model>();

            using (var connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();

                using (var cmd = new NpgsqlCommand("SELECT * FROM Models ORDER BY Id", connection))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        models.Add(new Model
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            Producer = reader["Producer"].ToString(),
                            BodyType = reader["BodyType"].ToString(),
                            TransType = (TransmissionType)Convert.ToInt32(reader["TransType"])
                        });
                    }
                }
                using (var cmd = new NpgsqlCommand("SELECT * FROM Locations ORDER BY Id", connection))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        locations.Add(new Location
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            City = reader["City"].ToString(),
                            Address = reader["Address"].ToString()
                        });
                    }
                }

                using (var cmd = new NpgsqlCommand(
                    @"SELECT * FROM Cars ORDER BY VIN", connection))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        cars.Add(new Car
                        {
                            VIN = reader["VIN"].ToString(),
                            Class = (CarClass)Convert.ToInt32(reader["Class"]),
                            RentalPrice = Convert.ToDouble(reader["RentalPrice"]),
                            ModelId = Convert.ToInt32(reader["ModelId"]),
                            LocationId = Convert.ToInt32(reader["LocationId"])
                        });
                    }
                }
            }

            return (locations, cars, models);
        }

        public void ExecuteCommands(List<string> commands)
        {
            if (commands.Count == 0)
            {
                Console.WriteLine($"Нет команд");
                return;
            }

            using (var connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();

                foreach (var command in commands)
                {
                    Console.WriteLine($"{command}");
                    try
                    {
                        using (var cmd = new NpgsqlCommand(command, connection))
                        {
                            cmd.ExecuteNonQuery();
                            Console.WriteLine("Успешно");
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Ошибка: {ex.Message}");
                    }
                }
            }
        }

        public void ExecuteCommand(string sql)
        {
            using (var connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();
                using (var cmd = new NpgsqlCommand(sql, connection))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}