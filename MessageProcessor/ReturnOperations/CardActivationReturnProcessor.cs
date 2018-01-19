using System;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Common;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Dtos;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Tables;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.ReturnOperations.FactoryPattern;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.ReturnOperations.FactoryPattern.Model;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.ReturnOperations
{
    public class CardActivationReturnProcessor : IReturnProcessor
    {
        private decimal TransactionAmount { get; set; }
        public ReturnModel Processor(AUTHORIZATION authorization, AUTHORIZATION mainAuthorization, CardDataDto cardData)
        {
            ReturnModel model = new ReturnModel();

            if (authorization == null)
                throw new NullReferenceException("authorization");

            if (mainAuthorization == null)
                throw new NullReferenceException("mainAuthorization");

            if (cardData == null)
                throw new NullReferenceException("cardData");

            if (cardData.CURRENCY_CODE != authorization.CURRENCY_CODE && authorization.SETTLEMENT_AMOUNT.HasValue)
                TransactionAmount = authorization.SETTLEMENT_AMOUNT.Value - Math.Abs(authorization.SETTLEMENT_FEE.GetValueOrDefault());
            else
                TransactionAmount = authorization.TRANSACTION_AMOUNT.GetValueOrDefault() - Math.Abs(authorization.TRANSACTION_FEE.GetValueOrDefault());

            if (TransactionAmount > cardData.Financialinfo.NETBALANCE)
                authorization.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.NOT_SUFFICIENT_FUNDS;

            if (TransactionAmount != mainAuthorization.TRANSACTION_AMOUNT)
                authorization.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.INVALID_AMOUNT;

            if (authorization.INTERNAL_RESPONSE_CODE == ResponseCodesInternal.SUCCESSFUL)
            {
                CARD_STATUS_LOG cardStatusLog = new CARD_STATUS_LOG
                {
                    CARD_ID = cardData.Card.CARD_ID,
                    SOURCE = "AUTHORIZATION SERVER CLOSED LOOP",
                    INSERTDATE = DateTime.Now,
                    OLD_STATUS = cardData.Card.STATUS,
                    NEW_STATUS = (int)CardStatus.PERSONALIZED
                };
                cardData.Card.STATUS = (short)CardStatus.PERSONALIZED;
                model.Card = cardData.Card;
                model.CardStatusLog = cardStatusLog;
                if (cardData.Cardproduct.PREPAIDACTIVE == (int)CARDTYPEPREPAID.ACTIVE)
                    cardData.Financialinfo.NETBALANCE -= (TransactionAmount - authorization.REDEEM_BONUS.GetValueOrDefault());

                cardData.Financialinfo.NETBONUS -= authorization.AWARD_BONUS.GetValueOrDefault();
                cardData.Financialinfo.NETBONUS += authorization.REDEEM_BONUS.GetValueOrDefault();
            }

            model.Financialinfo = cardData.Financialinfo;

            return model;
        }
    }
}