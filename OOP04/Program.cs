using OOP04.Classes;
using OOP04.Interfaces;

namespace OOP04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question1
            ////a) What is Abstraction in Object-Oriented Programming?
            ////hiding implementation details and showing only the essential information.
            ////---------------------------------------------------------------------
            ////b) Why is abstraction considered one of the four pillars of OOP?
            ////it hides implementation details, reduces complexity, and makes the code easier to maintain and reuse






            #endregion
            #region Question2
            ////a) What is the difference between an Abstract Class and an Interface?
            ////Abstract : A class that can contain both implemented and abstract members, and other classes can inherit from it
            ////interface : A contract that defines members that a class must implement
            ////------------------------------------------------------------------
            ////b) When would you choose an Interface instead of an Abstract Class?
            //// when we want to define a common contract or behavior that different classes must implement, even if they are not related by inheritance
            ////-----------------------------------------------------------------
            ////c) Can a class inherit from multiple abstract classes? Can it implement multiple interfaces?
            ////no,it not supported in c#,but can implemnt a multiple interfaces





            #endregion
            #region Question3
            //
            //StandardShipment standardShipment = new StandardShipment("SH001", "Laptop", 3m, 80m, new DeliveryAddress("Zagzig", "TOLBA OWIDA ", 19));
            //ExpressShipment expressShipment = new ExpressShipment("SH002", "Mobile phone ", 2m, 100m, new DeliveryAddress("cairo", "Nasr city", 10),30m);
            //InternationalShipment internationalShipment = new InternationalShipment("SH003", "Television", 8m, 120m, new DeliveryAddress("Munich", "Kaufingerstrabe", 11), "Germany", 100m);

            //IInsurable[] insurable =
            //{
            //    standardShipment,
            //     expressShipment,
            //     internationalShipment
            //};
            //DeliveryCenter center = new DeliveryCenter("Center");
            //Console.WriteLine("==========================================\nDelivery Center\n==========================================\n");
            //center.AddShipment(standardShipment);
            //center.AddShipment(expressShipment);
            //center.AddShipment(internationalShipment);
            //center.PrintAllShipments();

            //Console.WriteLine("===== Tracking Status =====");
            //center.PrintTrackingStatues();
            //Console.WriteLine("===============================");
            //Console.WriteLine("\nInsurance\n");
            //foreach (IInsurable insurable1 in insurable)
            //{
            //    Console.WriteLine($"Insurance {insurable1.CalculateInsurance()} EGP");
            //}
            //Console.WriteLine("===============================");
            //Console.WriteLine("Interface Polymorphism Demonstrated Successfully.");

            #endregion


        }
    }
}
