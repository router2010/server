namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Dapper.Repository.Transaction.Model
{
    public class BatchSettlementModel
    {
        public short OPERATION_CODE { get; set; }
        public short? ORG_OPERATION_CODE { get; set; }
        public string CANCEL_TYPE { get; set; }
        public int TRANSACTION_COUNT { get; set; }
        public decimal TOTAL_AMOUNT { get; set; }
    }
}