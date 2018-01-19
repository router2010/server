using System;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Dtos
{
    public class OriginalData : IDisposable
    {
        /// <summary>
        /// Format: N4
        /// Position: 1-4
        /// </summary>
        public string MessageType { get; set; }

        /// <summary>
        /// Format: N6
        /// Position: 5-10
        /// </summary>
        public string Stan { get; set; }

        /// <summary>
        /// Format: N10   MMDDhhmmss
        /// Position: 11-20
        /// </summary>
        public DateTime TransactionDate { get; set; }

        /// <summary>
        /// Format: N11
        /// Position: 21-31
        /// </summary>
        public string AcquiringInstitutionIdCode { get; set; }

        /// <summary>
        /// Format: N11
        /// Position: 32-42
        /// </summary>
        public string ForwardingInstitutionIdCode { get; set; }

        public override string ToString()
        {
            string transactionDate = string.Format("{0}{1}{2}{3}{4}", TransactionDate.ToString("MM"), TransactionDate.ToString("dd"), TransactionDate.ToString("HH"), TransactionDate.ToString("mm"), TransactionDate.ToString("ss"));
            return string.Format("{0}{1}{2}{3}{4}",
                MessageType.PadLeft(4, '0'),
                Stan.PadLeft(5, '0'),
                transactionDate,
                AcquiringInstitutionIdCode.PadLeft(10, '0'),
                ForwardingInstitutionIdCode.PadLeft(10, '0')
                );
        }

        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }
    }
}