using System;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Common;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Config;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Model.AdministrativeModel
{
    public class AdministrativeMessageResponse
    {
        /// <summary>
        /// Format:MMDDhhmmss
        /// UTC Date
        /// </summary>
        [PropertyField(Seq = 7, MinLength = 10, MaxLength = 10, FieldType = Enums.FieldFormat.Numeric, Format = Enums.FieldStringFormat.TransactionDateTime, Condition = Enums.PropertyCondition.Mandatory, DatabaseColumnName = "TXDATE")]
        public DateTime? TransactionDate { get; set; }
        
        [PropertyField(Seq = 11, MinLength = 6, MaxLength = 6, FieldType = Enums.FieldFormat.Numeric, Condition = Enums.PropertyCondition.Mandatory, DatabaseColumnName = "STAN")]
        public string Stan { get; set; }

        /// <summary>
        /// Network management information code
        /// 900
        /// </summary>
        [PropertyField(Seq = 62, MinLength = 3, MaxLength = 3, FieldType = Enums.FieldFormat.Numeric, Condition = Enums.PropertyCondition.Mandatory, DatabaseColumnName = "NETWORK_MANAGEMENT_INFORMATION_CODE")]
        public int NetworkManagementInformationCode { get; set; }

        [PropertyField(Seq = 63, MinLength = 0, MaxLength = 255, FieldType = Enums.FieldFormat.AlphaNumericSpecial, Condition = Enums.PropertyCondition.Mandatory)]
        public string AdditionalPrivateData { get; set; }
    }
}