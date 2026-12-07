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
        }
    }
}
