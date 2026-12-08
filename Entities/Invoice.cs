namespace EstudoEmCSharp.Entities
{
    internal class Invoice
    {
        public double BasePayment { get; set; }
        public double Tax { get; set; }
        public Invoice()
        {

        }

        public Invoice(double basePayment, double tax)
        {
            BasePayment = basePayment;
            Tax = tax;
        }
        public double TotalPayment
        {
            get { return Tax + BasePayment; }
        }

        public override string ToString()
        {
            return $"Base Payment: {BasePayment}\nTax: {Tax}\nTotal Payment: {TotalPayment}";
        }
    }
}
