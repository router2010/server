using System;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Tables;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Dtos
{
    public class CardDataDto
    {
        public CardDataDto()
        {
            Card = new CARD();
            Cardproduct = new CARDPRODUCT();
            MerchantCardtypePermission = new MERCHANT_CARDTYPE_PERMISSION();
            CardpinStat = new CARD_PIN_STATUS();
        }

        public string CURRENCY_CODE { get; set; }

        public string PANANDPANSEQNO
        {
            get
            {
                var cardNoAndSeqNo = String.Format("{0}{1}", Card.CARDNO.Trim(), Card.CARDSEQNO);
                return cardNoAndSeqNo.Substring(2, cardNoAndSeqNo.Length - 2);
            }
        }

        public CARD Card { get; set; }

        public FINANCIALINFO Financialinfo { get; set; }

        public CARDPRODUCT Cardproduct { get; set; }

        public MERCHANT_CARDTYPE_PERMISSION MerchantCardtypePermission { get; set; }

        public CARD_PIN_STATUS CardpinStat { get; set; }
    }
}