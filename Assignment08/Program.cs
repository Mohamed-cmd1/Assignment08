#region theory questions

//Q1:Abstraction 
//Q(a) what is abstraction?
//A Abstraction is a fundamental concept in object-oriented programming that allows developers to hide the complex implementation details of a system and expose only the essential features or functionalities to the user. It helps in reducing complexity and increasing efficiency by providing a simplified interface for interacting with objects or classes.
//Q(b) why is considering one of four pillars of OOP?
// because it plays a crucial role in defining how objects interact with each other while hiding unnecessary details. . Abstraction allows developers to create abstract classes and interfaces that define a contract for subclasses to implement, promoting code reusability and maintainability. By focusing on what an object does rather than how it does it, abstraction helps in creating a clear separation between the interface and implementation, making the code easier to understand and work with.

//Q2: abstract class vs interface
//Q(a) what is difference between abstract class and interface?
// abstract class is a class that cannot be instantiated on its own and may contain both abstract methods (without implementation) and concrete methods (with implementation). It serves as a blueprint for other classes to inherit from.
// An interface, on the other hand, is a contract that defines a set of members that implementing classes must provide. Interfaces cannot have instance fields or constructors. Since C# 8 they can provide default implementations for methods.
//Q(b) when to use abstract class and interface?
// Abstract classes are typically used when there is a need for shared code among related classes, allowing them to inherit common behavior while still enforcing the implementation of certain methods. They are suitable when you want to provide a base class with some default behavior that can be overridden by subclasses.
// Interfaces are used when you want to define a contract that multiple classes can implement, regardless of their position in the class hierarchy. They are ideal for defining capabilities that can be shared across unrelated classes, promoting flexibility and decoupling in the design.
//Q3: can a class inherit multiple abstract classes? can a class inherit multiple interfaces?
// No, a class cannot inherit multiple abstract classes in C#. 
// However, a class can implement multiple interfaces, allowing it to inherit behavior from multiple sources. This is one of the key differences between abstract classes and interfaces in C#.

#endregion

using Assignment08;

// One center for all shipments
DeliveryCenter center = new DeliveryCenter();

#region // Standard Shipment

Console.WriteLine("\nEnter Standard Shipment Data");

Console.Write("Tracking code: ");
string trackingCode = Console.ReadLine();

Console.Write("Description: ");
string description = Console.ReadLine();

Console.Write("Weight: ");
decimal weight = decimal.Parse(Console.ReadLine());

Console.Write("Delivery fee: ");
decimal deliveryFee = decimal.Parse(Console.ReadLine());

Console.Write("City: ");
string city = Console.ReadLine();

Console.Write("Street: ");
string street = Console.ReadLine();

Console.Write("Building number: ");
int buildingNumber = int.Parse(Console.ReadLine());

DeliveryAddress destination = new DeliveryAddress(city, street, buildingNumber);

StandardShipment standardShipment = new StandardShipment(
    trackingCode,
    description,
    weight,
    deliveryFee,
    destination);

Console.WriteLine(center.AddShipment(standardShipment)
    ? "StandardShipment added successfully."
    : "Could not add shipment.");

#endregion

#region // Express Shipment

Console.WriteLine("\nEnter Express Shipment Data");

Console.Write("Tracking code: ");
string trackingCode02 = Console.ReadLine();

Console.Write("Description: ");
string description02 = Console.ReadLine();

Console.Write("Weight: ");
decimal weight02 = decimal.Parse(Console.ReadLine());

Console.Write("Delivery fee: ");
decimal deliveryFee02 = decimal.Parse(Console.ReadLine());

Console.Write("City: ");
string city02 = Console.ReadLine();

Console.Write("Street: ");
string street02 = Console.ReadLine();

Console.Write("Building number: ");
int buildingNumber02 = int.Parse(Console.ReadLine());

DeliveryAddress destination02 = new DeliveryAddress(city02, street02, buildingNumber02);

Console.Write("Extra fee: ");
decimal extraFee02 = decimal.Parse(Console.ReadLine());

ExpressShipment expressShipment = new ExpressShipment(
    trackingCode02,
    description02,
    weight02,
    deliveryFee02,
    destination02,
    extraFee02);

Console.WriteLine(center.AddShipment(expressShipment)
    ? "ExpressShipment added successfully."
    : "Could not add shipment.");

#endregion

#region // International Shipment

Console.WriteLine("\nEnter International Shipment Data");

Console.Write("Tracking code: ");
string trackingCode03 = Console.ReadLine();

Console.Write("Description: ");
string description03 = Console.ReadLine();

Console.Write("Weight: ");
decimal weight03 = decimal.Parse(Console.ReadLine());

Console.Write("Delivery fee: ");
decimal deliveryFee03 = decimal.Parse(Console.ReadLine());

Console.Write("City: ");
string city03 = Console.ReadLine();

Console.Write("Street: ");
string street03 = Console.ReadLine();

Console.Write("Building number: ");
int buildingNumber03 = int.Parse(Console.ReadLine());

DeliveryAddress destination03 = new DeliveryAddress(city03, street03, buildingNumber03);

Console.Write("Customs fee: ");
decimal customsFee = decimal.Parse(Console.ReadLine());

InternationalShipment internationalShipment = new InternationalShipment(
    trackingCode03,
    description03,
    weight03,
    deliveryFee03,
    destination03,
    customsFee);

Console.WriteLine(center.AddShipment(internationalShipment)
    ? "InternationalShipment added successfully."
    : "Could not add shipment.");

#endregion

#region // Print shipments using the integer indexer

Console.WriteLine("\n--- All Shipments ---");

for (int i = 0; i < 3; i++)
{
    Shipment shipment = center[i];
    if (shipment != null)
    {
        shipment.PrintShipment();
        
    }
}

#endregion

#region // Print tracking status using the ITracking interface

Console.WriteLine("==============================");
Console.WriteLine("Tracking Statuses:");

ITracking[] trackables = { standardShipment, expressShipment, internationalShipment };

foreach (ITracking t in trackables)
{
    Console.WriteLine(t.GetTrackStatus());
}

#endregion

#region // Print insurance using the IInsurable interface

Console.WriteLine("\nInsurance:");

IInsurable[] insurables = { standardShipment, expressShipment, internationalShipment };

foreach (IInsurable item in insurables)
{
    string name = item.GetType().Name.Replace("Shipment", "");
    Console.WriteLine($"{name} Shipment Insurance : {item.CalculateInsurance():F2} EGP");
}

#endregion





Console.WriteLine("====================");
Console.WriteLine("Interface Polymorphism Demonstrated Successfully.");