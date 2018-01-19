using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Dtos;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Tables;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.ReturnOperations.FactoryPattern.Model;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.ReturnOperations.FactoryPattern
{
    public interface IReturnProcessor
    {
        ReturnModel Processor(AUTHORIZATION authorization, AUTHORIZATION mainAuthorization, CardDataDto cardData);
    }
}