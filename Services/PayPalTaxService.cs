namespace EstudoEmCSharp.Services
{
    internal class PayPalTaxService : ITaxContractService
    {
        public double Tax(double amount)
        {
            return amount * 0.02;
        }
    }
}
