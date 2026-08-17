using System;
using System.Collections.Generic;
using System.Text;

namespace SmartDeliveryManagementSystem_P01
{
    internal struct DeliveryAddress
    {
        string City;
        string Street;
        int BuildingNumber;

        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }
        public string GetFullAddress()
        {
            return $"{BuildingNumber} {Street}, {City}";
        }
    }
}
