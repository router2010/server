namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Dtos
{
    public class TransactionDescription
    {
        public string NetworkIdentifier { get; set; }

        /// <summary>
        /// Positions 2-4
        /// </summary>
        public string InterchangeProgramIdentifier { get; set; }

        /// <summary>
        /// Positions 5-14
        /// </summary>
        public string StarVerificationValue { get; set; }

        /// <summary>
        /// Positions 15
        /// </summary>
        public string MarketIndicator { get; set; }

        /// <summary>
        /// Position 16
        /// </summary>
        public string MerchantAggregationIndicator { get; set; }

        /// <summary>
        /// Position 17
        /// </summary>
        public string TransactionAggregationIndicator { get; set; }

        /// <summary>
        /// 18
        /// </summary>
        public string MoneyTransferOrPrepaidLoadDefinition { get; set; }

        /// <summary>
        /// Positions 19-20
        /// </summary>
        public string Description { get; set; }
    }
}