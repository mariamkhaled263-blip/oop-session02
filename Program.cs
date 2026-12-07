using System;

/*
 * ============================================================
 * Part 01 : Theoretical Questions
 * ============================================================
 *
 * Question 1
 * ----------
 * a) Difference between a class and a struct?
 *    A class is a reference type (stored on the heap): copying a variable copies
 *    only the reference, so both variables point to the same object. A struct is
 *    a value type: copying it creates an independent copy of the data. Classes
 *    support inheritance; structs do not (they can only implement interfaces).
 *    Classes can be null; structs cannot (unless Nullable<T>).
 *
 * b) Why are classes more suitable for large applications?
 *    - They support inheritance and polymorphism, so behaviour can be reused and
 *      extended (e.g. different shipment types).
 *    - Passing an object around copies only a reference, which is cheaper than
 *      copying a large struct every time.
 *    - Shared state: every part of the program works on the same object.
 *    - They fit entities that have an identity and a lifetime (Shipment, Customer).
 *
 * Question 2
 * ----------
 * a) The parent class is Shipment.
 * b) The child class is ExpressShipment.
 * c) ExpressShipment inherits the public TrackingCode property from Shipment
 *    (it also has its own ExtraFee). Constructors are never inherited, and
 *    private members are not accessible in the child.
 * d) Inheritance avoids duplicated code: shared members are written once in the
 *    parent, a fix in the parent applies to all children, new types can be added
 *    without touching existing ones, and a Shipment variable can hold any child
 *    type (polymorphism).
 */

// DeliveryAddress stays a struct: it is a small value object.
public struct DeliveryAddress
{
    public string City;
    public string Street;
    public int BuildingNumber;

    public DeliveryAddress(string city, string street, int buildingNumber)
    {
        City = city;
        Street = street;
        BuildingNumber = buildingNumber;
    }

    public string GetFullAddress() => $"{BuildingNumber} {Street}, {City}";
}

public class Shipment
{
    private string _trackingCode;
    private string _description;
    private double _weight;
    private decimal _deliveryFee;

    public string TrackingCode => _trackingCode;          // read-only from outside

    public string Description
    {
        get => _description;
        set { if (!string.IsNullOrWhiteSpace(value)) _description = value; }
    }

    public double Weight
    {
        get => _weight;
        set { if (value > 0) _weight = value; }
    }

    public decimal DeliveryFee
    {
        get => _deliveryFee;
        private set { if (value > 0) _deliveryFee = value; }
    }

    public DeliveryAddress Destination { get; set; }

    // Calculated on request, not stored. virtual so children can override it.
    public virtual decimal EstimatedCost => DeliveryFee + (decimal)Weight * 5;

    // Constructor 1: only tracking code, defaults for the rest
    public Shipment(string trackingCode)
        : this(trackingCode, "Unknown", 1, 50, new DeliveryAddress("Unknown", "Unknown", 0))
    {
    }

    // Constructor 2: full data; invalid values fall back to safe defaults
    public Shipment(string trackingCode, string description, double weight,
                    decimal deliveryFee, DeliveryAddress destination)
    {
        _trackingCode = string.IsNullOrWhiteSpace(trackingCode) ? "UNKNOWN" : trackingCode;
        _description = string.IsNullOrWhiteSpace(description) ? "Unknown" : description;
        _weight = weight > 0 ? weight : 1;
        _deliveryFee = deliveryFee > 0 ? deliveryFee : 50;
        Destination = destination;
    }

    public void UpdateDeliveryFee(decimal newFee)
    {
        if (newFee > 0) DeliveryFee = newFee;
    }

    // Title line printed before the data; children change it
    protected virtual string Title => "Shipment";

    public virtual void PrintShipment()
    {
        Console.WriteLine(Title);
        Console.WriteLine();
        Console.WriteLine($"Tracking Code : {TrackingCode}");
        Console.WriteLine($"Description   : {Description}");
        Console.WriteLine($"Weight        : {Weight} KG");
        Console.WriteLine($"Delivery Fee  : {DeliveryFee} EGP");
        Console.WriteLine($"Destination   : {Destination.GetFullAddress()}");
        Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
    }
}

