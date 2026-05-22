namespace LibManageBLLibrary.CustomExceptions
{
    public class InvalidPaymentAmountException : Exception
    {
        public InvalidPaymentAmountException() : base("Payment amount exceeds the pending fine.") { }

        public InvalidPaymentAmountException(string message) : base(message) { }
    }
}
