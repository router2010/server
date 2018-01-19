namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Dtos
{
    public class AdditionalAmount
    {
        public AdditionalAmount()
        { }

        public AdditionalAmount(string value)
        {
            if (!string.IsNullOrEmpty(value))
            {
                AccountType = value.Substring(0, 2);
                AmountType = value.Substring(2, 2);
                CurrencyCode = value.Substring(4, 3);
                AmountSign = value.Substring(7, 1);
                Amount = decimal.Parse(value.Substring(8, 12)) / 100;
            }
        }

        public string AccountType { get; set; }

        public string AmountType { get; set; }

        public string CurrencyCode { get; set; }

        public string AmountSign { get; set; }

        public decimal? Amount { get; set; }

        public override string ToString()
        {
            string amountValue = ((int)(Amount.GetValueOrDefault() * 100)).ToString().PadLeft(12, '0');

            return string.Format("{0}{1}{2}{3}{4}",
                AccountType,
                AmountType,
                CurrencyCode,
                AmountSign,
                amountValue
                );
        }
    }
}