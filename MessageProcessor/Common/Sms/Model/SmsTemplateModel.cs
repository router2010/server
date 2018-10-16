
namespace Verisoft.CardixNET.TMS.Common.Sms.Model
{
    public class SmsTemplateModel
    {
        public string TransactionType { get; set; }

        public string TransactionAmount { get; set; }

        public string Currency { get; set; }

        public string MerchantName { get; set; }

        public string TownOfMerchant { get; set; }

        public string ResponseResult { get; set; }

        public string CardType { get; set; }

        public string CardReaderType { get; set; }

        public string CardNumber { get; set; }

        public string TransactionDateTime { get; set; }

        public string AuthCode { get; set; }

        public string ResponseCode { get; set; }

        public string InvoiceNumber { get; set; }

        public string Language { get; set; }
    }
}