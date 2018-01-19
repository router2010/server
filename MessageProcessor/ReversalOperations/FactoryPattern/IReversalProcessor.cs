using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Dtos;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Tables;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.ReversalOperations.FactoryPattern.Model;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.ReversalOperations.FactoryPattern
{
    public interface IReversalProcessor
    {
        ReversalModel Processor(AUTHORIZATION mainAuthorization, CardDataDto cardData);

        decimal TotalFeeAmount { get; set; }
    }
}