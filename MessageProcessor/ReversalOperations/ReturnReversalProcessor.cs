using System;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Common;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Dtos;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Tables;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.ReversalOperations.FactoryPattern;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.ReversalOperations.FactoryPattern.Model;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.ReversalOperations
{
    public class ReturnReversalProcessor : IReversalProcessor
    {
        public decimal TotalFeeAmount { get; set; }

        public decimal TransactionAmount { get; set; }

        public ReversalModel Processor(AUTHORIZATION mainAuthorization, CardDataDto cardData)
        {
            ReversalModel model = new ReversalModel();

            if (mainAuthorization == null)
                throw new NullReferenceException("mainAuthorization");

            if (cardData == null)
                throw new NullReferenceException("cardDataDto");

            if (cardData.CURRENCY_CODE != mainAuthorization.CURRENCY_CODE && mainAuthorization.SETTLEMENT_AMOUNT.HasValue)
                TransactionAmount = mainAuthorization.SETTLEMENT_AMOUNT.Value + Math.Abs(mainAuthorization.SETTLEMENT_FEE.GetValueOrDefault());
            else
                TransactionAmount = mainAuthorization.TRANSACTION_AMOUNT.GetValueOrDefault() + Math.Abs(mainAuthorization.TRANSACTION_FEE.GetValueOrDefault());

            if (mainAuthorization.ORG_OPERATION_CODE == (int)OperationsCode.PP_PURCHASE)
            {
                if (cardData.Cardproduct.PREPAIDACTIVE == (int)CARDTYPEPREPAID.ACTIVE)
                    cardData.Financialinfo.NETBALANCE -= (TransactionAmount - mainAuthorization.REDEEM_BONUS.GetValueOrDefault());

                cardData.Financialinfo.NETBONUS += mainAuthorization.AWARD_BONUS.GetValueOrDefault();
            }
            else if (mainAuthorization.ORG_OPERATION_CODE == (int)OperationsCode.PP_CARD_LOAD)
            {
                if (cardData.Cardproduct.PREPAIDACTIVE == (int)CARDTYPEPREPAID.ACTIVE)
                    cardData.Financialinfo.NETBALANCE += (TransactionAmount - mainAuthorization.REDEEM_BONUS.GetValueOrDefault());

                cardData.Financialinfo.NETBONUS -= mainAuthorization.AWARD_BONUS.GetValueOrDefault();
                cardData.Financialinfo.NETBONUS += mainAuthorization.REDEEM_BONUS.GetValueOrDefault();
            }

            model.Financialinfo = cardData.Financialinfo;

            return model;
        }
    }
}