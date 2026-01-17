using System;
using System.Collections.Generic;
using System.Text;

namespace vsad3
{
    public enum CarClass
    {
        Economy,
        Comfort,
        Business,
        Premium
    }

    public enum TransmissionType
    {
        Manual,
        Automatic,
        Robotic
    }

    public class Location
    {
        public int Id { get; set; }
        public string City { get; set; }
        public string Address { get; set; }
    }

    public class Car
    {
        public string VIN { get; set; }
        public CarClass Class { get; set; } = CarClass.Comfort;
        public double RentalPrice { get; set; }
        public int ModelId { get; set; }
        public int LocationId { get; set; }
    }

    public class Model
    {
        public int Id { get; set; }
        public string Producer { get; set; }
        public string BodyType { get; set; }
        public TransmissionType TransType { get; set; } = TransmissionType.Manual;
    }
}