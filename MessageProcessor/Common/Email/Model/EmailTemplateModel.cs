using System.Collections.Generic;

namespace Verisoft.CardixNET.TMS.Common.Email.Model
{
    public class EmailTemplateModel
    {
        public EmailTemplateModel()
        {
            TerminalTotal = new EODDetailModel();
            HostTotal = new EODDetailModel();
            EodDatas = new List<EODDetailModel>();
        }

        public string ReceiverEmailAddress { get; set; }

        public string MerchantName { get; set; }

        public string TransactionDateTime { get; set; }

        public string Stan { get; set; }

        public string Batch { get; set; }

        public string TerminalId { get; set; }

        public int TxType { get; set; }

        public string Title { get; set; }

        public string EmailSubject { get; set; }

        public string HostTitle { get; set; }

        public string ResponseMessageDisplay { get; set; }

        public string ResponseMessagePrint { get; set; }

        public string ResponseMessageHost { get; set; }

        public IList<EODDetailModel> EodDatas { get; set; }

        public EODDetailModel TerminalTotal { get; set; }

        public EODDetailModel HostTotal { get; set; }

        public string Language { get; internal set; }
    }
}