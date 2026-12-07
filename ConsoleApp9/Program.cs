namespace ConsoleApp9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 1

            // Theoretical Question 1_A

            // A struct is a value type.
            // When a struct variable is copied, a separate copy is created.
            // Modifying the copy does not affect the original variable.


            // Theoretical Question 1_B

            // A class is a reference type.
            // Both variables reference the same object.
            // Modifying the object through one variable affects the other.


            // Practical Question 1

            //DeliveryAddress address1 = new DeliveryAddress(
            //"Cairo", "Tahrir Street", 15);

            //DeliveryAddress address2 = address1;

            //address2.Street = "Makram Ebeid Street";
            //address2.BuildingNumber = 20;

            //Console.WriteLine("Original Address:");
            //Console.WriteLine(address1.GetFullAddress());

            //Console.WriteLine("Copied Address:");
            //Console.WriteLine(address2.GetFullAddress());


            // Reference Type Test

            //Customer customer1 = new Customer();

            //customer1.Name = "Ahmed";

            //Customer customer2 = customer1;

            //customer2.Name = "Ali";

            //Console.WriteLine(customer1.Name);
            //Console.WriteLine(customer2.Name);

            #endregion


            #region Question 2

            // Theoretical Question 2_A

            // 1. Public fields can be accessed and modified directly.
            // 2. There is no validation to prevent invalid values.
            // 3. The class has no control over data modification.


            // Theoretical Question 2_B

            // Private fields protect data from direct access.
            // Public properties provide controlled access to the fields.
            // Validation ensures that only valid values are accepted.


            // Practical Question 2

            //Shipment shipment = new Shipment();

            //shipment.Description = "Laptop";
            //shipment.Weight = 3;

            //shipment.Destination = new DeliveryAddress(
            //"Cairo", "Tahrir Street", 15);


            // Print Shipment Information

            //Console.WriteLine($"Tracking Code: {shipment.TrackingCode}");
            //Console.WriteLine($"Description: {shipment.Description}");
            //Console.WriteLine($"Weight: {shipment.Weight} KG");
            //Console.WriteLine($"Delivery Fee: {shipment.DeliveryFee} EGP");

            //Console.WriteLine($"Destination: {shipment.Destination.GetFullAddress()}");

            //Console.WriteLine($"Estimated Cost: {shipment.EstimatedCost} EGP");


            // Test Validation

            //Console.WriteLine("\n--- Validation Test ---");

            //shipment.Description = "";
            //shipment.Weight = -10;

            //Console.WriteLine($"Description: {shipment.Description}");
            //Console.WriteLine($"Weight: {shipment.Weight} KG");

            #endregion

            #region Question 3

            // First Constructor

            //Shipment shipment1 = new Shipment("SH-101");

            //Console.WriteLine("--- First Constructor ---");

            //Console.WriteLine(shipment1.TrackingCode);
            //Console.WriteLine(shipment1.Description);
            //Console.WriteLine(shipment1.Weight);
            //Console.WriteLine(shipment1.DeliveryFee);
            //Console.WriteLine(shipment1.Destination.GetFullAddress());


            // Second Constructor

            //DeliveryAddress destination3 = new DeliveryAddress(
            //"Cairo", "Tahrir Street", 15);

            //Shipment shipment2 = new Shipment(
            //"SH-102",
            //"Laptop",
            //3,
            //100,
            //destination3
            //);

            //Console.WriteLine("--- Second Constructor ---");

            //Console.WriteLine(shipment2.TrackingCode);
            //Console.WriteLine(shipment2.Description);
            //Console.WriteLine(shipment2.Weight);
            //Console.WriteLine(shipment2.DeliveryFee);
            //Console.WriteLine(shipment2.Destination.GetFullAddress());

            #endregion


            #region Question 4

            //DeliveryAddress destination4 = new DeliveryAddress(
            //"Cairo", "Tahrir Street", 15);

            //Shipment shipment4 = new Shipment(
            //"SH-104",
            //"Laptop",
            //3,
            //100,
            //destination4
            //);

            // Print Shipment

            //Console.WriteLine("--- Original Shipment ---");

            //shipment4.PrintShipment();


            // Update Delivery Fee

            //Console.WriteLine("--- After Updating Delivery Fee ---");

            //shipment4.UpdateDeliveryFee(150);

            //shipment4.PrintShipment();


            // Test Invalid Delivery Fee

            //Console.WriteLine("--- Invalid Delivery Fee Test ---");

            //shipment4.UpdateDeliveryFee(-50);

            //Console.WriteLine(shipment4.DeliveryFee);

            #endregion

            #region Question 5

            //DeliveryCenter center5 = new DeliveryCenter();

            //Shipment shipment5A = new Shipment("SH-101");
            //Shipment shipment5B = new Shipment("SH-102");

            //Console.WriteLine(center5.AddShipment(shipment5A));
            //Console.WriteLine(center5.AddShipment(shipment5B));

            // Fill the remaining positions

            //for (int i = 0; i < 8; i++)
            //{
                //center5.AddShipment(new Shipment($"SH-{i + 103}"));
            //}

            // Test when the center is full

            //Shipment extraShipment = new Shipment("SH-111");

            //Console.WriteLine(center5.AddShipment(extraShipment));

            #endregion
        }
    }
}
