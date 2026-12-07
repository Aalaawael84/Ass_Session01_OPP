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
        }
    }
}
