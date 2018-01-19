using System;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Dtos
{
    public class ReversalReasonCode : IDisposable
    {
        public ReversalReasonCodeOwner ReversalCodeOwner;
        public ReversalReasonCodes ReversalCode;

        public override string ToString()
        {
            return string.Format("{0}{1}",
                ReversalCodeOwner.GetHashCode(),
                ReversalCode
                );
        }

        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }
    }

    public enum ReversalReasonCodeOwner
    {
        NotAReversal = 0,
        TerminalReversal = 1,
        AcquirerReversal = 2,
        StarSwitchReversal = 3,
    }

    /// <summary>
    /// Position 2
    /// </summary>
    public class ReversalReasonCodes
    {
        public const string NotAReversal = "0";
        public const string IncrementalAuthorization = "1";
        public const string TerminalProcessorError = "2";
        public const string SystemTimeOut = "3";
        public const string TerminalErrorMisdispense = "4";
        public const string TerminalCommunicationError = "5";
        public const string TerminalError = "6";
        public const string LateOrUnsolicitedResponse = "7";
        public const string CustomerCancellation = "8";
        public const string SuspectFraud = "E";
        public const string PartialReversalToConveyNewCalculatedFee = "F";
        public const string FormatErrorNoActionTaken = "0";
    }

}