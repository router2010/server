using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Tables;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Validation.Model;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Reconciliation.FactoryPattern.Model
{
    public class ProcessorModel
    {
        public object ResponseObject { get; set; }

        public RECONCILIATION_MASTER ReconciliationMaster { get; set; }

        public ValidationErrorModel ValidationErrorModel { get; set; }
    }
}