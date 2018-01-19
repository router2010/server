using System;
using Dapper.Contrib.Extensions;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Tables
{
    [Table("TRANSACTIONS.[AUTHORIZATION_MONET]")]
    public class AUTHORIZATION_MONET
    {
        [Key]
        public long AUTHORIZATION_MONET_ID { get; set; }
        public string MTI { get; set; }
        public string PROCESSING_CODE { get; set; }
        public string NETWORK_IDENTIFIER { get; set; }
        public string RET_REFNO { get; set; }
        public string STAN { get; set; }
        public bool? ISREPEAT { get; set; }
        public string TRANSACTION_POS_ENTRY_MODE { get; set; }
        public string TRANSACTION_ADVICE_REVERSAL_CODE { get; set; }
        public string AUTHCODE { get; set; }
        public DateTime TRANSACTION_DATE { get; set; }
        public long? CARD_ID { get; set; }
        public string CARDNO_HASH { get; set; }
        public string SERVICE_CODE { get; set; }
        public DateTime TRANSACTION_HOST_DATE { get; set; }
        public DateTime TRANSACTION_UTC_DATE { get; set; }
        public string TERMINAL_OPERATION { get; set; }
        public string ON_PREMISE { get; set; }
        public string CARDHOLDER_PRESENCE { get; set; }
        public string CARD_PRESENCE { get; set; }
        public string SECURITY_CONDITION { get; set; }
        public string TERMINAL_IP { get; set; }
        public string TERMINAL_TYPE { get; set; }
        public string TERMINAL_INPUT_CAPABILITY { get; set; }
        public string PIN_CAPABILITY { get; set; }
        public string PAN_ENTRY_MODE { get; set; }
        public string ADVICE_CODE { get; set; }
        public string REVERSAL_CODE { get; set; }
        public string ACQUIRER_TRANSPORT_DATA { get; set; }
        public string ADDITIONAL_AMOUNT { get; set; }
        public string AUTHORIZATION_LIFE_CYCLE { get; set; }
        public string TRANSACTION_DESCRIPTION { get; set; }
        public string ICC_ARQC { get; set; }
        public string ICC_ARPC { get; set; }
        public string ICC_ATC { get; set; }
        public string ICC_TVR { get; set; }
        public string ICC_CVR { get; set; }
        public bool? ICC_SDAFAIL { get; set; }
        public bool? ICC_DDAFAIL { get; set; }
        public bool? ICC_CDAFAIL { get; set; }
        public bool? ICC_EXPIREDAPP { get; set; }
        public bool? ICC_VERFAIL { get; set; }
        public bool? ICC_CVRFAILED { get; set; }
        public bool? ICC_NEWCARD { get; set; }
        public bool? ICC_PTLEXCEED { get; set; }
        public bool? ICC_PINBYPASS { get; set; }
        public bool? ICC_OFFLINEPINPERFORMED { get; set; }
        public bool? ICC_OFFLINEPINFAIL { get; set; }
        public bool? ICC_FLEXCEED { get; set; }
        public bool? ICC_MFORCEDONLINE { get; set; }
        public string ICC_DATA { get; set; }
        public string TC_DATA { get; set; }
        public string ISO_MESSAGE { get; set; }
        public string INTERNAL_RESPONSE_CODE { get; set; }
        public string INTERNAL_ERROR_MESSAGE { get; set; }
        public string RESPONSE_CODE { get; set; }
        public string ERROR_MESSAGE { get; set; }
        public int? CHECKSUM { get; set; }
    }
}