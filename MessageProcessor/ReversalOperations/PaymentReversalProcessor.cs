using System;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Dtos;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Tables;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.ReversalOperations.FactoryPattern;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.ReversalOperations.FactoryPattern.Model;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.ReversalOperations
{
    public class PaymentReversalProcessor : IReversalProcessor
    {
        public decimal TotalFeeAmount { get; set; }

        public decimal TransactionAmount { get; set; }

        public ReversalModel Processor(AUTHORIZATION baseTransaction, CardDataDto cardDataDto)
        {
            ReversalModel model = new ReversalModel();

            if (baseTransaction == null)
                throw new NullReferenceException("baseAuthorization");

            if (cardDataDto == null)
                throw new NullReferenceException("cardDataDto");

            if (cardDataDto.CURRENCY_CODE != baseTransaction.CURRENCY_CODE && baseTransaction.SETTLEMENT_AMOUNT.HasValue)
                TransactionAmount = baseTransaction.SETTLEMENT_AMOUNT.Value + Math.Abs(baseTransaction.SETTLEMENT_FEE.GetValueOrDefault());
            else
                TransactionAmount = baseTransaction.TRANSACTION_AMOUNT.GetValueOrDefault() + Math.Abs(baseTransaction.TRANSACTION_FEE.GetValueOrDefault());

            cardDataDto.Financialinfo.NETBALANCE += TransactionAmount;
            cardDataDto.Financialinfo.NETBALANCE -= baseTransaction.AWARD_BONUS.GetValueOrDefault();

            model.Financialinfo = cardDataDto.Financialinfo;

            return model;
        }
    }
}