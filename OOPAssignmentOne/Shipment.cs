using System;
using System.Collections.Generic;
using System.Text;

namespace OOPAssignmentOne
{
    public struct Shipment
    {
        private string trackingCode;
        private string description;
        private double weight;
        private decimal deliveryFee;

        public string TrackingCode
        {
            get { return trackingCode; }
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    trackingCode = value;
            }
        }

        public string Description
        {
            get { return description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    description = value;
            }
        }

        public double Weight
        {
            get { return weight; }
            set
            {
                if (value > 0)
                    weight = value;
            }
        }

        public decimal DeliveryFee
        {
            get { return deliveryFee; }
            private set
            {
                if (value > 0)
                    deliveryFee = value;
            }
        }

        public DeliveryAddress Destination { get; set; }

        public decimal EstimatedCost
        {
            get { return DeliveryFee + ((decimal)Weight * 5); }
        }

        // Constructor 1
        public Shipment(string trackingCode)
        {
            this = default;

            if (string.IsNullOrWhiteSpace(trackingCode))
                throw new ArgumentException("Invalid Tracking Code");

            TrackingCode = trackingCode;
            Description = "Unknown";
            Weight = 1;
            DeliveryFee = 50;

            Destination = new DeliveryAddress(
                "Unknown", "Unknown", 0);
        }

        // Constructor 2
        public Shipment(
            string trackingCode,
            string description,
            double weight,
            decimal deliveryFee,
            DeliveryAddress destination)
        {
            this = default;

            if (string.IsNullOrWhiteSpace(trackingCode))
                throw new ArgumentException("Invalid Tracking Code");

            TrackingCode = trackingCode;

            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;

            Destination = destination;

            // Default values if constructor inputs are invalid
            if (string.IsNullOrWhiteSpace(description))
                Description = "Unknown";

            if (weight <= 0)
                Weight = 1;

            if (deliveryFee <= 0)
                DeliveryFee = 50;
        }

        // Update Delivery Fee
        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
                DeliveryFee = newFee;
        }

        // Print Shipment
        public void PrintShipment()
        {
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight} KG");
            Console.WriteLine($"Delivery Fee: {DeliveryFee} EGP");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }
    }
}