public class StandardShipment : Shipment
{
    // Constructor chaining: everything is initialized by the base constructor
    public StandardShipment(string trackingCode, string description, double weight,
                            decimal deliveryFee, DeliveryAddress destination)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
    }

    protected override string Title => "Standard Shipment";
}

public class ExpressShipment : Shipment
{
    private decimal _extraFee;

    public decimal ExtraFee
    {
        get => _extraFee;
        set { if (value >= 0) _extraFee = value; }
    }

    // DeliveryFee + (Weight * 5) + ExtraFee
    public override decimal EstimatedCost => base.EstimatedCost + ExtraFee;

    public ExpressShipment(string trackingCode, string description, double weight,
                           decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
        _extraFee = extraFee >= 0 ? extraFee : 0;
    }

    protected override string Title => "Express Shipment";

    public override void PrintShipment()
    {
        // Same output as the base, with the extra fee line placed before the cost
        Console.WriteLine(Title);
        Console.WriteLine();
        Console.WriteLine($"Tracking Code : {TrackingCode}");
        Console.WriteLine($"Description   : {Description}");
        Console.WriteLine($"Weight        : {Weight} KG");
        Console.WriteLine($"Delivery Fee  : {DeliveryFee} EGP");
        Console.WriteLine($"Destination   : {Destination.GetFullAddress()}");
        Console.WriteLine($"Extra Fee     : {ExtraFee} EGP");
        Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
    }
}

public class InternationalShipment : Shipment
{
    private string _destinationCountry;
    private decimal _customsFee;

    public string DestinationCountry
    {
        get => _destinationCountry;
        set { if (!string.IsNullOrWhiteSpace(value)) _destinationCountry = value; }
    }

    public decimal CustomsFee
    {
        get => _customsFee;
        set { if (value >= 0) _customsFee = value; }
    }

    // DeliveryFee + (Weight * 5) + CustomsFee
    public override decimal EstimatedCost => base.EstimatedCost + CustomsFee;

    public InternationalShipment(string trackingCode, string description, double weight,
                                 decimal deliveryFee, DeliveryAddress destination,
                                 string destinationCountry, decimal customsFee)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
        _destinationCountry = string.IsNullOrWhiteSpace(destinationCountry) ? "Unknown" : destinationCountry;
        _customsFee = customsFee >= 0 ? customsFee : 0;
    }

    protected override string Title => "International Shipment";

    public override void PrintShipment()
    {
        Console.WriteLine(Title);
        Console.WriteLine();
        Console.WriteLine($"Tracking Code       : {TrackingCode}");
        Console.WriteLine($"Description         : {Description}");
        Console.WriteLine($"Weight              : {Weight} KG");
        Console.WriteLine($"Delivery Fee        : {DeliveryFee} EGP");
        Console.WriteLine($"Destination         : {Destination.GetFullAddress()}");
        Console.WriteLine($"Destination Country : {DestinationCountry}");
        Console.WriteLine($"Customs Fee         : {CustomsFee} EGP");
        Console.WriteLine($"Estimated Cost      : {EstimatedCost} EGP");
    }
}

public class DeliveryCenter
{
    private const int Capacity = 20;
    private Shipment[] _shipments = new Shipment[Capacity];   // private array
    private int _count;

    public string CenterName { get; set; }

    public DeliveryCenter(string centerName)
    {
        CenterName = string.IsNullOrWhiteSpace(centerName) ? "Unknown Center" : centerName;
    }

    public int Count => _count;

    // Integer indexer (returns null for an invalid index, since Shipment is now a class)
    public Shipment this[int index]
    {
        get
        {
            if (index < 0 || index >= _count) return null;
            return _shipments[index];
        }
        set
        {
            if (index < 0 || index >= _count || value == null) return;
            _shipments[index] = value;
        }
    }

    // String indexer (returns null when not found)
    public Shipment this[string trackingCode]
    {
        get
        {
            for (int i = 0; i < _count; i++)
                if (_shipments[i].TrackingCode == trackingCode)
                    return _shipments[i];
            return null;
        }
    }

    public bool AddShipment(Shipment shipment)
    {
        if (shipment == null || _count >= Capacity) return false;
        _shipments[_count++] = shipment;
        return true;
    }

