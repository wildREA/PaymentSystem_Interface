namespace PaymentSystem_Interface
{
    internal class CreditCardPayment : IProcessPayment
    {
        public string ProcessPayment(decimal amount)
        {
            return $"Processing credit card payment of {amount:C}";
        }
    }
}
