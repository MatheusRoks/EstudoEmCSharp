namespace EstudoEmCSharp.Entities
{
    internal class ContractClass
    {
        public int ContractNumber { get; set; }
        public DateTime ContractDate { get; set; }
        public double ContractAmount { get; set; }

        public List<Installment> Installments { get; set; } = new();

        public ContractClass()
        {
        }

        public ContractClass(int contractNumber, DateTime contractDate, double contractAmount)
        {
            ContractNumber = contractNumber;
            ContractDate = contractDate;
            ContractAmount = contractAmount;
        }
    }
}