    public bool RemoveShipment(string trackingCode)
    {
        for (int i = 0; i < _count; i++)
        {
            if (_shipments[i].TrackingCode == trackingCode)
            {
                // shift the remaining shipments one step to the left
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
        for (int i = 0; i < _count; i++)
        {
            _shipments[i].PrintShipment();
            Console.WriteLine();
            Console.WriteLine("----------------------------------------");
            Console.WriteLine();
        }
    }
}

public class Program
{
    static string ReadText(string label)
    {
        Console.Write(label);
        return Console.ReadLine() ?? "";
    }

    static double ReadDouble(string label)
    {
        while (true)
        {
            if (double.TryParse(ReadText(label), out double v) && v > 0) return v;
            Console.WriteLine("Invalid number, try again.");
        }
    }

    static decimal ReadDecimal(string label)
    {
        while (true)
        {
            if (decimal.TryParse(ReadText(label), out decimal v) && v > 0) return v;
            Console.WriteLine("Invalid number, try again.");
        }
    }

    // For fees that are allowed to be 0 (ExtraFee, CustomsFee)
    static decimal ReadNonNegativeDecimal(string label)
    {
        while (true)
        {
            if (decimal.TryParse(ReadText(label), out decimal v) && v >= 0) return v;
            Console.WriteLine("Invalid number, try again.");
        }
    }

    static int ReadInt(string label)
    {
        while (true)
        {
            if (int.TryParse(ReadText(label), out int v) && v > 0) return v;
            Console.WriteLine("Invalid number, try again.");
        }
    }

    static string ReadRequiredText(string label)
    {
        while (true)
        {
            string s = ReadText(label);
            if (!string.IsNullOrWhiteSpace(s)) return s;
            Console.WriteLine("Value cannot be empty, try again.");
        }
    }

    static DeliveryAddress ReadAddress()
    {
        string city = ReadText("City: ");
        string street = ReadText("Street: ");
        int building = ReadInt("Building Number: ");
        return new DeliveryAddress(city, street, building);
    }

    public static void Main()
    {
        string centerName = ReadText("Enter Delivery Center Name: ");
        DeliveryCenter center = new DeliveryCenter(centerName);

        // ---- Standard ----
        Console.WriteLine("\nEnter Standard Shipment Data");
        StandardShipment standard = new StandardShipment(
            ReadText("Tracking Code: "),
            ReadText("Description: "),
            ReadDouble("Weight: "),
            ReadDecimal("Delivery Fee: "),
            ReadAddress());

        // ---- Express ----
        Console.WriteLine("\nEnter Express Shipment Data");
        ExpressShipment express = new ExpressShipment(
            ReadText("Tracking Code: "),
            ReadText("Description: "),
            ReadDouble("Weight: "),
            ReadDecimal("Delivery Fee: "),
            ReadAddress(),
            ReadNonNegativeDecimal("Extra Fee: "));

        // ---- International ----
        Console.WriteLine("\nEnter International Shipment Data");
        InternationalShipment international = new InternationalShipment(
            ReadText("Tracking Code: "),
            ReadText("Description: "),
            ReadDouble("Weight: "),
            ReadDecimal("Delivery Fee: "),
            ReadAddress(),
            ReadRequiredText("Destination Country: "),
            ReadNonNegativeDecimal("Customs Fee: "));

        Console.WriteLine();
        foreach (Shipment s in new Shipment[] { standard, express, international })
            Console.WriteLine(center.AddShipment(s)
                ? "Shipment Added Successfully."
                : "Delivery center is full.");

        Console.WriteLine("\n==========================================");
        Console.WriteLine($"Delivery Center : {center.CenterName}");
        Console.WriteLine("==========================================\n");
        center.PrintAllShipments();

        // ---- Search using the tracking code indexer ----
        string search = ReadText("Enter a tracking code to search: ");
        Shipment found = center[search];
        if (found != null)
            Console.WriteLine($"Shipment found: {found.TrackingCode} - {found.Description}");
        else
            Console.WriteLine("Shipment not found.");

        // ---- Remove ----
        string removeCode = ReadText("\nEnter Tracking Code to Remove: ");
        Console.WriteLine(center.RemoveShipment(removeCode)
            ? "\nShipment Removed Successfully."
            : "\nShipment not found.");

        Console.WriteLine("\n==========================================");
        Console.WriteLine("Remaining Shipments");
        Console.WriteLine("==========================================\n");
        center.PrintAllShipments();
    }
}