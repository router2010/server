using System;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Common;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Dtos;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Tables;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.ReversalOperations.FactoryPattern;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.ReversalOperations.FactoryPattern.Model;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.ReversalOperations
{
    public class CardActivationReversalProcessor : IReversalProcessor
    {
        public decimal TotalFeeAmount { get; set; }

        public ReversalModel Processor(AUTHORIZATION mainAuthorization, CardDataDto cardData)
        {
            ReversalModel model = new ReversalModel();

            if (mainAuthorization == null)
                throw new NullReferenceException("mainAuthorization");

            if (cardData == null)
                throw new NullReferenceException("cardDataDto");

            CARD_STATUS_LOG cardStatusLog = new CARD_STATUS_LOG
            {
                CARD_ID = cardData.Card.CARD_ID,
                SOURCE = "AUTHORIZATION SERVER CLOSED LOOP",
                INSERTDATE = DateTime.Now,
                OLD_STATUS = cardData.Card.STATUS,
                NEW_STATUS = (int)CardStatus.PERSONALIZED
            };

            cardData.Card.STATUS = (int)CardStatus.PERSONALIZED;
            model.Card = cardData.Card;

            model.CardStatusLog = cardStatusLog;

            return model;
        }
    }
}