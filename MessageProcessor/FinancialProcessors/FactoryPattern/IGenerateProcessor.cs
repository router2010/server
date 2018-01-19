using System;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Dtos;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Tables;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.FinancialProcessors.FactoryPattern.Model;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Model;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.FinancialProcessors.FactoryPattern
{
    public interface IGenerateProcessor : IDisposable
    {
        ProcessorModel Processor(RequestModel baseRequestModel, AUTHORIZATION transaction, CardDataDto cardData);
    }
}