namespace PaymentSystem_Interface
{
    public interface IProcessPayment
    {
        string ProcessPayment(decimal amount);
    }
    internal class PaymentSystem
    {
        public static void Main(string[] args)
        {
            IProcessPayment paymentMethod;
            paymentMethod = new CreditCardPayment();
            Console.WriteLine(paymentMethod.ProcessPayment(100));
            paymentMethod = new PayPal();
            Console.WriteLine(paymentMethod.ProcessPayment(200));
        }
    }
}
