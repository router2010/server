using System;
using Verisoft.CardixNET.AuthorizationServer.Star.MessageProcessorIntranet.Service.Common;
using Verisoft.CardixNET.AuthorizationServer.Star.MessageProcessorIntranet.Service.Domain.Dtos;
using Verisoft.CardixNET.AuthorizationServer.Star.MessageProcessorIntranet.Service.Domain.ServiceEntity;
using Verisoft.CardixNET.AuthorizationServer.Star.MessageProcessorIntranet.Service.Domain.Tables;
using Verisoft.CardixNET.AuthorizationServer.Star.MessageProcessorIntranet.Service.Domain.UnitOfWork;
using Verisoft.CardixNET.AuthorizationServer.Star.MessageProcessorIntranet.Service.ReversalOperations.FactoryPattern;
using Verisoft.CardixNET.AuthorizationServer.Star.MessageProcessorIntranet.Service.ReversalOperations.FactoryPattern.Model;

namespace Verisoft.CardixNET.AuthorizationServer.Star.MessageProcessorIntranet.Service.ReversalOperations
{
    public class PreAuthorizationReversalProcessor : IReversalProcessor
    {
        public decimal TotalFeeAmount { get; set; }

        public decimal TransactionAmount { get; set; }

        public ReversalModel Processor(AUTHORIZATION baseTransaction, CardDataDto cardDataDto)
        {
            ReversalModel model = new ReversalModel();

            if (baseTransaction == null)
                throw new NullReferenceException("baseTransaction");

            if (cardDataDto == null)
                throw new NullReferenceException("cardDataDto");

            if (cardDataDto.CURRENCY_CODE != baseTransaction.CURRENCY_CODE && baseTransaction.SETTLEMENT_AMOUNT.HasValue)
                TransactionAmount = baseTransaction.SETTLEMENT_AMOUNT.Value + Math.Abs(baseTransaction.SETTLEMENT_FEE.GetValueOrDefault());
            else
                TransactionAmount = baseTransaction.TRANSACTION_AMOUNT.GetValueOrDefault() + Math.Abs(baseTransaction.TRANSACTION_FEE.GetValueOrDefault());

            cardDataDto.Financialinfo.NETBALANCE += TransactionAmount;
            cardDataDto.Financialinfo.PREAUTHORIZATION_BALANCE -= TransactionAmount;

            model.Financialinfo = cardDataDto.Financialinfo;
            model.AuthorizationExtra = GetAuthorizationExtra(baseTransaction.AUTHORIZATION_ID);

            return model;
        }

        private AUTHORIZATION_EXTRA GetAuthorizationExtra(long authorizationId)
        {
            AUTHORIZATION_EXTRA authorizationExtra = new AUTHORIZATION_EXTRA();
            using (UnitOfWork unitOfWork = new UnitOfWork())
            {
                ServiceEntityResponse<AUTHORIZATION_EXTRA> serviceEntityResponse = unitOfWork.TransactionRepository.GetAuthorizationExtraByAuthorizationId(authorizationId);
                if (serviceEntityResponse.ResponseCode == ResponseCodesInternal.SUCCESSFUL)
                {
                    authorizationExtra = serviceEntityResponse.EntityData;
                    authorizationExtra.REVERSAL_SOURCE = 1;
                    authorizationExtra.COMPLETEDBY_REVERSAL = true;
                }
            }
            return authorizationExtra;
        }
    }
}