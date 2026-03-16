namespace ReviewAssignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Customer trinity = new TrialCustomer("Trinity", "Garcia");
            Customer jesse = new PremiumCustomer("Jesse", "Harlan");
            Customer Ashton = new ProCustomer("Ashton", "Harlan");

            DoPurchases(trinity);
            DoPurchases(jesse);
            DoPurchases(Ashton);
        }

        static void DoPurchases(Customer customer)
        {
            Console.WriteLine("Starting Purchases");
            customer.PrintName();
            Console.WriteLine();
          
            for (int i = 0; i < 10; i++)
            {
                //print the resulting discount
                Console.WriteLine($"Customer's discount is: {customer.DiscountAmount}");

                //do a purchase for the customer
                customer.CalculateDiscountAmount();

               
            }
        }
    }
}
