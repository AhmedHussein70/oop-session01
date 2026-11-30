namespace OOPAssignmentOne
{
    internal class Program
    {
        static void Main(string[] args)
        {

            // Read non-empty string
            static string ReadText(string message)
            {
                string value;

                do
                {
                    Console.Write(message);
                    value = Console.ReadLine() ?? "";

                } while (string.IsNullOrWhiteSpace(value));

                return value;
            }

            // Read valid weight
            static double ReadWeight()
            {
                double value;

                do
                {
                    Console.Write("Weight: ");

                } while (!double.TryParse(Console.ReadLine(), out value)
                         || value <= 0);

                return value;
            }

            // Read valid delivery fee
            static decimal ReadFee()
            {
                decimal value;

                do
                {
                    Console.Write("Delivery Fee: ");

                } while (!decimal.TryParse(Console.ReadLine(), out value)
                         || value <= 0);

                return value;
            }

            static int ReadBuildingNumber()
            {
                int value;

                do
                {
                    Console.Write("Building Number: ");

                } while (!int.TryParse(Console.ReadLine(), out value));

                return value;
            }

            static void Main()
            {
                // Create Delivery Center
                DeliveryCenter center = new DeliveryCenter();

                // Read 3 Shipments
                for (int i = 0; i < 3; i++)
                {
                    Console.WriteLine($"\nEnter Shipment {i + 1} Data");

                    string code = ReadText("Tracking Code: ");

                    string description = ReadText("Description: ");

                    double weight = ReadWeight();

                    decimal fee = ReadFee();

                    string city = ReadText("City: ");

                    string street = ReadText("Street: ");

                    int building = ReadBuildingNumber();

                    DeliveryAddress address =
                        new DeliveryAddress(city, street, building);

                    Shipment shipment = new Shipment(
                        code,
                        description,
                        weight,
                        fee,
                        address
                    );

                    if (center.AddShipment(shipment))
                        Console.WriteLine("Shipment added successfully.");
                    else
                        Console.WriteLine("Delivery Center is full.");
                }

                // Print all Shipments using Integer Indexer
                Console.WriteLine("\n===== All Shipments =====");

                for (int i = 0; i < 3; i++)
                {
                    Console.WriteLine($"\nShipment {i + 1}:");
                    center[i].PrintShipment();
                }

                // Search using String Indexer
                Console.Write("\nEnter a tracking code to search: ");

                string searchCode = Console.ReadLine() ?? "";

                Shipment found = center[searchCode];

                if (!string.IsNullOrWhiteSpace(found.TrackingCode))
                {
                    Console.WriteLine("\nShipment found:");
                    found.PrintShipment();
                }
                else
                {
                    Console.WriteLine("Shipment not found.");
                }

                // DeliveryAddress Struct Copy Test
                Console.WriteLine("\n===== Struct Copy Test =====");

                DeliveryAddress original =
                    new DeliveryAddress("Cairo", "Tahrir Street", 15);

                DeliveryAddress copied = original;

                copied.City = "Giza";
                copied.Street = "Makram Ebeid Street";
                copied.BuildingNumber = 20;

                Console.WriteLine(
                    "Original Address: " + original.GetFullAddress()
                );

                Console.WriteLine(
                    "Copied Address: " + copied.GetFullAddress()
                );
            }
        }
    }
    }

