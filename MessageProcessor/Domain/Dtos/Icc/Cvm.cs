using System;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Dtos.Icc
{
    public class Cvm : IDisposable
    {
        public bool CvmSuccessful { get; set; }

        public CvmRuleEnum CvmRule { get; set; }

        public CvmCondition CvmCondition { get; set; }

        public CvmResult CvmResult { get; set; }

        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }
    }

    public static class CvmRule
    {
        public const string FailCvmProcessing = "000000";
        public const string PlaintextPinVerificationPerformedByIcc = "000001";
        public const string EncipheredPinVerifiedOnline = "000010";
        public const string PlaintextPinVerificationPerformedByIccAndSignature = "000011";
        public const string EncipheredPinVerificationPerformedByIcc = "000100";
        public const string EncipheredPinVerificationPerformedByIccAndSignature = "000101";
        public const string SignaturePaper = "011110";
        public const string NoCvmRequired = "011111";
        public const string ThisValueIsNotAvailableForUse = "111111";
    }

    public enum CvmRuleEnum
    {
        FailCvmProcessing = 0,
        PlaintextPinVerificationPerformedByIcc,
        EncipheredPinVerifiedOnline,
        PlaintextPinVerificationPerformedByIccAndSignature,
        EncipheredPinVerificationPerformedByIcc,
        EncipheredPinVerificationPerformedByIccAndSignature,
        SignaturePaper,
        NoCvmRequired,
        ThisValueIsNotAvailableForUse,
        Other
    }

    public enum CvmCondition : byte
    {
        Always = 0x00,
        IfUnattendedCash = 0x01,
        IfNotUnattendedCashAndNotManualCashAndNotPurchaseWithCashback = 0x02,
        IfTerminalSupportsTheCvm = 0x03,
        IfManualCash = 0x04,
        IfPurchaseWithCashback = 0x05,
        IfTransactionIsInTheApplicationCurrencyAndIsUnderXValue = 0x06,
        IfTransactionIsInTheApplicationCurrencyAndIsOverXValue = 0x07,
        IfTransactionIsInTheApplicationCurrencyAndIsUnderYValue = 0x08,
        IfTransactionIsInTheApplicationCurrencyAndIsOverYValue = 0x09
    }

    public enum CvmResult : byte
    {
        Unkown = 0x00,

        /// <summary>
        /// ICC OFFLINEPINFAIL
        /// </summary>
        Failed = 0x01,
        Succesfull = 0x02
    }
}