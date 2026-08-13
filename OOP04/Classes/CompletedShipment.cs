using System;
using System.Collections.Generic;
using System.Text;

namespace OOP04.Classes
{
    internal sealed class CompletedShipment : Shipment
    {
        public CompletedShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination) : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        public override decimal EstimatedCost => Deliveryfree + (Weight * 5) ;


        public override void PrintShipment()
        {

            Console.WriteLine("Express Shipment\n");
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   : {Description}");
            Console.WriteLine($"Weight        : {Weight} KG");
            Console.WriteLine($"Delivery Fee  : {Deliveryfree} EGP");
            Console.WriteLine($"Destination   : {Destination.GetFullAddress()}");
            
        }
    }
}
