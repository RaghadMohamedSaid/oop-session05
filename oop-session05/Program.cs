using System;
/*
Q1. Object Copying
a) What happens when you assign one object variable to another object variable?

The reference of the first object is copied to the second variable. Both variables point to the same object in memory.

b) Does assigning one object to another create a new object? Explain.

No, it does not create a new object. It only copies the reference, so both variables refer to the same object.

c) What is the difference between copying an object and copying its reference?
- Copying a reference means both variables point to the same object.
- Copying an object means creating a new object with the same data, independent of the original object.
Q2. Shallow Copy vs Deep Copy
a) What is a Shallow Copy?

A Shallow Copy creates a new object and copies the values of its fields. Reference-type fields still refer to the same objects.

b) What is a Deep Copy?

A Deep Copy creates a new object and also creates copies of its referenced objects. The original and copied objects are independent.

c) What happens to reference-type members when a Shallow Copy is created?

Reference-type members are shared between the original and copied objects. Both objects point to the same referenced objects.

d) What happens to reference-type members when a Deep Copy is created?

New independent objects are created for reference-type members, so changes in the copied object do not affect the original.

e) Give one situation where Deep Copy would be safer than Shallow Copy.

When copying a customer's order that contains a delivery address. Deep Copy prevents changes to the copied address from affecting the original order.
Q3. Static Members
a) What is a static field, and how is it different from an instance field?

A static field belongs to the class itself and is shared between all objects. An instance field belongs to each individual object.

b) What is a static method? Can a static method directly access instance members?

A static method belongs to the class and can be called without creating an object.

No, it cannot directly access instance members because they belong to specific objects.

c) What is a static constructor, and when is it executed?

A static constructor initializes static members. It is executed automatically once before the class is used for the first time. It cannot be called manually.

d) What is a static class? Can you create an object from a static class?

A static class is a class that contains only static members.

No, you cannot create an object from a static class.
Q4. Extension Methods
a) What is an Extension Method?

An Extension Method allows developers to add new methods to an existing class without modifying its original source code.

b) What keyword must be used in the first parameter of an extension method?

The this keyword.

c) Where must an extension method be declared?

It must be declared inside a static class, and the extension method itself must be static.

d) Can an extension method access private members of the class it extends?

No, it cannot directly access private members. It can only access members that are accessible to it.
Q5. Partial Classes and Partial Methods
a) What is a Partial Class?

A Partial Class allows one class to be divided into multiple parts across different files using the partial keyword.

b) Why would a developer split one class into multiple files?

To organize the code, improve readability, and make large classes easier to maintain.

c) What is a Partial Method?

A Partial Method is a method declared in one part of a partial class and implemented in another part of the same class.

d) What happens if a declared partial method has no implementation?

If it is a traditional optional partial method (like partial void without accessibility modifiers), the compiler removes its declaration and calls during compilation. 
*/
namespace oop_session05
{
    public class StandardShipment : Shipment, ITrackable, IInsurable
    {
        public StandardShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        public override decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5); }
        }

        public override void PrintShipment()
        {
            Console.WriteLine("\nStandard Shipment");
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   : {Description}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost:0.##} EGP");
            Console.WriteLine("------------------------------------------");
        }

        public override string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} is Ready.";
        }

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.05m;
        }
    }

    public class ExpressShipment : Shipment, ITrackable, IInsurable
    {
        public decimal ExtraFee { get; private set; }

        public ExpressShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination,
            decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            if (extraFee >= 0)
                ExtraFee = extraFee;
        }

        public override decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5) + ExtraFee; }
        }

        public override void PrintShipment()
        {
            Console.WriteLine("\nExpress Shipment");
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Extra Fee     : {ExtraFee:0.##} EGP");
            Console.WriteLine($"Estimated Cost: {EstimatedCost:0.##} EGP");
            Console.WriteLine("------------------------------------------");
        }

        public override string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} is Out for Delivery.";
        }

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.08m;
        }
    }

    public class InternationalShipment : Shipment, ITrackable, IInsurable
    {
        public string DestinationCountry { get; private set; }
        public decimal CustomsFee { get; private set; }

        public InternationalShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination,
            string destinationCountry,
            decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            DestinationCountry = !string.IsNullOrWhiteSpace(destinationCountry)
                ? destinationCountry.Trim()
                : "Unknown";

            if (customsFee >= 0)
                CustomsFee = customsFee;
        }

        public override decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5) + CustomsFee; }
        }

        public override void PrintShipment()
        {
            Console.WriteLine("\nInternational Shipment");
            Console.WriteLine($"Tracking Code        : {TrackingCode}");
            Console.WriteLine($"Destination Country  : {DestinationCountry}");
            Console.WriteLine($"Estimated Cost       : {EstimatedCost:0.##} EGP");
            Console.WriteLine("------------------------------------------");
        }

        public override string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} has been Delivered.";
        }

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.12m;
        }

        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine("\n--- Customs Report ---");
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Customs Fee: {CustomsFee}");
            Console.WriteLine($"Shipment Cost: {EstimatedCost}");
        }
    }

    public class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination,
            string destinationCountry,
            decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination, destinationCountry, customsFee)
        {
        }

        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine("\n--- Priority Customs Report ---");
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Priority Country: {DestinationCountry}");
            Console.WriteLine($"Customs Fee: {CustomsFee}");
            Console.WriteLine($"Total Cost: {EstimatedCost}");
        }

        public override void PrintShipment()
        {
            Console.WriteLine("\n=== Priority International Shipment ===");
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost}");
        }
    }

    public sealed class CompletedShipment : Shipment, ITrackable, IInsurable
    {
        public CompletedShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        public override decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5); }
        }

        public override void PrintShipment()
        {
            Console.WriteLine("\n=== Completed Shipment ===");
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost}");
            Console.WriteLine("Status: Completed");
        }

        public override string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} has been Delivered.";
        }

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.05m;
        }
    }

    public static class DeliveryReport
    {
        public static void PrintShipment(ITrackable shipment)
        {
            if (shipment == null)
                return;

            Console.WriteLine(shipment.GetTrackingStatus());
        }

        public static void PrintInsurance(IInsurable shipment)
        {
            if (shipment == null)
                return;

            Console.WriteLine($"Insurance Cost: {shipment.CalculateInsurance():F2} EGP");
        }
    }

    public class Driver
    {
        public int DriverId { get; set; }
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }

        public Driver(int driverId, string fullName, string phoneNumber)
        {
            DriverId = driverId;
            FullName = fullName;
            PhoneNumber = phoneNumber;
        }

        public void PrintDriver()
        {
            Console.WriteLine($"Driver ID: {DriverId}");
            Console.WriteLine($"Driver Name: {FullName}");
            Console.WriteLine($"Phone Number: {PhoneNumber}");
        }
    }

    public class DeliveryCenter
    {
        private Shipment[] _shipments;
        private int _count;

        public string CenterName { get; set; }
        public Driver Driver { get; set; }

        public DeliveryCenter(string centerName)
        {
            CenterName = centerName;
            _shipments = new Shipment[20];
            _count = 0;
        }

        public Shipment this[int index]
        {
            get => (index >= 0 && index < _count) ? _shipments[index] : null;
            set { if (index >= 0 && index < _count) _shipments[index] = value; }
        }

        public Shipment this[string trackingCode]
        {
            get
            {
                if (string.IsNullOrWhiteSpace(trackingCode))
                    return null;

                for (int i = 0; i < _count; i++)
                {
                    if (_shipments[i].TrackingCode.Equals(
                        trackingCode.Trim(),
                        StringComparison.OrdinalIgnoreCase))
                    {
                        return _shipments[i];
                    }
                }

                return null;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            if (shipment == null || _count >= _shipments.Length)
                return false;

            _shipments[_count++] = shipment;
            return true;
        }

        public bool RemoveShipment(string trackingCode)
        {
            if (string.IsNullOrWhiteSpace(trackingCode))
                return false;

            for (int i = 0; i < _count; i++)
            {
                if (_shipments[i].TrackingCode.Equals(
                    trackingCode.Trim(),
                    StringComparison.OrdinalIgnoreCase))
                {
                    for (int j = i; j < _count - 1; j++)
                        _shipments[j] = _shipments[j + 1];

                    _shipments[--_count] = null;
                    return true;
                }
            }

            return false;
        }

        public void PrintAllShipments()
        {
            Console.WriteLine("==========================================");
            Console.WriteLine(CenterName);
            Console.WriteLine("==========================================");

            if (Driver != null)
            {
                Console.WriteLine("\n--- Assigned Driver ---");
                Driver.PrintDriver();
            }

            if (_count == 0)
            {
                Console.WriteLine("No shipments available.");
                return;
            }

            for (int i = 0; i < _count; i++)
                _shipments[i].PrintShipment();
        }

        public void PrintTrackingStatuses()
        {
            Console.WriteLine("\n==========================================");
            Console.WriteLine("Tracking Status");
            Console.WriteLine("==========================================");

            for (int i = 0; i < _count; i++)
            {
                if (_shipments[i] is ITrackable trackable)
                    Console.WriteLine(trackable.GetTrackingStatus());
            }
        }
    }

    public static class DeliveryHelper
    {
        public static void PrintShipmentDetails(Shipment shipment)
        {
            if (shipment == null)
                return;

            shipment.PrintShipment();
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            StandardShipment standard = new StandardShipment(
                "SH001",
                "Laptop",
                9m,
                50m,
                new DeliveryAddress("Assiut", "Nile Street", 10)
            );

            ExpressShipment express = new ExpressShipment(
                "SH002",
                "Mobile",
                4m,
                50m,
                new DeliveryAddress("Cairo", "Main Street", 20),
                30m
            );

            InternationalShipment international = new InternationalShipment(
                "SH003",
                "Computer",
                8m,
                100m,
                new DeliveryAddress("Berlin", "Main Street", 15),
                "Germany",
                120m
            );
            // Assignment 05: initialize tracking states for the demonstration.
            express.UpdateTrackingStatus("Out For Delivery");
            international.UpdateTrackingStatus("Delivered");

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Creating Shipments...");
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Standard Shipment Created");
            Console.WriteLine("Express Shipment Created");
            Console.WriteLine("International Shipment Created");
            Console.WriteLine($"\nTotal Shipments Created : {Shipment.GetTotalShipmentsCreated()}");

            // Object assignment: both variables refer to the same object.
            DeliveryUtilities.PrintSystemTitle();
            Console.WriteLine("Object Copying");
            DeliveryUtilities.PrintSeparator();
            Shipment shipment1 = standard;
            Shipment shipment2 = shipment1;
            Console.WriteLine($"Original Shipment  : {shipment1.TrackingCode}");
            Console.WriteLine($"Assigned Shipment  : {shipment2.TrackingCode}");
            Console.WriteLine($"Same Object : {ReferenceEquals(shipment1, shipment2)}");

            // Shallow copy: different Shipment, shared reference-type address.
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Shallow Copy");
            DeliveryUtilities.PrintSeparator();
            Shipment shallowCopy = standard.ShallowCopy();
            Console.WriteLine($"Original Shipment Address : {standard.Destination.City}");
            Console.WriteLine($"Copied Shipment Address   : {shallowCopy.Destination.City}");
            Console.WriteLine("\nChanging copied shipment address...");
            shallowCopy.Destination.City = "Giza";
            Console.WriteLine($"Original Shipment Address : {standard.Destination.City}");
            Console.WriteLine($"Copied Shipment Address   : {shallowCopy.Destination.City}");
            Console.WriteLine($"Same DeliveryAddress Object : {ReferenceEquals(standard.Destination, shallowCopy.Destination)}");

            // Restore original address before testing deep copy.
            standard.Destination.City = "Cairo";

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Deep Copy");
            DeliveryUtilities.PrintSeparator();
            Shipment deepCopy = standard.DeepCopy();
            Console.WriteLine($"Original Shipment Address : {standard.Destination.City}");
            Console.WriteLine($"Copied Shipment Address   : {deepCopy.Destination.City}");
            Console.WriteLine("\nChanging copied shipment address...");
            deepCopy.Destination.City = "Giza";
            Console.WriteLine($"Original Shipment Address : {standard.Destination.City}");
            Console.WriteLine($"Copied Shipment Address   : {deepCopy.Destination.City}");
            Console.WriteLine($"Same DeliveryAddress Object : {ReferenceEquals(standard.Destination, deepCopy.Destination)}");

            // CopyShipment is provided as the full independent-copy operation.
            Shipment copiedShipment = standard.CopyShipment();
            Console.WriteLine($"CopyShipment created independent object : {!ReferenceEquals(standard, copiedShipment)}");

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Extension Methods");
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine(standard.GetSummary());
            Console.WriteLine(express.GetSummary());
            Console.WriteLine(international.GetSummary());
            Console.WriteLine($"\nSH001 Is Delivered : {standard.IsDelivered()}");
            Console.WriteLine($"SH003 Is Delivered : {international.IsDelivered()}");

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Tracking Status");
            DeliveryUtilities.PrintSeparator();
            standard.UpdateTrackingStatus("Out For Delivery");

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Static Utilities");
            DeliveryUtilities.PrintSeparator();
            DeliveryUtilities.PrintSystemTitle();
            Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Partial Method");
            DeliveryUtilities.PrintSeparator();
            standard.UpdateTrackingStatus("Delivered");


            DeliveryCenter center = new DeliveryCenter("Delivery Center");
            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);

            center.PrintAllShipments();
            center.PrintTrackingStatuses();

            Console.WriteLine("\n==========================================");
            Console.WriteLine("Insurance");
            Console.WriteLine("==========================================");
            Console.WriteLine($"Standard Shipment Insurance : {standard.CalculateInsurance():F2} EGP");
            Console.WriteLine($"Express Shipment Insurance : {express.CalculateInsurance():F2} EGP");
            Console.WriteLine($"International Shipment Insurance : {international.CalculateInsurance():F2} EGP");

            Console.WriteLine("\n==========================================");
            Console.WriteLine("ITrackable Array Demonstration");
            Console.WriteLine("==========================================");
            ITrackable[] trackableShipments = { standard, express, international };
            foreach (ITrackable shipment in trackableShipments)
                DeliveryReport.PrintShipment(shipment);

            Console.WriteLine("\n==========================================");
            Console.WriteLine("IInsurable Array Demonstration");
            Console.WriteLine("==========================================");
            IInsurable[] insurableShipments = { standard, express, international };
            foreach (IInsurable shipment in insurableShipments)
                DeliveryReport.PrintInsurance(shipment);

            Console.WriteLine("\n==========================================");
            Console.WriteLine("Delivery Report Demonstration");
            Console.WriteLine("==========================================");
            DeliveryReport.PrintShipment(standard);
            DeliveryReport.PrintInsurance(standard);

            Console.WriteLine("\n==========================================");
            Console.WriteLine("Assignment 03 Features");
            Console.WriteLine("==========================================");

            Console.WriteLine("\n--- Update Weight Demonstration ---");
            Console.WriteLine($"Original Weight: {standard.Weight}");
            standard.UpdateWeight(10m);
            Console.WriteLine($"After UpdateWeight(10): {standard.Weight}");
            standard.UpdateWeight(10m, 2m);
            Console.WriteLine($"After UpdateWeight(10, 2): {standard.Weight}");

            Console.WriteLine("\n--- Search Shipment ---");
            Shipment foundShipment = center["SH002"];
            if (foundShipment != null)
            {
                Console.WriteLine("Shipment Found:");
                DeliveryHelper.PrintShipmentDetails(foundShipment);
            }
            else
            {
                Console.WriteLine("Shipment Not Found.");
            }

            Console.WriteLine("\n--- Sealed Class Demonstration ---");
            CompletedShipment completed = new CompletedShipment(
                "COMP-001",
                "Completed Package",
                5m,
                50m,
                new DeliveryAddress("Cairo", "Main Street", 10)
            );
            completed.PrintShipment();

            Console.WriteLine("\n--- Sealed Method Demonstration ---");
            PriorityInternationalShipment priority = new PriorityInternationalShipment(
                "PRI-001",
                "Priority International Package",
                8m,
                100m,
                new DeliveryAddress("Assiut", "Nile Street", 5),
                "Germany",
                40m
            );
            priority.GenerateCustomsReport();

            Console.WriteLine("\n==========================================");
            Console.WriteLine("Interface Polymorphism Demonstrated Successfully.");

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Assignment Completed");
            DeliveryUtilities.PrintSeparator();
        }
    }
}