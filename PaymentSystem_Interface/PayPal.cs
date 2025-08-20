namespace PaymentSystem_Interface
{
    internal class PayPal : IProcessPayment
    {
        public string ProcessPayment(decimal amount)
        {
            return $"Processing PayPal payment of {amount:C}";
        }
    }
}
