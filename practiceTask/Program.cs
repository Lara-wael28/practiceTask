namespace practiceTask
{
    internal class Program
    {
        static void ProcessPayment(PaymentMethod paymentMethod, decimal amount)
        {
            bool success = paymentMethod.Charge(amount);

            if (success)
            {
                Console.WriteLine("Payment successful");
            }
            else
            {
                Console.WriteLine("Payment failed");
            }

            Console.WriteLine($"Remaining balance: {paymentMethod.Balance}");
            Console.WriteLine();
        }
        static void Main(string[] args)
        {
            CreditCard creditCard = new CreditCard(500, 300);
            DebitCard debitCard = new DebitCard(500);

            Console.WriteLine("Credit Card:");
            ProcessPayment(creditCard, 700);

            Console.WriteLine("Debit Card:");
            ProcessPayment(debitCard, 700); 
        }
    }
}
