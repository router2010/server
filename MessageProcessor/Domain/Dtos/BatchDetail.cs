using System;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Dtos
{
    public class BatchDetail
    {
        public int SeqNo { get; set; }

        public int BatchNo { get; set; }

        public BatchDetail(string val)
        {
            if (string.IsNullOrEmpty(val) || val.Length < 12)
                return;

            SeqNo = Convert.ToInt32(val.Substring(0, 6));
            BatchNo = Convert.ToInt32(val.Substring(6, 6));
        }

        public BatchDetail()
        {

        }

        public override string ToString()
        {
            return string.Format("{0}{1}", SeqNo, BatchNo);
        }
    }
}