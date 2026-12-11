using EstudoEmCSharp.Entities;

namespace EstudoEmCSharp.Services
{
    internal class ContractService
    {
        private ITaxContractService _iTaxContractService = new PayPalTaxService();
        public ContractService(ITaxContractService taxContractService)
        {
            _iTaxContractService = taxContractService;
        }

        public void CaclculateInvoice(ContractClass contract, int time)
        {

            double baseValue = contract.ContractAmount / time;
            for (int i = 1; i <= time; i++)
            {

                double tax1 = (baseValue * 0.01 * i);
                double subtotal = baseValue + tax1;
                double tax2 = _iTaxContractService.Tax(subtotal);
                double invoice = subtotal + tax2;
                DateTime installmentDate = contract.ContractDate.AddMonths(i);
                Installment installment = new Installment(installmentDate, invoice);
                contract.Installments.Add(installment);
            }
        }

    }
}
