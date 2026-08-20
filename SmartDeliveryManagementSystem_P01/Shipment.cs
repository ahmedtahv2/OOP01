using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace SmartDeliveryManagementSystem_P01
{
    internal struct Shipment
    {
        //Fields
        private string trackingCode;
        private string description;
        private double weight;
        private decimal deliveryFee;

        //Constructors
        public Shipment(string trackingCode)
        {
            if(!string.IsNullOrWhiteSpace(trackingCode))
           this.trackingCode = trackingCode;

            description = "Unknown";
            weight = 1;
            deliveryFee = 50;
            Destination = default;
        }
        public Shipment(string trackingCode , string description , double weight , decimal deliveryFee ,DeliveryAddress destination )
        {
            if (!string.IsNullOrWhiteSpace(trackingCode))
                this.trackingCode = trackingCode;

            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;

        }

        //Properties
        public DeliveryAddress Destination { get; set; }
        public string TrackingCode
        {
            get { return trackingCode; }
        }
        public string Description 
        {
            get {  return description; }
            set
            {
                if(!string.IsNullOrWhiteSpace(value))
                    description = value;
            }
        }
        public double Weight 
        {
            get { return weight; }
            set
            {
                if(value>0)
                    weight = value;
            } 
        }
        public decimal DeliveryFee 
        {
            get { return deliveryFee; }
          private  set
            {
                if (value>0)
                    deliveryFee = value;
            }
        }
        public decimal EstimatedCost 
        { 
            get
            {
                return deliveryFee + (decimal)(weight * 5);
            }  
        }


        //Methods
        public decimal UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                this.deliveryFee = newFee;
            }
            return deliveryFee;
        }
        public  string PrintShipment()
        {
            return $"Tracking Code: {trackingCode}\nDescription: {description}\nWeight: {weight} kg\nDelivery Fee: ${deliveryFee}\nEstimated Cost: ${EstimatedCost}\nDestination: {Destination.GetFullAddress()}";
        }

        //Override
        public override string ToString()
        {
            return $"Tracking Code: {trackingCode}\n" +
                   $"Description: {description}\n" +
                   $"Weight: {weight} kg\n" +
                   $"Delivery Fee: ${deliveryFee}\n" +
                   $"Estimated Cost: ${EstimatedCost}\n" +
                   $"Destination: {Destination.GetFullAddress()}";
        }

    }
}
