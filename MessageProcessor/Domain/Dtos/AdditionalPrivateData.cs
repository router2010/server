using System;
using System.Collections.Generic;
using System.Linq;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Dtos
{
    public class ReconciliationSum
    {
        public TransactionSum Purchase { get; set; }

        public TransactionSum Refund { get; set; }

        public TransactionSum LoadBalanceAndActivation { get; set; }

        public TransactionSum PurchaseReversal { get; set; }

        public TransactionSum RefundReversal { get; set; }

        public int BatchNo { get; set; }

        public override string ToString()
        {
            return string.Format("{0}{1}{2}{3}{4}{5}{6}{7}{8}{9}",
              Purchase.Count.ToString().PadLeft(3, '0'),
              Purchase.TotalAmount.ToString().PadLeft(12, '0'),

              Refund.Count.ToString().PadLeft(3, '0'),
              Refund.TotalAmount.ToString().PadLeft(12, '0'),

              LoadBalanceAndActivation.Count.ToString().PadLeft(3, '0'),
              LoadBalanceAndActivation.TotalAmount.ToString().PadLeft(12, '0'),

              PurchaseReversal.Count.ToString().PadLeft(3, '0'),
              PurchaseReversal.TotalAmount.ToString().PadLeft(12, '0'),

              RefundReversal.Count.ToString().PadLeft(3, '0'),
              RefundReversal.TotalAmount.ToString().PadLeft(12, '0')
              );
        }
    }

    public class TransactionSum
    {
        public int? Count { get; set; }
        public decimal? TotalAmount { get; set; }
    }

    public class AdditionalPrivateData
    {
        public AdditionalPrivateData()
        {

        }
        private AdditionalPrivateData(string tag, int length, string value)
        {
            Tag = tag;
            Length = length;
            Value = value;
        }

        public string Tag { get; set; }

        public int Length { get; set; }

        public string Value { get; set; }

        public IList<AdditionalPrivateData> Ltvs { get; set; } = new List<AdditionalPrivateData>();

        public IList<AdditionalPrivateData> ParseTlv(byte[] tlvRawData)
        {
            if (tlvRawData == null || tlvRawData.Length == 0)
                throw new ArgumentException("tlvRawData");

            int length = 3; // always 3 digits
            int tagLength = 2; // B2, B3, Y2, Y3 .....

            for (int i = 0; i < tlvRawData.Length;)
            {
                int tempLength = Convert.ToInt32(tlvRawData.Substring(i, length));
                if (i + length + tagLength >= tlvRawData.Length)
                    break;

                string tempValue = rawLtv.Substring(i + length + tagLength, tempLength - tagLength);
                string tempTag = rawLtv.Substring(i + length, tempLength - (tempLength - tagLength));

                var ltv = new AdditionalPrivateData(tempTag, tempLength, tempValue);
                Ltvs.Add(ltv);
                i += tempLength + length;
            }
            return Ltvs;
        }

        public override string ToString()
        {
            if (Ltvs == null || !Ltvs.Any())
                return null;

            string tempLtv = null;
            foreach (var ltv in Ltvs)
            {
                tempLtv += string.Format("{0}{1}{2}", ltv.Length.ToString().PadLeft(3, '0'), ltv.Tag.ToUpper(), ltv.Value);
            }
            return tempLtv;
        }
    }
}